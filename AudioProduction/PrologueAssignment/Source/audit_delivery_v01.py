"""Independent read-only audio audit. Does not import the synthesis generator.

Writes review JSON only; never rewrites audio, manifests or DAW sessions.
"""
from pathlib import Path
import hashlib
import json
import re
import wave
import numpy as np
from scipy.signal import resample_poly, welch

ROOT = Path(__file__).resolve().parents[1]


def read(path):
    with wave.open(str(path), 'rb') as f:
        channels, width, sr, count = f.getnchannels(), f.getsampwidth(), f.getframerate(), f.getnframes()
        data = f.readframes(count)
        assert f.getcomptype() == 'NONE'
    assert width == 3
    # Independent signed little-endian 24-bit decoding.
    octets = np.frombuffer(data, np.uint8).reshape(-1, 3)
    packed = octets[:, 0].astype(np.int64) + 256*octets[:, 1].astype(np.int64) + 65536*octets[:, 2].astype(np.int64)
    signed = np.where(packed >= 8388608, packed-16777216, packed)
    return signed.reshape(-1, channels)/8388608, sr


def db(x):
    return float(20*np.log10(max(float(x), 1e-15)))


def analyze(path, looping=False):
    x, sr = read(path)
    diff = np.diff(x, axis=0)
    result = dict(duration_seconds=len(x)/sr, channels=x.shape[1], sample_rate=sr,
        sample_peak_dbfs=round(db(np.max(np.abs(x))), 3),
        oversampled_peak_dbfs_estimate_4x=round(db(np.max(np.abs(resample_poly(x,4,1,axis=0)))),3),
        rms_dbfs=round(db(np.sqrt(np.mean(x*x))),3),
        dc_mean_per_channel=np.mean(x,axis=0).tolist(),
        clipped_samples=int(np.sum(np.abs(x)>=1)),
        finite=bool(np.isfinite(x).all()),
        first_last_sample_max=float(np.max(np.abs(x[[0,-1]]))),
        sha256=hashlib.sha256(path.read_bytes()).hexdigest())
    freq, power = welch(x, fs=sr, nperseg=min(8192,len(x)),axis=0)
    total=float(np.sum(power))
    result['energy_fraction_above_10khz']=float(np.sum(power[freq>10000])/total)
    if x.shape[1]==2:
        result['stereo_correlation']=float(np.corrcoef(x.T)[0,1])
        result['mono_average_rms_change_db']=round(db(np.sqrt(np.mean(np.mean(x,axis=1)**2)))-db(np.sqrt(np.mean(x*x))),3)
    if looping:
        boundary=np.abs(x[0]-x[-1])
        p99=np.percentile(np.abs(diff),99,axis=0)
        result['wrap_step_over_internal_p99']=(boundary/np.maximum(p99,1e-12)).tolist()
        result['wrap_within_normal_step_range']=bool(np.all(boundary <= np.max(np.abs(diff),axis=0)))
        # Compare short-window powers on either side of the loop, not just one sample.
        win=round(.1*sr)
        head=np.sqrt(np.mean(x[:win]**2)); tail=np.sqrt(np.mean(x[-win:]**2))
        result['head_tail_100ms_rms_difference_db']=round(db(head)-db(tail),3)
    return result


def parse_tracks(path):
    stack=[]; tracks=[]; track=None; item=None; envelope=None
    for raw in path.read_text(encoding='utf-8').splitlines():
        line=raw.strip()
        if line.startswith('<'):
            kind=line[1:].split()[0]; stack.append(kind)
            if kind=='TRACK':
                track=dict(items=[],env=[]);tracks.append(track)
            elif kind=='ITEM':
                item={};track['items'].append(item)
            elif kind=='VOLENV2': envelope=track['env']
        elif line=='>':
            kind=stack.pop()
            if kind=='ITEM':item=None
            elif kind=='VOLENV2':envelope=None
            elif kind=='TRACK':track=None
        elif track is not None:
            if line.startswith('FILE ') and item is not None:item['file']=line.split('"')[1]
            elif item is not None and line.startswith(('POSITION ','LENGTH ','SOFFS ')):
                key,value=line.split()[:2];item[key]=float(value)
            elif item is None and line.startswith('NAME '):track['name']=line.split('"')[1]
            elif envelope is not None and line.startswith('PT '):
                _,t,v,*_=line.split();envelope.append((float(t),float(v)))
    assert not stack
    return tracks


