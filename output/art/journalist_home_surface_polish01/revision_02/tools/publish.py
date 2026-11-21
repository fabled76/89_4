"""Validate finished R02 rasters and publish colour/UV contract. No image editing."""
from pathlib import Path
import json,hashlib,re,shutil
import numpy as np
from PIL import Image
R=Path(__file__).resolve().parent.parent;P=R.parents[3];BASE=R.parent
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def info(p):
    q=R/p;assert q.is_file(),p
    return {'file':p,'sha256':sha(q),'bytes':q.stat().st_size}
def rgb(p):return np.asarray(Image.open(p).convert('RGB'),dtype=np.float64)/255
cfg=json.loads((R/'settings.json').read_text());materials=[]
for name,uv,export in [('Warm_Plaster',cfg['wall_UvTransform'],'Stucco_HomeR02.png'),('Wood_Floor',cfg['floor_UvTransform'],'Wood_WideBoardsR02.png'),('Wood_LowerWall',cfg['lower_wall_UvTransform'],'Wood_WideBoardsR02.png')]:
    p=P/'Assets/_Game/Data/JournalistHome/Materials/SurfacePolish01'/f'{name}_Polish01.mat'
    snap=R/'source/materials'/p.name;snap.parent.mkdir(exist_ok=True);shutil.copy2(p,snap)
    m=re.search(r'- _Tint: \{r: ([^,]+), g: ([^,]+), b: ([^,]+), a: ([^}]+)\}',p.read_text());assert m
    materials.append({'material_reference':p.relative_to(P).as_posix(),'snapshot':info('source/materials/'+p.name),'new_texture':'exports/'+export,'KEEP_Tint_RGBA':[float(x) for x in m.groups()],'SET_UvTransform':uv,'do_not_apply_baked_tint_again':True})
swatches=[
 {'role':'plaster base pigment / proposed export mean','RGB8':[228,225,217],'hex':'#E4E1D9','applied_to':'PNG mean; not a second material multiplier'},
 {'role':'natural wood base pigment / proposed export mean','RGB8':[118,88,59],'hex':'#76583B','applied_to':'PNG mean, less orange than original [117.74,76.88,39.37]'},
 {'role':'wall tint / keep current','hex':'#D5B5A0','applied_to':'material _Tint once'},
 {'role':'floor tint / keep current','hex':'#D7BDA6','applied_to':'material _Tint once'},
 {'role':'lower wood tint / keep current','hex':'#96765D','applied_to':'material _Tint once, independent darker assignment'},
 {'role':'tobacco protagonist reference, NOT a recolour instruction','hex':'#705037','applied_to':'reference only; R10 files fixed'},
 {'role':'ivory neutral desk/bedding reference','hex':'#DCD0BD','applied_to':'reference only; furniture fixed'},
 {'role':'burgundy cloth accent reference','hex':'#7C4258','applied_to':'reference only; upholstery fixed'},
 {'role':'muted teal accent reference','hex':'#507F80','applied_to':'reference only, no new tint applied'},
 {'role':'exterior boundary plum-blue reference','hex':'#29233D','applied_to':'existing programmer boundary, not texture RGB'}]
