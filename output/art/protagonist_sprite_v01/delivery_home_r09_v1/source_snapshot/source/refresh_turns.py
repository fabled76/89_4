import json
from PIL import Image
import model as M
R=M.R
d=json.loads((R/'source/clips.json').read_text())
for enter in (True,False):
    prefix='entry_turn' if enter else 'exit_turn'
    for i in range(3):
        name=f'{prefix}_{i:02d}';im,shadow,data=M.turn(i/3,enter)
        im.save(R/'runtime/character'/f'{name}.png');shadow.save(R/'runtime/contact'/f'{name}.png')
        sil=Image.new('RGBA',im.size,(255,255,255,0));sil.putalpha(im.getchannel('A'));sil.save(R/'runtime/silhouette'/f'{name}.png')
        d['frames'][name].update(data)
(R/'source/clips.json').write_text(json.dumps(d,indent=2))
print('Turn contours refreshed without alpha blending.')
