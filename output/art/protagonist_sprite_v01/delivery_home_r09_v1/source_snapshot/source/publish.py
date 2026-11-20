from pathlib import Path
import hashlib,json
from PIL import Image
R=Path(__file__).resolve().parents[1]
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
c=json.loads((R/'source/clips.json').read_text());v=json.loads((R/'source/validation.json').read_text())
names={n+'.png' for n in c['frames']};assert len(names)==34
for role in ('character','contact','silhouette'):
    assert {p.name for p in (R/'runtime'/role).glob('*.png')}==names
    for n in names:
        im=Image.open(R/'runtime'/role/n);im.load();assert im.size==(480,640) and im.mode=='RGBA'
assert sha(R/'source/owner_selected_unchanged.png')==sha(R.parent/'source/owner_selected_working_reference.png')
assert v['walk_analytic_loop_matches'] and v['idle_analytic_loop_matches']
assert all(not f['detached_components_over_64px'] for f in v['frames'].values())
m={'version':'revision_09_foot_notes','status':'PROPOSED_FOR_VISUAL_REVIEW','frames_per_role':34,'walk_frames':8,'idle_frames':8,'entry_frames':8,'exit_frames':8,'new_image_generation_calls':0,'Unity_integration':False,'method':'uniform distal arm weights; source-space thigh caps and opaque pelvis; single-contour turns','clip_contract':'source/clips.json','handoff':'HANDOFF.md','files':{}}
for p in sorted(R.rglob('*')):
    if p.is_file() and p.name!='manifest.json' and '__pycache__' not in p.parts:m['files'][p.relative_to(R).as_posix()]=sha(p)
(R/'manifest.json').write_text(json.dumps(m,indent=2))
p=R.parent/'manifest.json';d=json.loads(p.read_text());d['currentReviewManifest']='revision_09_foot_notes/manifest.json';d['status']='CURRENT_MOTION_REVIEW_R09';p.write_text(json.dumps(d,indent=2))
print(json.dumps({'frames':34,'walk_frames':8,'pinned_files':len(m['files']),'selected_original_preserved':True}))
