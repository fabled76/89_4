"""Read-only raster/structure checks and metadata publication. No image editing."""
from pathlib import Path
import hashlib,json
import numpy as np
from PIL import Image

R=Path(__file__).resolve().parent.parent
P=R.parents[2]
def sha(p): return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def info(p):
    q=R/p
    return {'file':p,'sha256':sha(q),'bytes':q.stat().st_size}
def rgb(p): return np.asarray(Image.open(p).convert('RGB'),dtype=np.float64)/255

settings=json.loads((R/'settings.json').read_text())
records=[]; checks={}
for name,role in [('Stucco','wall'),('Wood','floor_and_lower_wall')]:
    source=R/'source'/f'{name}_Quiet_original.png'
    live=P/'Assets/_Game/Art/JournalistHome/Surfaces'/f'{name}_Quiet.png'
    assert sha(source)==sha(live),'Input changed; review current owner source before publishing'
    target=R/'exports'/f'{name}_HomePolish01.png'
    a=rgb(source);b=rgb(target)
    assert a.shape==b.shape==(2048,2048,3)
    with Image.open(target) as im:
        assert im.getchannel('A').getextrema()==(255,255)
    delta=(b.mean((0,1))-a.mean((0,1)))*255
    assert np.max(np.abs(delta))<.1
    l0=a@np.array([.2126,.7152,.0722]);l1=b@np.array([.2126,.7152,.0722])
    f0=np.fft.rfft2(l0-l0.mean());f1=np.fft.rfft2(l1-l1.mean())
    fy=np.fft.fftfreq(2048)[:,None];fx=np.fft.rfftfreq(2048)[None,:];freq=np.sqrt(fy*fy+fx*fx)
    hi=freq>.12;lo=(freq>0)&(freq<.003)
    hf=float(np.sqrt((np.abs(f1[hi])**2).sum()/(np.abs(f0[hi])**2).sum()))
    low_retain=float(np.sqrt((np.abs(f1[lo])**2).sum()/(np.abs(f0[lo])**2).sum()))
    phase=float(np.real((f1[lo]*f0[lo].conj()).sum())/np.sqrt((np.abs(f1[lo])**2).sum()*(np.abs(f0[lo])**2).sum()))
    before_seam=[float(np.abs(a[:,0]-a[:,-1]).mean()*255),float(np.abs(a[0]-a[-1]).mean()*255)]
    after_seam=[float(np.abs(b[:,0]-b[:,-1]).mean()*255),float(np.abs(b[0]-b[-1]).mean()*255)]
    assert hf<.85 and phase>.98
    assert all(x<=y+.5 for x,y in zip(after_seam,before_seam))
    checks[name]={'dimensions':'PASS','original_live_bytes_unchanged':True,'opaque_alpha':'PASS','mean_RGB_delta_8bit':delta.tolist(),'high_frequency_RMS_ratio_vs_original':hf,'low_frequency_RMS_retention':low_retain,'low_frequency_phase_correlation':phase,'opposite_edge_jump_before_8bit':before_seam,'opposite_edge_jump_after_8bit':after_seam,'note':'Frequency and edge metrics are processing diagnostics, not aesthetic approval or proof of seamless Unity sampling.'}
    records.append({'id':name.lower(),'role':role,'source':info(f'source/{name}_Quiet_original.png'),'live_source':str(live.relative_to(P)).replace('\\','/'),'export':info(f'exports/{name}_HomePolish01.png'),'canvas_px':[2048,2048],'color':'sRGB; opaque coverage; source channel means preserved','input_guide':info(f'source/{name}_detail_edit.png'),'guide_note':'Built-in image_gen returned1254x1254. Only a3-4% medium-frequency residual is used, aligned by uniform resizing to2048. Main material input is NEVER rescaled; original broad pattern and UV phase own structure. Guide contribution fades to zero at tile edges.','processing':settings['wall' if name=='Stucco' else 'wood'],'physical_repeat_m':2.0,'UV':'Unchanged geometry world UV /2, material _UvTransform [1,1,0,0]; same phase and orientation. Repeat, mipmaps, sRGB, no normal-map or displacement change.'})

src=np.asarray(Image.open(R/'source/room_reference.png').convert('RGBA'))
dst=np.asarray(Image.open(R/'preview/room_after_detail_mockup_1600.png').convert('RGBA'))
mask=np.asarray(Image.open(R/'source/mockup_surface_mask.png').convert('RGB'))
assert np.array_equal(src[np.all(mask==0,axis=2)],dst[np.all(mask==0,axis=2)])
checks['mockup']={'outside_surface_mask':'exact_RGBA_unchanged','UI_character_furniture_props':'protected by explicit exclusion regions','source':'output/journalist_home/verified/home-start-en-1600.png','evidence_limit':'Last available verified frame, captured before owner R10 art replacement; preserved exactly as a review reference. Not current R10/engine integration evidence. Selective screen-space detail mockup, NOT a texture-mapped Unity render or proof of exact UV sampling.'}
assert sha(R/'source/room_reference.png')==sha(P/checks['mockup']['source'])
for path in ['HANDOFF.md','PROVENANCE.md','source/tint_contract.json','preview/room_comparison_960.png','preview/texture_crops_960.png','source/current_materials/Warm_Plaster.mat','source/current_materials/Wood_Floor.mat','source/current_materials/Wood_LowerWall.mat']:
    assert (R/path).exists(),path
files=sorted(p.relative_to(R).as_posix() for p in R.rglob('*') if p.is_file() and p.name not in ['manifest_v01.json','READY.json'])
manifest={'version':'1.0.0','delivery_id':'HOME_SURFACES_01','status':'READY_FOR_PROGRAMMER_IMPORT_AESTHETIC_ENGINE_REVIEW_PENDING','scope':'One preferred wall+wood surface treatment. No Assets/Unity edits, hero/furniture changes or new room.','assets':records,'material_contract':info('source/tint_contract.json'),'master_type':'Parameterized processing of flat source rasters + retained accepted detail guides. No layered painting master claimed. Settings and executable C# recipe are the editable source.','recipe':info('settings.json'),'build_entry':info('tools/build.ps1'),'tool':'Built-in image_gen for two bounded detail guides, System.Drawing/C# for periodic scale-band reconstruction and technical previews. Python/Pillow/NumPy inspect only.','checks':checks,'limitations':['No baked lamp, neon, vignette or transition. Current mean pigment remains; material owns tint and runtime field owns illumination.','Screen-space offline mockup approximates texture hierarchy; programmer must compare actual post-import UV/mip sampling in current R10 home.','No new palette or alternative packages. Existing wood used on floor and lower wall with different existing material tints; all three material mappings explicit.'],'files':{p:{'sha256':sha(R/p),'bytes':(R/p).stat().st_size} for p in files}}
(R/'manifest_v01.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
(R/'READY.json').write_text(json.dumps({'status':'READY','delivery_id':'HOME_SURFACES_01','manifest':'manifest_v01.json','manifest_sha256':sha(R/'manifest_v01.json'),'exports':['exports/Stucco_HomePolish01.png','exports/Wood_HomePolish01.png'],'tint_contract':'source/tint_contract.json','handoff':'HANDOFF.md','meaning':'Preferred two-texture derivative set ready for scoped import; current R10 Unity comparison pending'},indent=2),encoding='utf-8')
print(json.dumps(checks,indent=2))
