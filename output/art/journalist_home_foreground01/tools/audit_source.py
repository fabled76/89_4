from pathlib import Path
import re,json,hashlib,yaml
from PIL import Image
R=Path(__file__).resolve().parent.parent;P=R.parents[2]
scene=P/'Assets/_Game/Scenes/JournalistHome.unity';text=scene.read_text()
docs={}
for b in re.split(r'^--- !u!',text,flags=re.M)[1:]:
    head,body=b.split('\n',1);docs[int(re.match(r'(\d+) &(-?\d+)',head)[2])]=yaml.safe_load(body)
camera=next(v['Camera'] for v in docs.values() if 'Camera' in v)
goid=camera['m_GameObject']['fileID'];tr=next(v['Transform'] for v in docs.values() if 'Transform' in v and v['Transform']['m_GameObject']['fileID']==goid)
original=P/'output/art/home_wardrobe_trial01/wardrobe_background.png'
data={'status':'ART_PREPARED_FINAL_SLOT_PENDING','source_scene':'Assets/_Game/Scenes/JournalistHome.unity','scene_snapshot_sha256':hashlib.sha256(scene.read_bytes()).hexdigest(),'camera_saved':{'orthographic_size':camera['orthographic size'],'local_position':tr['m_LocalPosition'],'local_rotation':tr['m_LocalRotation'],'assumed_aspect':16/9,'D_at_1920':1080/(camera['orthographic size']*2)},'Editor_observation':'Read-only computer-use inventory found no open Unity Editor window. Programmer independently confirmed saved ortho2.0; no app launched or scene reset.','original_wardrobe':{'path':str(original.relative_to(P)),'sha256':hashlib.sha256(original.read_bytes()).hexdigest()},'prepared_asset':json.loads((R/'source/registration.json').read_text()),'expected_contract':'output/journalist_home/foreground01/','placement_note':'Single left-edge proposal only. Final root and proof require current capture/slot from programmer; no old ortho1.5 frame used as final proof.'}
(R/'SOURCE_AUDIT.json').write_text(json.dumps(data,indent=2),encoding='utf-8')
print(data['status'],data['camera_saved']['orthographic_size'])