def main():
    manifest=json.loads((ROOT/'manifest_v01.json').read_text())
    outputs={}
    for entry in manifest:
        path=ROOT/'Exports'/entry['filename']
        info=analyze(path,'loop' in entry['loop_status'])
        info['manifest_matches']=bool(info['sha256']==entry['sha256'] and info['duration_seconds']==entry['duration_seconds'] and info['channels']==entry['channels'])
        outputs[path.name]=info
    assert len(outputs)==9 and all(x['manifest_matches'] for x in outputs.values())
    assert all(x['finite'] and x['clipped_samples']==0 for x in outputs.values())
    sessions={}
    for path in (ROOT/'Session').glob('*.rpp'):
        tracks=parse_tracks(path)
        refs=[path.parent/i['file'] for t in tracks for i in t['items']]
        assert all(p.is_file() for p in refs)
        sessions[path.name]=dict(tracks=len(tracks),source_references=len(refs),missing_media=0)
    preview_path=ROOT/'Preview/prologue_listening_preview_v01.wav'
    rendered,sr=read(preview_path)
    reconstruction=np.zeros_like(rendered)
    tracks=parse_tracks(ROOT/'Session/Prologue_ListeningPreview_v01.rpp')
    for track in tracks:
        for item in track['items']:
            x,_=read(ROOT/'Session'/item['file'])
            n=round(item['LENGTH']*sr);at=round(item['POSITION']*sr)
            x=x[:n]
            if track['env']:
                times=np.arange(n)/sr+item['POSITION']
                x=x*np.interp(times,*np.array(track['env']).T)[:,None]
            if x.shape[1]==1:x=np.repeat(x,2,axis=1)/np.sqrt(2)
            reconstruction[at:at+n] += x
    err=float(np.max(np.abs(reconstruction-rendered)))
    assert err < 3/8388608
    room,_=read(ROOT/'Exports/amb_prologue_room_loop.wav')
    a,b=round(18.3*sr),round(22*sr)
    off_error=float(np.max(np.abs(rendered[a:b]-room[a:b])))
    assert off_error<3/8388608
    project=ROOT.parents[1]
    imported=project/'Assets/_Game/Audio/Prologue/v01'
    scene=project/'Assets/_Game/Scenes/PrologueAssignment.unity'
    journey=project/'Assets/_Game/Prefabs/Prologue/Journey.prefab'
    mapping={}
    scene_text=scene.read_text(encoding='utf-8-sig')
    journey_text=journey.read_text(encoding='utf-8-sig')
    for entry in manifest:
        name=entry['filename'];p=imported/name
        meta=Path(str(p)+'.meta')
        guid=re.search(r'^guid: (\w+)',meta.read_text(),re.M).group(1) if meta.exists() else None
        mapping[name]=dict(imported=p.exists(),
            import_identical_to_delivery=p.exists() and hashlib.sha256(p.read_bytes()).hexdigest()==entry['sha256'],
            guid_referenced_in_scene=guid is not None and guid in scene_text,
            guid_referenced_in_journey=guid is not None and guid in journey_text)
    current_audio=(project/'Assets/_Game/Scripts/Prologue/PrologueAudio.cs').read_text(encoding='utf-8-sig')
    integration=dict(check='Static files only; no Editor or runtime test',exports=mapping,
        optional_switch_and_hangup_fields_present=all(k in current_audio for k in ('switchOnClip','switchOffClip','hangupClip')),
        runtime_ringing_interval_seconds=6,call_duck_multiplier=.25)
    report=dict(date='2026-11-14',scope='PrologueAssignment v01; technical and brief audit, not audition',
        exports=outputs,sessions=sessions,preview=analyze(preview_path),
        preview_reconstruction_max_error=err,
        reconstruction_assumption='RPP parsed independently; mono routed with -3.01 dB constant-power centering. Actual REAPER pan law/loading remains unverified.',
        radio_off_room_max_error=off_error,
        verdict='TECHNICALLY CONSISTENT DRAFT; FINAL SONIC QUALITY NOT APPROVED',
        current_unity_integration=integration,
        missing=['Radio instrumental/program: hiss texture only; replacement explicitly pending',
                 'Human listening pass on ring, receiver handling, exterior-rain impression and sustained comfort',
                 'Actual REAPER session opening / pan-law render comparison',
                 'Runtime verification of existing Unity integration, action synchronization and final mix'],
        not_required_missing=['Character voice is optional/text-first; not a blocking missing deliverable',
                              'No witness, horror cue, full score or additional locations belong in this prologue set'])
    (ROOT/'audio_review_v01.json').write_text(json.dumps(report,indent=2)+'\n')
    print(json.dumps(dict(verdict=report['verdict'], exports=len(outputs),sessions=sessions,
                         preview_max_error=err,off_room_max_error=off_error,
                         loop_checks={k:v for k,v in outputs.items() if 'wrap_within_normal_step_range' in v},
                         missing=report['missing']),indent=2))


if __name__=='__main__':main()
