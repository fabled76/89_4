"""89.4 ordinary prologue audio v01: original offline procedural sources.

Python + NumPy only. No downloads, sampled material, speech or external plugins.
Refuses to overwrite a delivered version. All generated sources are retained.
"""
from pathlib import Path
import csv
import hashlib
import json
import sys
import wave
import numpy as np

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT.parents[1]
SR = 48000
RNG = np.random.default_rng(894141)


def snapshot_motel():
    root = PROJECT / 'AudioProduction' / 'MotelCorridorStudy'
    return {str(p.relative_to(root)): hashlib.sha256(p.read_bytes()).hexdigest()
            for p in root.rglob('*') if p.is_file()}


def stereo(x):
    return x[:, None] if x.ndim == 1 else x


def write(path, x):
    x = stereo(np.asarray(x))
    assert np.isfinite(x).all() and np.max(np.abs(x)) < 0.9
    pcm = np.rint(x * 8388607).astype(np.int32).reshape(-1)
    packed = np.column_stack((pcm & 255, (pcm >> 8) & 255, (pcm >> 16) & 255)).astype(np.uint8)
    with wave.open(str(path), 'wb') as f:
        f.setnchannels(x.shape[1]); f.setsampwidth(3); f.setframerate(SR)
        f.writeframes(packed.tobytes())


def decode(path):
    with wave.open(str(path), 'rb') as f:
        props = dict(channels=f.getnchannels(), sample_rate=f.getframerate(),
                     bit_depth=f.getsampwidth()*8, frames=f.getnframes())
        assert props['bit_depth'] == 24
        b = np.frombuffer(f.readframes(f.getnframes()), np.uint8).reshape(-1, 3).astype(np.int32)
    v = b[:, 0] | (b[:, 1] << 8) | (b[:, 2] << 16)
    v = (v ^ 0x800000) - 0x800000
    return v.reshape(-1, props['channels']) / 8388608., props


def rms(x):
    return float(np.sqrt(np.mean(x*x)))


def level(x, target):
    return x * target / max(rms(x), 1e-12)


def noise(seconds, lo, hi):
    n = round(seconds*SR)
    f = np.fft.rfftfreq(n, 1/SR)
    spectrum = np.fft.rfft(RNG.standard_normal(n))
    shape = (1-np.exp(-(f/lo)**4))*np.exp(-(f/hi)**4)
    return np.fft.irfft(spectrum*shape, n=n)


def fade(x, attack=.005, release=.02):
    t = np.arange(len(x))/SR
    env = np.minimum(np.minimum(t/attack, (len(x)-1-np.arange(len(x)))/SR/release), 1).clip(0, 1)
    return x * (env if x.ndim == 1 else env[:, None])


def modal(seconds, frequencies, decays, weights, strength=1):
    t = np.arange(round(seconds*SR))/SR
    x = np.zeros_like(t)
    for f, d, w in zip(frequencies, decays, weights):
        x += w * np.sin(2*np.pi*f*t) * np.exp(-t/d)
    return fade(x*strength, .0008, .03)


def place(dest, src, at, gain=1):
    src = stereo(src)
    if dest.shape[1] == 2 and src.shape[1] == 1:
        src = np.repeat(src, 2, axis=1) / np.sqrt(2)
    start = round(at*SR)
    length = min(len(src), len(dest)-start)
    assert start >= 0 and length > 0
    dest[start:start+length] += src[:length]*gain


def rpp(path, tracks, duration, markers):
    lines = ['<REAPER_PROJECT 0.1 "7.85/win64" 1', '  SAMPLERATE 48000',
             '  TEMPO 120', '  MASTER_VOLUME 1', '  TIMEMODE 1 0 -1',
             '  LOOP 0', f'  SELECTION 0 {duration}', '  ZOOM 35 0 0']
    for i, (at, label) in enumerate(markers, 1):
        lines.append(f'  MARKER {i} {at} "{label}"')
    for name, entries, env in tracks:
        lines += ['  <TRACK', f'    NAME "{name}"', '    VOLPAN 1 0',
                  '    MAINSEND 1', '    TRACKHEIGHT 80 0 0']
        if env:
            lines += ['    <VOLENV2', '      ACT 1 -1', '      VIS 1 1 1',
                      '      ARM 0', '      DEFSHAPE 0 -1 -1']
            lines += [f'      PT {t} {v} 0' for t, v in env]
            lines += ['    >']
        for source, at, length in entries:
            lines += ['    <ITEM', f'      POSITION {at}', f'      LENGTH {length}',
                      '      VOLPAN 1 0 1 -1', '      SOFFS 0', '      FADEIN 1 0 0',
                      '      FADEOUT 1 0 0', f'      NAME "{source.stem}"',
                      '      <SOURCE WAVE', f'        FILE "../{source.relative_to(ROOT).as_posix()}"',
                      '      >', '    >']
        lines += ['  >']
    lines += ['>']
    text = '\n'.join(lines)+'\n'
    assert sum(x.lstrip().startswith('<') for x in lines) == sum(x.strip() == '>' for x in lines)
    path.write_text(text, encoding='utf-8')


