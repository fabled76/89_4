from pathlib import Path
import json,math,io,zipfile
import numpy as np
from PIL import Image,ImageDraw,ImageFont
import xml.etree.ElementTree as ET

R=Path(__file__).resolve().parents[1]
data=json.loads((R/'source/clips.json').read_text());rig=json.loads((R/'source/rig.json').read_text())
clips=data['clips'];records=data['frames'];PPU=rig['PPU'];D=rig['cycle_distance_m']*PPU
F=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',16)
SM=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',13)
room=Image.open(R/'source/room_reference.png').convert('RGBA')
cache={}
def img(kind,name):
    key=(kind,name)
    if key not in cache:cache[key]=Image.open(R/'runtime'/kind/f'{name}.png').convert('RGBA')
    return cache[key]

timeline=[]
def add(name,advance,label):
    timeline.append({'frame':name,'root_advance_px':advance,'duration_s':records[name]['duration_s'],'phase_label':label})
for cycle in range(2):
    for name in clips['walk']:add(name,cycle*D+records[name]['root_advance_px'],'profile walk')
base=2*D
for name in clips['exit_step']:add(name,base+records[name]['root_advance_px'],'settling step')
base+=rig['exit_distance_m']*PPU
for name in clips['exit_turn']:add(name,base,'turning to 3/4')
for name in clips['idle']:add(name,base,'3/4 idle / planted feet')
for name in clips['entry_turn']:add(name,base,'turning to profile')
for name in clips['entry_step']:add(name,base+records[name]['root_advance_px'],'first step')
base+=rig['entry_distance_m']*PPU
for name in clips['walk']:add(name,base+records[name]['root_advance_px'],'profile walk')
end=base+D

def label(im,text):
    d=ImageDraw.Draw(im);d.rectangle((7,6,953,31),fill=(237,229,213,255))
    d.text((14,11),text,font=SM,fill='#302f31')
def compose(ground,name,root,caption):
    result=ground.copy();offset=(round(root[0]-240),round(root[1]-610))
    result.alpha_composite(img('contact',name),offset);result.alpha_composite(img('character',name),offset)
    result=result.resize((960,540),Image.Resampling.LANCZOS)
    label(result,caption)
    return result.convert('RGB')

room_frames=[];neutral_frames=[];durations=[]
neutral=Image.new('RGBA',(1920,1080),'#b5b0a6');nd=ImageDraw.Draw(neutral)
nd.line((0,933,1920,933),fill='#817d78',width=2)
for x in range(80,1900,round(PPU*.25)):nd.line((x,925,x,943),fill='#817d78',width=2)
for e in timeline:
    root=(640+e['root_advance_px'],930)
    caption='R09 / OFFLINE / '+e['phase_label']+' / fixed shared textures'
    room_frames.append(compose(room,e['frame'],root,caption))
    neutral_frames.append(compose(neutral,e['frame'],root,caption))
    durations.append(round(e['duration_s']*1000))
# An explicit separator distinguishes traversal replay from animation loop boundaries.
reset=Image.new('RGB',(960,540),'#b5b0a6');rd=ImageDraw.Draw(reset)
rd.text((290,235),'PREVIEW RESTART',font=F,fill='#302f31')
rd.text((245,265),'Traversal returns to the starting position.',font=F,fill='#302f31')
room_frames.append(reset);neutral_frames.append(reset);durations.append(300)

