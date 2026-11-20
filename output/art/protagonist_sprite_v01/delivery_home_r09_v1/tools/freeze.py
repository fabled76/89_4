"""Freeze existing R09 pixels/contracts. Never modify the selected source revisions."""
from pathlib import Path
import hashlib, importlib.util, json, shutil, sys
from datetime import datetime, timezone
import numpy as np
from PIL import Image

D=Path(__file__).resolve().parents[1]
B=D.parent
S=B/'revision_09_foot_notes'
PROJECT=B.parents[2]
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
write=lambda p,x:p.write_text(json.dumps(x,indent=2),encoding='utf-8')
assert not (D/'READY.json').exists(), 'Published delivery is immutable; verify it instead.'
clips=json.loads((S/'source/clips.json').read_text())
rig=json.loads((S/'source/rig.json').read_text())
original_manifest=json.loads((S/'manifest.json').read_text())
names=set(clips['frames'])
assert len(names)==34

# Audit in an isolated working copy: model initialization writes derived bind rasters.
scratch=D/'audit_work'
(scratch/'source').mkdir(parents=True,exist_ok=True)
shutil.copy2(S/'source/model.py',scratch/'source/model.py')
shutil.copytree(S/'source/masters',scratch/'source/masters',dirs_exist_ok=True)
spec=importlib.util.spec_from_file_location('frozen_r09_audit_model',scratch/'source/model.py')
M=importlib.util.module_from_spec(spec);sys.modules[spec.name]=M;spec.loader.exec_module(M)
audit={'source_revision':'revision_09_foot_notes','frames':{},'export_repairs':[],
       'original_manifest_hash_mismatches':[], 'all_source_revision_files_left_in_place':True}
for rel,h in original_manifest['files'].items():
    if (S/rel).exists() and sha(S/rel)!=h:audit['original_manifest_hash_mismatches'].append(rel)
assert not audit['original_manifest_hash_mismatches'],audit['original_manifest_hash_mismatches']

def state(name):
    if name=='settled_three_quarter':return M.idle(0)
    if name=='settled_profile':return M.settled(1)
    kind,idx=name.rsplit('_',1);i=int(idx)
    if kind=='walk':return M.walk(i/8)
    if kind=='idle':return M.idle(i/8)
    if kind=='entry_turn':return M.turn(i/3,True)
    if kind=='exit_turn':return M.turn(i/3,False)
    if kind=='entry_step':return M.entry(i/5)[0]
    if kind=='exit_step':return M.exit_step(i/5)[0]
    raise ValueError(name)

for i,name in enumerate(sorted(names)):
    character=Image.open(S/'runtime/character'/f'{name}.png').convert('RGBA')
    contact=Image.open(S/'runtime/contact'/f'{name}.png').convert('RGBA')
    silhouette=Image.open(S/'runtime/silhouette'/f'{name}.png').convert('RGBA')
    assert character.size==contact.size==silhouette.size==(480,640)
    expected,expected_contact,_=state(name)
    same=np.array_equal(np.asarray(character),np.asarray(expected))
    assert same, f'{name}: source model differs from frozen character; do not redesign/re-render.'
    same_contact=np.array_equal(np.asarray(contact),np.asarray(expected_contact))
    expected_sil=Image.new('RGBA',(480,640),(255,255,255,0));expected_sil.putalpha(character.getchannel('A'))
    same_sil=np.array_equal(np.asarray(silhouette),np.asarray(expected_sil))
    for role,im,match in [('character',character,True),('contact',expected_contact,same_contact),('silhouette',expected_sil,same_sil)]:
        target=D/('runtime/character' if role=='character' else f'evidence/{role}')/f'{name}.png'
        target.parent.mkdir(parents=True,exist_ok=True)
        if match:shutil.copy2(S/'runtime'/role/f'{name}.png',target)
        else:
            im.save(target)
            audit['export_repairs'].append({'frame':name,'role':role,'scope':'matching export only; character unchanged'})
    audit['frames'][name]={'character_matches_model':same,'contact_matches_model':same_contact,
                          'silhouette_matches_character_alpha':same_sil}
    if i%8==0:print(f'Audited {i+1}/34 frames',flush=True)

# Complete copies, not references to earlier manifests.
(D/'contracts').mkdir(exist_ok=True)
for n in ('clips.json','rig.json'):shutil.copy2(S/'source'/n,D/'contracts'/n)
source_files=[p for p in (S/'source').rglob('*') if p.is_file() and '__pycache__' not in p.parts]
deps=[]
for p in source_files:
    rel=p.relative_to(S)
    deps.append({'project_path':p.relative_to(PROJECT).as_posix(),'sha256':sha(p),
                 'snapshot_path':('source_snapshot'/rel).as_posix()})
    out=D/'source_snapshot'/rel;out.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(p,out)