def main():
    for folder in ['Source', 'Session', 'Exports', 'Preview']:
        (ROOT/folder).mkdir(exist_ok=True)
    guard = ROOT/'Exports'/'amb_prologue_room_loop.wav'
    if guard.exists() and '--replace-generated' not in sys.argv:
        raise FileExistsError('Exports already exist. Preserve v01 and build a new version.')
    before = snapshot_motel()
    components = {}
    roles = {}

    def asset(name, layers, role, slot, loop=False, limitation='', optional=False):
        result = sum(layers.values())
        components[name] = layers
        roles[name] = dict(role=role, intended_unity_slot=slot, loop=loop,
                           known_limitations=limitation, optional=optional)
        write(ROOT/'Exports'/f'{name}.wav', result)
        for layer_name, data in layers.items():
            write(ROOT/'Source'/f'{name}__{layer_name}.wav', data)
        return result

    # FFT-shaped periodic noise: the seam is ordinary neighbouring samples,
    # not two fades to silence. Slow modulation also completes exact cycles.
    seconds = 40
    t = np.arange(seconds*SR)/SR
    room_air = np.stack([level(noise(seconds, 130, 1450), .0038) for _ in range(2)], axis=1)
    rain = np.stack([level(noise(seconds, 380, 2600), .0042) for _ in range(2)], axis=1)
    rain *= (1+.10*np.sin(2*np.pi*t/20))[:, None]
    room = asset('amb_prologue_room_loop', {'room_air': room_air, 'outside_rain_softened': rain},
        'Quiet interior air with softened rain outside', 'PrologueAudio.ambience', True,
        'Procedural air/rain; exterior distance and comfort need human listening. No recorded room response.')
    seconds = 24
    t = np.arange(seconds*SR)/SR
    carrier = level(noise(seconds, 450, 3300), .006)
    carrier *= 1+.035*np.sin(2*np.pi*t/8)
    radio = asset('radio_prologue_loop', {'receiver_hiss': carrier},
        'TEMPORARY mono receiver texture ONLY; no program, voice or music', 'PrologueAudio.broadcast', True,
        'Not a completed broadcast. Replace with an approved original instrumental or approved program later; no station identity.')

    # Two inharmonic bell bodies, repeatedly excited by a low-frequency clapper.
    # One 1.95 s burst. The runtime alone schedules the six-second repeats.
    count = round(1.95*SR)
    bell_a = np.zeros(count); bell_b = np.zeros(count)
    for j, at in enumerate(np.arange(.035, 1.30, .0465)):
        destination = bell_a if j % 2 == 0 else bell_b
        f0 = 1115 if j % 2 == 0 else 1468
        hit = modal(.60, [f0, f0*1.48, f0*2.17, f0*2.91],
                    [.13, .09, .064, .04], [1, .36, .16, .065], .045*(1+.09*np.sin(j*1.7)))
        start = round(at*SR); k = min(len(hit), count-start)
        destination[start:start+k] += hit[:k]
    bell_a = fade(bell_a, .003, .10); bell_b = fade(bell_b, .003, .10)
    ring = asset('sfx_phone_ring', {'bell_a': bell_a, 'bell_b': bell_b},
        'One restrained mechanical corded-phone ring burst', 'PrologueAudio.ring',
        limitation='Physically inspired modal synthesis, not a recording; naturalness unverified. Phone type/country unspecified.')

    def handling(name, hanging=False):
        secs = .43 if hanging else .48
        n = round(secs*SR)
        contacts = np.zeros(n)
        for at, strength in ([(.012, .050), (.071, .026), (.105, .012)] if hanging
                             else [(.015, .028), (.078, .020), (.135, .008)]):
            hit = modal(.22, [330, 670, 1270, 2160], [.025, .017, .012, .007],
                        [1, .43, .18, .07], strength)
            start = round(at*SR); k = min(len(hit), n-start)
            contacts[start:start+k] += hit[:k]
        friction = fade(level(noise(secs, 260, 2200), .0018), .04, .18)
        return {'dry_housing_contacts': fade(contacts), 'quiet_handling_friction': friction}

    pickup = asset('sfx_phone_pickup', handling('pickup'), 'Dry receiver lift and housing contacts',
        'PrologueAudio.receiver', limitation='Synthesized handling; no human voice or dial tone. Needs object-matching audition.')
    hangup = asset('sfx_phone_hangup', handling('hangup', True), 'Optional receiver replacement',
        'OPTIONAL new phone-call-specific hangup hook; not every document close',
        limitation='No runtime hook currently; synthesized handling.', optional=True)

    def switch(seconds, spacing, strength):
        x = np.zeros(round(seconds*SR))
        for at, amount in [(.010, strength), (spacing, strength*.43)]:
            hit = modal(.09, [740, 1340, 2480], [.009, .006, .004], [1, .3, .12], amount)
            start = round(at*SR); k = min(len(hit), len(x)-start)
            x[start:start+k] += hit[:k]
        return fade(x, .002, .02)

    on = asset('sfx_radio_on', {'dry_switch': switch(.18, .041, .026)},
        'Small physical power switch ON', 'OPTIONAL dedicated radio ON hook',
        limitation='No dedicated runtime hook currently; no hiss or supernatural cue embedded.', optional=True)
    off = asset('sfx_radio_off', {'dry_switch': switch(.16, .034, .023)},
        'Small physical power switch OFF', 'OPTIONAL dedicated radio OFF hook',
        limitation='No dedicated runtime hook currently; no room/electricity change embedded.', optional=True)
    seconds = .95
    t = np.arange(round(seconds*SR))/SR
    tuning = fade(level(noise(seconds, 500, 3700), .006), .08, .22)
    tuning *= (.7+.3*np.sin(2*np.pi*t*2.6)**2)
    tuning_switch = np.zeros_like(tuning); tuning_switch[:len(on)] = on
    arrival = asset('sfx_arrival_tuning', {'dry_manual_switch': tuning_switch, 'ordinary_tuning_texture': tuning},
        'Deliberate switch ON and short ordinary reception adjustment', 'PrologueJourney.tuningCue',
        limitation='No station/voice/frequency. Must retain existing journalist-action caption; avoid a second simultaneous ON click.')
    seconds = 1.35
    t = np.arange(round(seconds*SR))/SR
    road = np.stack([level(noise(seconds, 65, 850), .0065) for _ in range(2)], axis=1)
    glass = np.stack([level(noise(seconds, 450, 2300), .003) for _ in range(2)], axis=1)
    road = fade(road, .13, .20); glass = fade(glass, .12, .22)
    travel = asset('sfx_travel_transition', {'muted_road_through_vehicle': road, 'rain_through_glass': glass},
        'Optional ordinary road/rain travel impression', 'PrologueJourney.travelCue',
        limitation='1.35 s fits the 1.5 s Later card. Suggests travel; not a verified specific bus-engine recording.', optional=True)

    # Editable source-design reel; every physical component is a separate track.
    starts = dict(zip(components, [0, 42, 68, 72, 74, 76, 78, 80, 83]))
    source_tracks = []
    for name, layers in components.items():
        for layer, x in layers.items():
            path = ROOT/'Source'/f'{name}__{layer}.wav'
            source_tracks.append((f'{name} / {layer}', [(path, starts[name], len(x)/SR)], []))
    rpp(ROOT/'Session'/'Prologue_SourceDesign_v01.rpp', source_tracks, 85,
        [(starts[n], n) for n in components])

    # Preview only: ducking and time cuts live here, never in runtime exports.
    duration = 26
    room_env = [(0, 0), (.15, 1), (22.5, 1), (22.8, 0)]
    radio_env = [(0, 0), (.12, 1), (6.9, 1), (7.15, .25), (13.85, .25),
                 (14.10, 1), (17.988, 1), (18, 0)]
    preview_events = [
        ('Room', 'amb_prologue_room_loop', 0, 22.8, room_env),
        ('Radio TEMP texture - program missing', 'radio_prologue_loop', 0, 18, radio_env),
        ('Phone ring', 'sfx_phone_ring', 4, len(ring)/SR, []),
        ('Phone pickup', 'sfx_phone_pickup', 7, len(pickup)/SR, []),
        ('Optional phone hangup', 'sfx_phone_hangup', 14, len(hangup)/SR, []),
        ('Optional radio ON', 'sfx_radio_on', .02, len(on)/SR, []),
        ('Optional radio OFF', 'sfx_radio_off', 18, len(off)/SR, []),
        ('Travel', 'sfx_travel_transition', 22.8, len(travel)/SR, []),
        ('Arrival manual tuning', 'sfx_arrival_tuning', 24.3, len(arrival)/SR, [])]
    mix = np.zeros((duration*SR, 2))
    preview_tracks = []
    for title, name, at, length, env in preview_events:
        path = ROOT/'Exports'/f'{name}.wav'
        audio, _ = decode(path)
        audio = audio[:round(length*SR)]
        if env:
            time = np.arange(len(audio))/SR+at
            audio = audio*np.interp(time, *np.array(env).T)[:, None]
        place(mix, audio, at)
        preview_tracks.append((title, [(path, at, length)], env))
    write(ROOT/'Preview'/'prologue_listening_preview_v01.wav', mix)
    rpp(ROOT/'Session'/'Prologue_ListeningPreview_v01.rpp', preview_tracks, duration,
        [(0, 'ROOM + TEMP RADIO - no program'), (4, 'PHONE RING'),
         (7, 'PICKUP - text-only call; NO VOICE'), (14, 'CALL ENDS - radio restored'),
         (18, 'RADIO OFF - room stays'), (22.8, 'LATER - ordinary travel'),
         (24.3, 'JOURNALIST TURNS RADIO ON - caption required')])

    manifest = []
    checks = []
    for name, role in roles.items():
        path = ROOT/'Exports'/f'{name}.wav'
        x, props = decode(path)
        peak = float(np.max(np.abs(x)))
        assert props['sample_rate'] == SR and props['bit_depth'] == 24 and peak < .9
        record = dict(filename=path.name, role=role['role'], duration_seconds=len(x)/SR,
            channels=props['channels'], sample_rate=SR, bit_depth=24,
            loop_status='seam-checked repeating loop' if role['loop'] else 'one-shot',
            intended_unity_slot=role['intended_unity_slot'], optional=role['optional'],
            peak_dbfs=round(20*np.log10(max(peak, 1e-12)), 2),
            rms_dbfs=round(20*np.log10(max(rms(x), 1e-12)), 2),
            source='Original local procedural synthesis; Source/build_prologue_v01.py; seed 894141',
            license='No third-party audio incorporated; see Source/PROVENANCE.md; not a legal release guarantee',
            known_limitations=role['known_limitations'], audition_status='NOT AUDITIONED',
            sha256=hashlib.sha256(path.read_bytes()).hexdigest())
        manifest.append(record)
        if role['loop']:
            step = np.abs(x[0]-x[-1])
            diff99 = np.percentile(np.abs(np.diff(x, axis=0)), 99, axis=0)
            ratio = step/np.maximum(diff99, 1e-10)
            assert np.max(ratio) < 3
            # Actual repeated PCM, inspect both seams for a step beyond normal texture.
            triple = np.tile(x, (3, 1))
            for at in (len(x), 2*len(x)):
                assert np.all(np.abs(triple[at]-triple[at-1]) < diff99*3)
            checks.append(dict(filename=path.name, check='PCM triple-repeat seam',
                               seam_step=step.tolist(), seam_over_internal_diff_p99=ratio.tolist(), passed=True))
        else:
            assert np.max(np.abs(x[[0, -1]])) < 2/8388608
            checks.append(dict(filename=path.name, check='zero-valued one-shot endpoints', passed=True))
    preview_pcm, _ = decode(ROOT/'Preview'/'prologue_listening_preview_v01.wav')
    assert np.max(np.abs(preview_pcm)) < .9
    # OFF-only interval contains the same room source at the same gain as before.
    expected = room[round(18.3*SR):round(22*SR)]
    assert np.max(np.abs(mix[round(18.3*SR):round(22*SR)]-expected)) < 2e-7
    after = snapshot_motel()
    assert before == after, 'Motel study must be preserved byte-for-byte.'
    report = dict(validation='Decoded technical checks only; no auditory or Unity playtest',
        loop_and_endpoint_checks=checks, pcm_format='48 kHz / 24-bit PCM',
        clipping=False, preview_seconds=duration,
        preview_peak_dbfs=round(20*np.log10(np.max(np.abs(preview_pcm))), 2),
        room_unchanged_during_off=True, motel_preserved_files=len(before),
        motel_sha256_before=before, motel_sha256_after=after,
        reaper_status='Sessions generated with relative sources and balanced RPP chunks; opening unverified')
    (ROOT/'manifest_v01.json').write_text(json.dumps(manifest, indent=2)+'\n', encoding='utf-8')
    with (ROOT/'manifest_v01.csv').open('w', newline='', encoding='utf-8') as f:
        writer = csv.DictWriter(f, fieldnames=list(manifest[0]))
        writer.writeheader(); writer.writerows(manifest)
    (ROOT/'technical_validation_v01.json').write_text(json.dumps(report, indent=2)+'\n')
    print(json.dumps({'exports': len(manifest), 'preview_seconds': duration,
        'preview_peak_dbfs': report['preview_peak_dbfs'], 'motel_preserved_files': len(before),
        'auditioned': False, 'loop_checks': [c for c in checks if 'seam' in c['check']]}, indent=2))


if __name__ == '__main__':
    main()
