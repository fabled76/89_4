from pathlib import Path
import json,hashlib,math
import numpy as np
from PIL import Image,ImageDraw,ImageFont
from scipy.ndimage import map_coordinates
import model as M
R=M.R
F=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',18)
clips={};records={}
def save(name,state,duration,advance=0):
    im,shadow,data=state
    im.save(R/'runtime/character'/f'{name}.png');shadow.save(R/'runtime/contact'/f'{name}.png')
    sil=Image.new('RGBA',im.size,(255,255,255,0));sil.putalpha(im.getchannel('A'))
    sil.save(R/'runtime/silhouette'/f'{name}.png')
    records[name]={'file':f'{name}.png','duration_s':duration,'root_advance_px':float(advance),
                   'root_advance_m':float(advance/M.PPU),**data}
    return name
clips['walk']=[save(f'walk_{i:02d}',M.walk(i/M.WALK_N),M.WALK_DT,M.TRAVEL*i/M.WALK_N) for i in range(M.WALK_N)]
print('Walk rendered',flush=True)
clips['idle']=[save(f'idle_{i:02d}',M.idle(i/M.IDLE_N),M.IDLE_DT) for i in range(M.IDLE_N)]
print('Idle rendered',flush=True)
clips['entry_turn']=[save(f'entry_turn_{i:02d}',M.turn(i/3,True),.12) for i in range(3)]
clips['entry_step']=[]
for i in range(5):
    state,d=M.entry(i/5);clips['entry_step'].append(save(f'entry_step_{i:02d}',state,.12,d))
print('Idle to walk rendered',flush=True)
clips['exit_step']=[]
for i in range(5):
    state,d=M.exit_step(i/5);clips['exit_step'].append(save(f'exit_step_{i:02d}',state,.12,d))
clips['exit_turn']=[save(f'exit_turn_{i:02d}',M.turn(i/3,False),.12) for i in range(3)]
save('settled_three_quarter',M.idle(0),0)
save('settled_profile',M.settled(1),0)
print('Walk to idle rendered',flush=True)
def sha(p):return hashlib.sha256(p.read_bytes()).hexdigest()
assert sha(R/'runtime/character/entry_step_00.png')==sha(R/'runtime/character/settled_profile.png')
assert sha(R/'runtime/character/entry_turn_00.png')==sha(R/'runtime/character/idle_00.png')
assert sha(R/'runtime/character/exit_step_00.png')==sha(R/'runtime/character/walk_00.png')
assert sha(R/'runtime/character/exit_turn_00.png')==sha(R/'runtime/character/settled_profile.png')
assert M.entry(1)[0][0].tobytes()==M.walk(0)[0].tobytes()
assert M.turn(1,False)[0].tobytes()==M.idle(0)[0].tobytes()

# A true matched source comparison: identical torso/head/arm masters and foot convention.
new=M.idle(0)[0]
snap=[]
def foot_info(im,j,sole_x):
    a=np.asarray(im.getchannel('A'));yy,xx=np.where((a>128)&(np.indices(a.shape)[0]>j[2,1]+6))
    pts=np.column_stack((xx,yy)).astype(float);bot=pts[:,1].max();band=pts[pts[:,1]>=bot-4]
    hx=band[:,0].min();tx=band[:,0].max()
    return {'points':pts-j[2],'heel':np.array([hx,pts[np.abs(pts[:,0]-hx)<1.1,1].max()])-j[2],
            'toe':np.array([tx,pts[np.abs(pts[:,0]-tx)<1.1,1].max()])-j[2],
            'sole':np.array([sole_x,bot])-j[2]}
for view in (M.Q,M.P):
    snap.append((view,view.j.copy(),view.limbs.copy(),view.foot.copy()))
    view.j=view.old_j.copy()
    for n in ('leg','leg_far'):
        view.limbs[n]=M.Limb(view.old_legs[n],view.old_j,True)
        view.foot[n]=foot_info(view.old_legs[n],view.old_j,43 if view is M.Q else 52.5)
