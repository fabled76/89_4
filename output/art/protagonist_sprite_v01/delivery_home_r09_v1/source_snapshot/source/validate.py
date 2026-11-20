from pathlib import Path
import json,hashlib,math
import numpy as np
from PIL import Image
from scipy.ndimage import label
import model as M
R=M.R;d=json.loads((R/'source/clips.json').read_text());rig=json.loads((R/'source/rig.json').read_text())
result=json.loads((R/'source/validation.json').read_text())
result['idle_analytic_loop_matches']=M.idle(1)[0].tobytes()==M.idle(0)[0].tobytes()
result['walk_analytic_loop_matches']=M.walk(1)[0].tobytes()==M.walk(0)[0].tobytes()
assert result['idle_analytic_loop_matches'] and result['walk_analytic_loop_matches']
ratio=np.array(rig['canonical_bone_lengths_px'])/np.array(rig['old_canonical_bone_lengths_px'])
assert np.allclose(ratio,.95,atol=1e-10)
result['bone_length_factor']=ratio.tolist();result['frames']={}
max_bone_error=0
for name,f in d['frames'].items():
    im=Image.open(R/'runtime/character'/f'{name}.png');a=np.asarray(im.getchannel('A'))
    assert im.size==(480,640) and im.mode=='RGBA' and a[0,0]==0
    labs,n=label(a>128);areas=np.bincount(labs.ravel());big=sorted(areas[1:].tolist(),reverse=True)
    det=[x for x in big[1:] if x>64]
    row={'detached_components_over_64px':det,'support_bottom_errors_px':{}}
    for side,j in f['joints'].items():
        h=np.array(j['hip']);k=np.array(j['knee']);ank=np.array(j['ankle'])
        error=np.abs(np.array([np.linalg.norm(k-h),np.linalg.norm(ank-k)])-M.LENGTHS)
        max_bone_error=max(max_bone_error,float(error.max()))
        if j['planted']:
            x,_=j['support_point'];y=j['reference_sole'][1]
            x0=max(0,int(x)-25);x1=min(480,int(x)+26);y0=int(y)-8;y1=min(640,int(y)+9)
            yy,xx=np.where(a[y0:y1,x0:x1]>128)
            row['support_bottom_errors_px'][side]=None if not len(yy) else float(yy.max()+y0-y)
    result['frames'][name]=row
result['max_bone_length_error_px']=max_bone_error
assert max_bone_error<1e-6
result['world_reference_drift']={}
for side in ('near','far'):
    runs=[];run=[]
    for i in range(M.WALK_N*2):
        name=d['clips']['walk'][i%M.WALK_N];f=d['frames'][name];j=f['joints'][side]
        if j['planted']:
            run.append(j['reference_sole'][0]+f['root_advance_px']+(i//M.WALK_N)*M.TRAVEL)
        elif run:runs.append(run);run=[]
    if run:runs.append(run)
    drift=max(float(np.ptp(r)) for r in runs)
    result['world_reference_drift'][side]=drift;assert drift<1e-8
for key in ('old','shortened'):
    im=Image.open(R/'source'/f'matched_{key}_proportions.png')
    b=im.getchannel('A').point(lambda v:255 if v>128 else 0).getbbox()
    result[f'{key}_alpha_bounds']=b
    result[f'{key}_apparent_height_m']=(b[3]-b[1])/(M.PPU*math.cos(math.radians(12)))
result['idle_unique_upper_images']=len({hashlib.sha256(Image.open(R/'runtime/character'/f'idle_{i:02d}.png').crop((0,0,480,420)).tobytes()).hexdigest() for i in range(M.IDLE_N)})
assert result['idle_unique_upper_images']>1
(R/'source/validation.json').write_text(json.dumps(result,indent=2))
print(json.dumps({'frames':len(d['frames']),'loop_matches':True,'idle_upper_states':result['idle_unique_upper_images'],
 'idle_fixed_lower_states':result['idle_lower_leg_images_unique'],'idle_fixed_contact_states':result['idle_contact_images_unique'],
 'max_bone_error':max_bone_error,'world_reference_drift':result['world_reference_drift'],
 'detached_parts':{k:v['detached_components_over_64px'] for k,v in result['frames'].items() if v['detached_components_over_64px']}},indent=2))