contract={'delivery_id':'HOME_SURFACES_02','materials':materials,'swatches':swatches,'ownership':{'base':'Preferred PNG pigment/texture only','tint':'One material _Tint multiplication, KEEP captured current values','light':'Existing runtime field only; no lamp/neon/vignette in PNG','UV':'Keep geometry worldUV/2; set shader _UvTransform explicitly, do not rely on ignored _MainTex_ST'},'geometry':'Lower wall has no individual board divisions;8 image courses + declared repeat supply .283333m height. No geometric relief/shadow/collision claim.','floor':{'repeat_m':cfg['floor_repeat_m'],'courses':8,'board_width_m':.30,'long_axis':'world X','width_axis':'world Z','projected_spacing_px_at_960':.30*np.sin(np.pi/15)*180},'lower_wall':{'repeat_m':cfg['lower_wall_repeat_m'],'courses':8,'board_height_m':.85/3,'course_count_in_85cm_wainscot':3,'projected_height_px_at_960':(.85/3)*np.cos(np.pi/15)*180},'wall':{'repeat_m':[2,2],'plaster_large_form_target_m':[.2,.4],'note':'Authored target size, not a measured geometry dimension.'},'harmony':'Muted coral/ivory field and less orange natural wood support fixed tobacco/ivory/burgundy. No new palette, global LUT or purple cast; swatches are role references, not all colours must be painted into each room.'}
(R/'source/color_and_tiling_contract.json').write_text(json.dumps(contract,indent=2),encoding='utf-8')
checks={};assets=[]
for label,fn,target in [('wall','Stucco_HomeR02.png',cfg['wall_target_mean_RGB8']),('wood','Wood_WideBoardsR02.png',cfg['wood_target_mean_RGB8'])]:
    p=R/'exports'/fn;a=rgb(p);assert a.shape==(2048,2048,3)
    with Image.open(p) as im:assert im.getchannel('A').getextrema()==(255,255)
    mean=a.mean((0,1))*255;assert max(abs(mean-np.array(target)))<.25
    edge=[float(abs(a[:,0]-a[:,-1]).mean()*255),float(abs(a[0]-a[-1]).mean()*255)];assert max(edge)<.2
    f=np.fft.rfft2((a@np.array([.2126,.7152,.0722])));freq=np.sqrt(np.fft.fftfreq(2048)[:,None]**2+np.fft.rfftfreq(2048)[None,:]**2)
    energy=float((abs(f[freq>.12])**2).sum())
    row=a.mean((1,2));joints=[float(np.abs(np.diff(row[max(0,y-5):y+6])).max()) for y in [256*k for k in range(1,8)]] if label=='wood' else None
    checks[label]={'dimensions_px':[2048,2048],'opaque_alpha':'PASS','mean_RGB8':mean.tolist(),'opposite_edge_jump_8bit':edge,'high_frequency_energy_diagnostic':energy,'seven_internal_course_joint_signals':joints,'eight_courses':'layout+visual verified' if label=='wood' else None}
    assets.append({'id':label,'file':'exports/'+fn,'export':info('exports/'+fn),'canvas_px':[2048,2048],'color':'sRGB opaque','master':info('source/'+('Wood' if label=='wood' else 'Stucco')+'_art_edit.png'),'master_note':'Flat accepted1254-square imagegen art; uniformly resampled to2048, no extra source detail claimed. Settings+guide+accepted raster form editable recipe, not layered painting.','mean_RGB8':target})
for ident in ['warm','ambient']:
    a=np.array(Image.open(R/f'source/{ident}_R10.png').convert('RGBA'));b=np.array(Image.open(R/f'preview/{ident}_mockup_960.png').convert('RGBA'));mask=np.array(Image.open(R/f'source/{ident}_occluders.png').convert('RGBA'))
    assert a.shape==b.shape==(540,960,4)
    assert np.array_equal(a[mask[:,:,3]==255],b[mask[:,:,3]==255])
    assert np.array_equal(a[:151,:660],b[:151,:660])
    lum0=rgb(R/f'source/{ident}_R10.png')@np.array([.2126,.7152,.0722]);lum1=rgb(R/f'preview/{ident}_mockup_960.png')@np.array([.2126,.7152,.0722])
    regions={'panel':(555,302,625,395),'floor':(550,445,625,487),'jacket':(466,250,497,330),'trousers':(473,395,498,450),'hair':(482,186,501,198)} if ident=='warm' else {'panel':(380,292,450,397),'floor':(540,447,620,487),'jacket':(720,248,751,329),'trousers':(727,395,752,450),'hair':(736,186,755,198)}
    values={name:{'before_mean_Y_display':float(lum0[t:b,l:r].mean()),'offline_after_mean_Y_display':float(lum1[t:b,l:r].mean())} for name,(l,t,r,b) in regions.items()}
    checks[ident]={'fixed_opaque_foreground_exact_RGBA':'PASS','UI_exact_RGBA':'PASS','value_hierarchy_ROI_diagnostics':values,'note':'Display-luma ROI sampling, not an accessibility/physical-lighting certification. Warm core R10 is fixed; dim ambient can still merge dark trousers/floor.'}