write(D/'source_dependencies.json',{'render_inputs':'source_snapshot/source/model.py + source/masters/{profile,three_quarter}/{profile_authority,part_torso,part_arm,part_arm_far,part_leg,part_leg_far}.png',
    'native_layered_painting_available':False,'masters_are_fixed_rasters_and_python_mesh_recipe':True,
    'full_rebuild':'Use a working copy of source_snapshot, create runtime/{character,contact,silhouette} and previews, run source/build.py. Do not run historical prepare/publish scripts.',
    'historical_dependencies_to_keep_in_place':[
       {'path':'output/art/protagonist_sprite_v01/revision_03_walk/source','reason':'historical prepare.py profile input'},
       {'path':'output/art/protagonist_sprite_v01/revision_05_walk/three_quarter/source','reason':'historical prepare.py three-quarter input'},
       {'path':'output/art/protagonist_sprite_v01/revision_06_motion','reason':'inherited timing/registration provenance; preserve current external dependents'},
       {'path':'output/art/protagonist_sprite_v01/revision_08_volume','reason':'apply_notes.py unchanged-frame comparison baseline'},
       {'path':'output/art/protagonist_sprite_v01/revision_09_foot_notes','reason':'selected source authority'}],
    'files':deps})
write(D/'audit.json',audit)
manifest={'delivery_id':'CHARACTER_HOME_R09_V1','status':'READY_FOR_HOME_INTEGRATION',
 'selected_revision':'revision_09_foot_notes','owner_acceptance':'Working direction accepted for consolidation, per Docs/JOURNALIST_HOME_CONSOLIDATION.md; remaining artifacts disclosed.',
 'created_utc':datetime.now(timezone.utc).isoformat(),'frame_count':34,'unchanged_character_exports':True,
 'runtime_self_contained':True,'manifest_chain_required':False,
 'registration':{'canvas_px':[480,640],'root_px_top_left':[240,610],'pivot_normalized_bottom_left':[0.5,0.046875],
                 'pixels_per_unit':rig['PPU'],'nominal_height_m':rig['new_declared_nominal_height_m'],
                 'camera_reference_tilt_deg':12,'alpha':'straight RGBA','color_space':'sRGB','no_normalization_to_1_8m':True},
 'directions':{'authored':'right','idle':'three_quarter','walk':'near_profile','left':'horizontal flip is an integration option, not independently validated art','up_down':'no independent view clips supplied'},
 'shadow_policy':{'live':'ONE programmer soft floor oval','import_character_only':True,'disable_evidence_contact_layer':True,
                  'contact_and_silhouette':'evidence/debug only; not simultaneous floor shadow renderers'},
 'clips':{},'frame_metadata':clips['frames'],'clip_endpoint_references':clips['endpoint_references'],
 'sample_convention':clips['sample_convention'],'rig':rig,
 'transition_contract':{'entry_order':['entry_turn','entry_step','walk'],'exit_order':['exit_step','exit_turn','idle'],
    'entry_duration_s':0.96,'exit_duration_s':0.96,'stop_entry_phase':'walk_00 boundary; arbitrary-phase stop not authored',
    'root_motion':'PNG in place; apply clip root displacement externally. Preserve clip-end displacement before entering next clip, not last stored sample.',
    'walking':'0.72 m/s; synchronize phase to actual travel. Blocked/stationary actor must not continue stepping.',
    'intervals':'Samples begin each displayed hold; terminal endpoint references avoid duplicate endpoint holds.'},
 'known_limits':['Sparse turn changes between two different historical paintings; material/view switch remains visible.',
                 'No fully drawn volumetric turn; some joint/fabric deformation remains stylized.',
                 'Right-facing art only; mirrored lighting/costume and up/down presentation not validated.',
                 'Camera/PPU is a registration reference, not proof of fit to the new home camera.',
                 'No Unity integration verified in this delivery; no physical volume, self-shadow or wall-blocking cast system.'],
 'source_dependencies':'source_dependencies.json','audit':'audit.json','files':{}}
for kind,order in clips['clips'].items():
    durations=[clips['frames'][n]['duration_s'] for n in order]
    manifest['clips'][kind]={'frames':[f'runtime/character/{n}.png' for n in order],
       'duration_s':round(sum(durations),8),'frame_durations_s':durations,'loop':kind in ('walk','idle'),
       'end_root_displacement_m':clips['clip_end_root_m'][kind],
       'root_samples_m':[clips['frames'][n]['root_advance_m'] for n in order]}
manifest['references']={n:f'runtime/character/{n}.png' for n in ('settled_three_quarter','settled_profile')}
for p in sorted(D.rglob('*')):
    if p.is_file() and not any(x in p.parts for x in ('audit_work','__pycache__')) and p.name not in ('manifest.json','READY.json'):
        manifest['files'][p.relative_to(D).as_posix()]={'sha256':sha(p),'bytes':p.stat().st_size}
write(D/'manifest.json',manifest)
for rel,f in manifest['files'].items():assert sha(D/rel)==f['sha256']
write(D/'READY.json',{'delivery_id':manifest['delivery_id'],'status':manifest['status'],
 'manifest':'manifest.json','manifest_sha256':sha(D/'manifest.json'),'character_pngs':34,
 'export_repairs':audit['export_repairs'],'runtime_import_glob':'runtime/character/*.png',
 'live_shadow':'single programmer oval; evidence/contact is disabled'})
print(json.dumps({'status':manifest['status'],'character_pngs':34,'export_repairs':audit['export_repairs'],'pinned_files':len(manifest['files'])}),flush=True)
