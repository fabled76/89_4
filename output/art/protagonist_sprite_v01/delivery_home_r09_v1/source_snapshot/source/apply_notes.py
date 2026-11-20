import json,hashlib
from PIL import Image
import model as M
R=M.R;old=R.parent/'revision_08_volume'
d=json.loads((R/'source/clips.json').read_text())
for i in (2,3,6):
    name=f'walk_{i:02d}';im,shadow,data=M.walk(i/8)
    im.save(R/'runtime/character'/f'{name}.png');shadow.save(R/'runtime/contact'/f'{name}.png')
    sil=Image.new('RGBA',im.size,(255,255,255,0));sil.putalpha(im.getchannel('A'));sil.save(R/'runtime/silhouette'/f'{name}.png')
    d['frames'][name].update(data)
(R/'source/clips.json').write_text(json.dumps(d,indent=2))
sha=lambda p:hashlib.sha256(p.read_bytes()).hexdigest()
for n in d['frames']:
    if n in ('walk_02','walk_03','walk_06'):continue
    for role in ('character','contact','silhouette'):
        assert sha(R/'runtime'/role/(n+'.png'))==sha(old/'runtime'/role/(n+'.png')),(role,n)
print('Updated 02,03,06. Every other runtime PNG is byte-identical to R08.')