def animation(frames,duration,path):
    frames=[x.convert('RGB') for x in frames]
    frames[0].save(path.with_suffix('.webp'),save_all=True,append_images=frames[1:],duration=duration,loop=0,lossless=True,method=4)
    # Train one palette from multiple phases; never derive a new palette for each frame.
    ids=np.linspace(0,len(frames)-1,min(8,len(frames)),dtype=int)
    strip=Image.new('RGB',(frames[0].width,frames[0].height*len(ids)))
    for i,j in enumerate(ids):strip.paste(frames[int(j)],(0,i*frames[0].height))
    palette=strip.quantize(colors=256)
    indexed=[f.quantize(palette=palette,dither=Image.Dither.NONE) for f in frames]
    # GIF uses centiseconds: 125 ms idle holds alternate 120/130 ms, preserving 4 s.
    total=0;prev=0;gifdt=[]
    for ms in duration:
        total+=ms;tick=round(total/10)*10;gifdt.append(max(10,tick-prev));prev=tick
    indexed[0].save(path.with_suffix('.gif'),save_all=True,append_images=indexed[1:],duration=gifdt,loop=0,optimize=False,disposal=2)

animation(room_frames,durations,R/'previews/walk_settle_idle_walk_960')
print('Room sequence encoded',flush=True)
animation(neutral_frames,durations,R/'previews/neutral_sequence_960')
print('Neutral sequence encoded',flush=True)

# Standalone idle inspection: exact source density, 2x the 960 gameplay presentation.
idle_frames=[]
for name in clips['idle']:
    g=Image.new('RGBA',(480,640),'#b5b0a6')
    g.alpha_composite(img('contact',name));g.alpha_composite(img('character',name))
    ImageDraw.Draw(g).text((12,8),'3/4 IDLE / 4 s / 2x gameplay inspection',font=SM,fill='#302f31')
    idle_frames.append(g.convert('RGB'))
animation(idle_frames,[500]*8,R/'previews/idle_inspection_2x')

# Seamless camera-follow walk inspection. Ground tick spacing divides the cycle travel.
walk_frames=[]
for name in clips['walk']:
    rec=records[name];g=Image.new('RGBA',(1920,1080),'#b5b0a6');d=ImageDraw.Draw(g)
    d.line((0,933,1920,933),fill='#817d78',width=2)
    spacing=D/4;shift=rec['root_advance_px']%spacing
    for k in range(-2,40):
        x=round(k*spacing-shift);d.line((x,925,x,943),fill='#817d78',width=2)
    walk_frames.append(compose(g,name,(960,930),'R09 / profile walk / camera follows root / ground moves / .72 m/s'))
animation(walk_frames,[120]*8,R/'previews/walk_profile_loop_960')
room_frames[8].save(R/'previews/walk_profile_still_960.png')
idle_index=next(i for i,e in enumerate(timeline) if e['frame']=='idle_04')
room_frames[idle_index].save(R/'previews/idle_three_quarter_still_960.png')

# Foot pressure/rocker inspection uses actual rendered pixels and recorded heel/toe pivots.
foot_board=Image.new('RGB',(1200,260),'#b5b0a6');d=ImageDraw.Draw(foot_board)
for col,i in enumerate((0,1,3,4,6)):
    name=f'walk_{i:02d}';part=img('character',name).crop((110,465,410,640))
    tile=Image.new('RGBA',part.size,'#b5b0a6');tile.alpha_composite(part)
    foot_board.paste(tile.resize((240,140),Image.Resampling.LANCZOS),(col*240,60))
    j=records[name]['joints']['near']
    tag='heel' if j['support_pivot']<0 and j['planted'] else 'toe' if j['support_pivot']>0 and j['planted'] else 'sole' if j['planted'] else 'swing'
    d.text((col*240+8,10),f'{i:02d} / {tag}',font=F,fill='#302f31')
    d.text((col*240+8,218),f'boot angle {j["pitch_deg"]:.1f} deg',font=SM,fill='#302f31')
foot_board.save(R/'previews/foot_rocker_inspection.png')

(R/'source/preview_timeline.json').write_text(json.dumps({'frames':timeline,'duration_s_without_reset':sum(durations[:-1])/1000,
    'restart_card_s':.3,'root_start_1920':[640,930],'root_travel_px':end,'root_travel_m':end/PPU},indent=2))
print('Idle, walk loop and foot inspection encoded',flush=True)
