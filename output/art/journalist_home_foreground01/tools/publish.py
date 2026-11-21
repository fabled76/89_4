"""Read-only package/placement checks. READY is written last."""
from pathlib import Path
import json,hashlib,math
import numpy as np
from PIL import Image
R=Path(__file__).resolve().parent.parent;P=R.parents[2]
def sha(p):return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def info(p):
    q=R/p;assert q.is_file(),p
    return {'file':p,'sha256':sha(q),'bytes':q.stat().st_size}
contract=json.loads((R/'source/slot_contract.json').read_text())
live=P/'output/journalist_home/foreground01/slot_contract.json'
assert sha(live)==sha(R/'source/slot_contract.json'),'Programmer slot changed; refresh registration'
reg=json.loads((R/'source/registration.json').read_text())
alpha=json.loads((R/'source/alpha_report.json').read_text())
place=json.loads((R/'source/placement.json').read_text())
assert reg['canvas_px']==[int(contract['canvasPixels']['x']),int(contract['canvasPixels']['y'])]==[256,1024]
assert abs(reg['export_pixels_per_projected_metre']-contract['pixelsPerUnit'])<1e-8
assert reg['pivot_normalized']==[contract['pivot']['x'],contract['pivot']['y']]==[.5,0]
assert alpha['sha256']==sha(R/'sprites/cabinet_edge.png')
assert alpha['coverage_components']==1 and alpha['opaque_core_samples']=='PASS'
assert abs(reg['projected_size_m'][0]-.6)<1e-6 and abs(reg['projected_size_m'][1]-2.4)<1e-6
w,h=reg['canvas_px'];ppu=reg['export_pixels_per_projected_metre'];left,right=alpha['alpha_bounds_xyxy'][0::2]
world_min=contract['worldFootAnchor']['x']+(left-.5*w)/ppu
canvas_min=contract['worldFootAnchor']['x']-.5*w/ppu
assert canvas_min>=contract['opaqueContourMinimumWorldX']-1e-6
assert world_min>3.08+.32
before=np.array(Image.open(R/'source/clean960.png').convert('RGBA'))
after=np.array(Image.open(R/'preview/mockup960.png').convert('RGBA'))
assert before.shape==after.shape==(540,960,4)
d=np.any(before!=after,axis=2);ys,xs=np.where(d);assert len(xs)>0
assert xs.min()>=935
assert np.array_equal(before[:,:935],after[:,:935]),'Protected current objects/hero/UI changed'
checks={'alpha':'one connected coverage component; core255; alpha0RGBzero','contract_registration':'PASS','camera':'actual saved ortho2.0,12deg,960x540; exact published pose','changed_pixel_bounds_960':[int(xs.min()),int(ys.min()),int(xs.max()+1),int(ys.max()+1)],'current_reference_protected_pixels':'x<935 exactly unchanged','canvas_world_min_x':canvas_min,'alpha8_world_min_x':world_min,'hero_path_plus_silhouette_max_world_x':3.40,'minimum_clearance_world_m':world_min-3.40,'camera_extreme_safety':'World-space alpha X>3.40 invariant under fixed orthographic X follow; actual engine travel/UI/ceiling checks still programmer-owned','opaque_pixels':alpha['opaque_pixels'],'soft_sigma_px_at_960':3.8*135/ppu}
requirements=['HANDOFF.md','PROVENANCE.md','settings.json','source/prompt.txt','source/cabinet_edge_generated.png','source/slot_contract.json','source/clean960.png','source/current960.png','source/placement.json','source/registration.json','preview/placement_comparison_960.png','preview/mockup960_labelled.png','preview/alpha_form_review_960.png']
for p in requirements:assert(R/p).is_file(),p
files=sorted(p.relative_to(R).as_posix() for p in R.rglob('*') if p.is_file() and p.name not in ['manifest_v01.json','READY.json'])
asset={'id':'cabinet_edge','file':'sprites/cabinet_edge.png','sha256':sha(R/'sprites/cabinet_edge.png'),'canvas_px':[256,1024],'alpha_bounds_px':alpha['alpha_bounds_xyxy'],'pixels_per_unit':ppu,'export_pixels_per_projected_metre':ppu,'pivot':[.5,0],'anchor_px':[128,1024],'anchor_semantics':'bottom-centre of cropped canvas, not visible furniture feet','world_canvas_size_m':reg['projected_size_m'],'world_anchor':[contract['worldFootAnchor'][x] for x in ['x','y','z']],'rotation_degrees':[12,0,0],'uniform_scale':[1,1,1],'sorting_order':300,'side':'right','material':{'shader':'Universal Render Pipeline/2D/Sprite-Unlit-Default','private':True,'renderer_color_RGBA':[1,1,1,1],'light_field_replacement':'exclude','no_second_tint':True},'import':{'sprite_mode':'Single','mesh_type':'Full Rect','wrap':'Clamp','filter':'Bilinear','sRGB':True,'alpha_is_transparency':True,'mipmaps':'off for first scoped review','compression':'uncompressed for first scoped review'},'source_master':info('source/cabinet_edge_generated.png'),'source_type':'Flat imagegen raster + exact mask/crop/colour recipe; not layered painting or3D asset','recipe':[info('settings.json'),info('tools/PrepareForeground.cs')],'contour_note':'Mirror original narrow corner and continue only its offscreen opaque plane; no contour stretch. Top/left feather, right/bottom deliberate crop.','baked_look':'Dark plum-brown pigment and tiny internal plane variation, no lamp/floor/cast shadow/fog.'}
manifest={'version':'1.0.0','delivery_id':'HOME_FOREGROUND_01','status':'READY_ART_AND_OFFLINE_PLACEMENT_CHECKED','assets':[asset],'contract':info('source/slot_contract.json'),'actual_reference_capture':info('source/clean960.png'),'actual_reference_source':'output/journalist_home/foreground01/clean960.png','placement':place,'checks':checks,'scope':'One right-edge cropped cabinet silhouette; no optional second object, no room generation, Unity writes, owner art overwrite, hero/surface/furniture edits.','evidence':'Offline composition on actual current saved-framing Unity capture. No imported-engine, ceiling/fade/order/travel acceptance claim. All reference pixels outside right fringe unchanged.','legacy_audit_note':'SOURCE_AUDIT records the initial pending-slot preparation. Final RIGHT256x1024 contract, registration and placement in this manifest supersede that provisional left proposal.','tool':'Built-in image_gen for one bounded edge asset; C#/System.Drawing technical mask/colour/crop/alpha and composition. Python/Pillow/NumPy inspect only.','files':{p:{'sha256':sha(R/p),'bytes':(R/p).stat().st_size} for p in files}}
(R/'manifest_v01.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
(R/'READY.json').write_text(json.dumps({'status':'READY','delivery_id':'HOME_FOREGROUND_01','manifest':'manifest_v01.json','manifest_sha256':sha(R/'manifest_v01.json'),'asset':'sprites/cabinet_edge.png','contract_sha256':sha(R/'source/slot_contract.json'),'handoff':'HANDOFF.md','meaning':'One preferred RIGHT-edge asset registered to programmer slot; offline proof complete, actual Unity import/travel checks pending'},indent=2),encoding='utf-8')
print(json.dumps({'status':'READY','asset':asset['file'],'checks':checks},indent=2))