old_lengths=M.LENGTHS.copy();old_stand=M.STAND_HIP
M.LENGTHS=(np.linalg.norm(np.diff(M.Q.old_j,axis=0),axis=1)+np.linalg.norm(np.diff(M.P.old_j,axis=0),axis=1))/2
M.STAND_HIP=291.5
old=M.idle(0)[0]
for view,j,limbs,foot in snap:view.j=j;view.limbs=limbs;view.foot=foot
M.LENGTHS=old_lengths;M.STAND_HIP=old_stand
old.save(R/'source/matched_old_proportions.png');new.save(R/'source/matched_shortened_proportions.png')
comparison=Image.new('RGBA',(960,680),'#b5b0a6')
comparison.alpha_composite(old,(0,20));comparison.alpha_composite(new,(480,20))
d=ImageDraw.Draw(comparison);d.line((0,630,960,630),fill='#817b75',width=1)
d.text((20,15),'MATCHED OLD / original hip-to-ankle',font=F,fill='#302f31')
d.text((500,15),'PROPOSED / leg bones -5% / boots unchanged',font=F,fill='#302f31')
d.text((22,648),'Same head/torso size; no return scaling to 1.80 m.',font=F,fill='#302f31')
comparison.save(R/'previews/proportions_matched.png')

stability=[] # Continuous source masters replace the R06 cutout torso.
idle_lower={sha(R/'runtime/contact'/f'idle_{i:02d}.png') for i in range(M.IDLE_N)}
lower_hashes={hashlib.sha256(Image.open(R/'runtime/character'/f'idle_{i:02d}.png').crop((0,420,480,640)).tobytes()).hexdigest() for i in range(M.IDLE_N)}
assert len(idle_lower)==1 and len(lower_hashes)==1
validation={'transition_endpoint_hashes_match':True,'idle_contact_images_unique':len(idle_lower),
            'idle_lower_leg_images_unique':len(lower_hashes),'material_recovery':stability}
(R/'source/validation.json').write_text(json.dumps(validation,indent=2),encoding='utf-8')
params={'leg_factor':M.LEG_SCALE,'source_hip_to_ankle_Y_before':288,'source_hip_to_ankle_Y_after':273.6,
 'profile_hip_registration_offset_px':[16,0],'pelvis_method':'opaque trouser-source hull joining both thigh roots','canonical_bone_lengths_px':M.LENGTHS.tolist(),'old_canonical_bone_lengths_px':(M.LENGTHS/.95).tolist(),
 'pelvis_rest_shift_px':M.SHORTENING,'old_declared_nominal_height_m':1.8,
 'new_declared_nominal_height_m':1.8-M.SHORTENING/(M.PPU*math.cos(math.radians(12))),
 'boot_scaling':1,'head_scaling':1,'torso_scaling':1,'root_px':[240,610],
 'PPU':M.PPU,'walk_period_s':M.PERIOD,'walk_speed_m_s':M.SPEED,'cycle_distance_m':M.TRAVEL/M.PPU,
 'idle_period_s':M.IDLE_N*M.IDLE_DT,'entry_distance_m':M.ENTRY_DISTANCE/M.PPU,'exit_distance_m':M.EXIT_DISTANCE/M.PPU,
 'entry_step_root_curve':{'type':'cubic Hermite','duration_s':.6,'start_speed_m_s':0,'end_speed_m_s':M.SPEED},
 'exit_step_root_curve':{'type':'cubic Hermite','duration_s':.6,'start_speed_m_s':M.SPEED,'end_speed_m_s':0},
 'upper_body_source_method':'one continuous fixed raster per view, deforming through neck/collar/shoulder; historical view RGB differs',
 'foot_rocker':{'heel_deg':-10,'heel_to_flat_phase':[0,.12],'sole_phase':[.12,.44],'toe_deg':16,'toe_phase':[.44,.6],
 'swing_max_sole_clearance_px':18},'views':{'idle':'three_quarter','walk':'profile','turn':'single opaque source contour with geometric width/arm projection and far-foot reposition'}}
(R/'source/rig.json').write_text(json.dumps(params,indent=2),encoding='utf-8')
(R/'source/clips.json').write_text(json.dumps({'sample_convention':'start of each displayed interval; exclude duplicate terminal sample',
 'endpoint_references':{'walk':'walk_00','idle':'idle_00','entry_turn':'settled_profile','entry_step':'walk_00','exit_step':'settled_profile','exit_turn':'idle_00'},
 'clip_end_root_m':{'walk':M.TRAVEL/M.PPU,'idle':0,'entry_turn':0,'entry_step':M.ENTRY_DISTANCE/M.PPU,'exit_step':M.EXIT_DISTANCE/M.PPU,'exit_turn':0},
 'clips':clips,'frames':records},indent=2),encoding='utf-8')
print('Exported',len(records),'frames; fixed idle soles and transition endpoints verified.',flush=True)