deps=json.loads((R/'source/occluder_projection.json').read_text());external={}
for row in deps['warm']:
    for f in row['files']:
        pp=P/f;assert pp.exists();external[f]={'sha256':sha(pp),'role':'read-only foreground projection dependency; no new actor/prop export'}
for f in ['HANDOFF.md','PROVENANCE.md','source/prompts.json','preview/warm_comparison_960.png','preview/ambient_comparison_960.png','preview/neutral_material_comparison_960.png','preview/texture_comparison_960.png']:assert(R/f).exists()
files=sorted(p.relative_to(R).as_posix() for p in R.rglob('*') if p.is_file() and p.name not in ['manifest_v02.json','READY.json'])
manifest={'version':'2.0.0','delivery_id':'HOME_SURFACES_02','status':'READY_FOR_SCOPED_IMPORT_ENGINE_R02_REVIEW_PENDING','package_root':R.relative_to(P).as_posix(),'supersedes_preferred':'HOME_SURFACES_01; previous bytes preserved','assets':assets,'color_tiling_contract':info('source/color_and_tiling_contract.json'),'editable_recipe':[info('settings.json'),info('tools/build.ps1'),info('tools/FinishR02.cs'),info('source/eight_board_layout.png')],'checks':checks,'actual_current_engine_before':{'warm':'source/warm_R10.png','ambient':'source/ambient_R10.png','source_root':'output/journalist_home/camera_surface_polish/final','ambient_note':'Lights-off dim ambient, not a neutral-lit scene.'},'after_evidence':'OFFLINE screenshot UV-ratio mockups using frozen12deg/ortho1.5 projections and foreground masks, not actual R02 engine renders. Mip/filtering and exact receiving depth approximate. Neutral chart is computed material-only, not an engine neutral-lit room.','camera_reference':{'tilt_deg':12,'orthographic_size':1.5,'aspect':16/9,'canvas':[960,540],'projected_pixels_per_metre':180},'harmony_limits':['Fixed hero remains strongly orange under existing direct warm/neon illumination; propose separate light-field check after import, no hidden character recolour.','Dim ambient still reduces trouser/wood separation. No wall/floor texture can guarantee silhouette in arbitrarily weak ambient.','Existing furniture/window/curtain/door art is a fixed reference, not reprocessed to force colour matching.'],'external_read_only_mask_dependencies':external,'files':{p:{'sha256':sha(R/p),'bytes':(R/p).stat().st_size} for p in files}}
(R/'manifest_v02.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
ready={'status':'READY','delivery_id':'HOME_SURFACES_02','manifest':'manifest_v02.json','manifest_sha256':sha(R/'manifest_v02.json'),'exports':['exports/Stucco_HomeR02.png','exports/Wood_WideBoardsR02.png'],'color_tiling_contract':'source/color_and_tiling_contract.json','handoff':'HANDOFF.md','meaning':'One preferred larger/simpler material set; per-material UV changes required, no scene edits by designer. Actual R02 engine comparison pending.'}
(R/'READY.json').write_text(json.dumps(ready,indent=2),encoding='utf-8')
if not (BASE/'READY_v01.snapshot.json').exists():shutil.copy2(BASE/'READY.json',BASE/'READY_v01.snapshot.json')
pointer=dict(ready);pointer['delivery_root']='revision_02';pointer['manifest']='revision_02/manifest_v02.json';pointer['exports']=['revision_02/'+p for p in ready['exports']];pointer['color_tiling_contract']='revision_02/'+ready['color_tiling_contract'];pointer['handoff']='revision_02/HANDOFF.md'
(BASE/'READY.json').write_text(json.dumps(pointer,indent=2),encoding='utf-8')
print(json.dumps({'READY':'HOME_SURFACES_02','physical':{'floor_board_width_m':.3,'lower_wall_course_m':.85/3},'checks':checks},indent=2))
