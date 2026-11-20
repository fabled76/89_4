"""Read existing sources; publish a home-specific source/export map. No raster or Unity edits."""
from pathlib import Path
import hashlib,json,re
from PIL import Image,ImageChops

ROOT=Path(__file__).resolve().parents[4]
OUT=Path(__file__).resolve().parent
def rel(p): return Path(p).relative_to(ROOT).as_posix()
def sha(p): return hashlib.sha256(Path(p).read_bytes()).hexdigest()
def file_info(path):
    p=ROOT/path
    assert p.is_file(),path
    data={'path':path,'sha256':sha(p),'bytes':p.stat().st_size}
    if p.suffix.lower()=='.png':
        with Image.open(p) as im:
            data.update(format='PNG',mode=im.mode,canvas_px=list(im.size))
            if 'A' in im.getbands():
                a=im.getchannel('A');data['alpha_range']=list(a.getextrema());data['transparent_pixels']=a.histogram()[0]
                data['alpha_bounds_xyxy']=list(a.point(lambda x:255 if x>=8 else 0).getbbox())
    return data

legacy='output/art/motel_arrival_trial/v03_floor_integration/'
original='output/art/sideview_asset_pack_01/'
runtime='Assets/_Game/Art/CurrentPlayable/'
lm=json.loads((ROOT/legacy/'manifest.json').read_text())
oldhome=next(v for v in lm['views'] if v['name']=='home_phone')
layouts={l['asset']:l for l in oldhome['layers']}
prior=json.loads((ROOT/original/'manifest.json').read_text())
items=[]
issues={
 'telephone':'Noticeable elevated view and strong warm highlights; exact 12-degree compatibility NOT certified. Handset and cord are baked with base; cannot lift receiver independently. Legacy target rectangle stretched the image.',
 'radio_portable':'Near-front illustrated view; top/side not metrically calibrated. Antenna is baked with body. Warm surface shading remains; no automatic radio electricity or light rule.',
 'envelope':'Front-facing closed decorative envelope. No clue text baked. Slight legacy aspect correction must not be inherited silently.',
 'travel_bag':'Near-front illustrated view with some top visibility. Handle and body are one image. Sole/support point still needs final home placement review.'}
for ident in ['telephone','radio_portable','envelope','travel_bag']:
    master=file_info(original+'sprites/'+ident+'.png')
    export=file_info(legacy+'runtime/'+ident+'.png')
    unity=file_info(runtime+ident+'.png')
    importer=ROOT/(runtime+ident+'.png.meta')
    guid=re.search(r'^guid: (\w+)',importer.read_text(),re.M).group(1)
    scene=ROOT/'Assets/_Game/Scenes/CurrentPrologue.unity'
    box=prior['assets'][ident]['bounds'];x,y,w,h=box
    with Image.open(ROOT/master['path']) as im,Image.open(ROOT/export['path']) as ex:
        crop=im.convert('RGBA').crop((x,y,x+w,y+h))
        crop_equal=crop.size==ex.size and ImageChops.difference(crop,ex.convert('RGBA')).getbbox() is None
    items.append({'id':ident,'status':'SEPARATE_LEGACY_RASTER_AVAILABLE_HOME_CAMERA_REVIEW_PENDING',
      'master':master,'master_type':'Flat generated RGBA PNG; no layered painting source located',
      'layered_master':None,'export':export,'existing_unity_export':unity,'existing_unity_meta':file_info(runtime+ident+'.png.meta'),
      'existing_unity_guid':guid,'guid_referenced_by_CurrentPrologue':guid in scene.read_text(),
      'export_equals_current_unity':export['sha256']==unity['sha256'],
      'master_to_export':{'operation':'rectangular alpha-bounds crop, no resampling','crop_xywh':box,'exact_RGBA_crop_comparison':crop_equal,'tool':original+'tools/crop_exports.ps1','warning':'Historical tool exports the entire old pack to its old UnityImport directory. Do not run it as a home installer; copy only the chosen operation to a new revision.'},
      'generation_prompts':file_info(original+'prompts.json'),
      'legacy_placement_only':layouts[ident],
      'registration':'Legacy pivotOnFullPNG and scale belong to old orthographicSize2.25, 8x4.5 scene, feetY=.5. Not a new home slot contract. Do not infer semantic base from alpha-bottom, particularly telephone cord.',
      'camera_and_separability_limits':issues[ident],
      'provenance':'Existing image_gen-generated cutout; no layered source, licensed external furniture photo or neutral albedo asserted. Retain original prompts and all old files.'})

base=file_info(legacy+'runtime/home_base.png')
for ident in ['window','curtains','door']:
    items.append({'id':ident,'status':'NOT_READY_AS_INDEPENDENT_HOME_SPRITE','master':base,
      'master_type':'Shared opaque flattened home background, not a separate or layered item source',
      'export':None,'layered_master':None,
      'separability':'Baked with wall, lighting, trim and surrounding surfaces; rectangular cropping would leave opaque room patches and would not reconstruct occluded edges.',
      'home_identity':'Retain the existing home window/curtain/wooden door appearance as reference. Do not substitute motel teal door, gas-station window or newer motel dressing.',
      'generation_prompts':[file_info(original+'prompts.json'),file_info(legacy+'prompts.json')],
      'prior_home_reference':file_info('output/art/prologue_compact_check_05/working_room_plate.png'),
      'camera':'Illustrated near-side-on legacy home; no exact 12-degree calibration or independent hinge/header/rod registration.',
      'next_step':'Needs a separately bounded home-specific extraction/edge reconstruction or an explicitly labelled placeholder by the shell owner. No new image produced in this audit.'})

froot='output/art/sprite_room_furniture_batch01/'
ready=json.loads((ROOT/froot/'READY.json').read_text())
fm=json.loads((ROOT/froot/ready['manifest']).read_text())
assert ready['manifest_sha256']==sha(ROOT/froot/ready['manifest'])
pins=[]
for a in fm['assets']:
    for obj in [a,a['shadow'],a['editable_source'],a['clean_master']]:
        assert sha(ROOT/froot/obj['file'])==obj['sha256'],obj['file']
    pins.append({'id':a['id'],'export':file_info(froot+a['file']),'contact_shadow':file_info(froot+a['shadow']['file']),
      'editable_ORA':file_info(froot+a['editable_source']['file']),
      'ORA_limit':'At gameplay resolution: artwork, separate contact layer and empty retouch layer. Artistic base is flattened generated imagery; not reconstructed paint strokes or separately editable wood/upholstery components.',
      'high_resolution_flat_master':file_info(froot+a['clean_master']['file']),
      'ground_anchor_px':a['ground_anchor_px'],'canvas_px':a['canvas_px'],'density':a['export_pixels_per_projected_metre'],
      'dimensions_m':a['dimensions_m'],'source_ground_anchor_px':a['source_ground_anchor_px'],
      'home_use':'Pinned reusable candidate. Preserve uniform scale; final home camera/slots and suitability must be checked. Do not copy motel composition.',
      'baked_light':a['baked_light']})
pin={'version':'1.0.0','status':'PINNED_READY_EXISTING_FURNITURE_CANDIDATES','source_READY':file_info(froot+'READY.json'),'source_manifest':file_info(froot+ready['manifest']),
 'prompts':file_info(froot+'source/prompts.json'),'desk_correction_prompt':file_info(froot+'source/desk_correction_prompt.txt'),
 'build_recipe':file_info(froot+'tools/BuildFurniture.cs'),'build_entry':file_info(froot+'tools/build.ps1'),
 'provenance':file_info(froot+'PROVENANCE.md'),'assets':pins,'no_moves':True}
(OUT/'furniture_pin_v01.json').write_text(json.dumps(pin,indent=2),encoding='utf-8')
mapping={'version':'1.0.0','status':'SOURCE_AUDIT_READY_NOT_ALL_HOME_ART_READY','date':'2026-11-20','project_root':str(ROOT),
 'scope':'Existing home sources only, plus pinned three-furniture candidates. No new art, raster cleanup, Unity edits, character changes or dependency moves.',
 'items':items,'furniture_pin':file_info(rel(OUT/'furniture_pin_v01.json')),
 'legacy_camera':lm['cameraProposal'],'legacy_floor':{'feet_world_y':lm['feetWorldY'],'reference_canvas':lm['canvas']},
 'new_home_camera':'Pending ProBuilder JournalistHome shell contract. The batch furniture is preprojected at12 degrees, density263.4146341463415. If home camera differs, disclose mismatch; no anisotropic fitting.',
 'current_home_legacy_plate':base,'existing_unity_home_plate':file_info(runtime+'home_base.png'),
 'cleanup_decision':'No demonstrated alpha-edge defect requiring pixel edits at this audit. Existing heavy warm shading and telephone top-view are lighting/projection limits, not fixable by truthful alpha cleanup. Preserve originals; inspect with final home camera and accepted light field before commissioning local changes.',
 'archive_disposition':'Preserve dependencies in place. Historical home plate/studies remain reference sources, not runtime background recommendation. Only programmer may perform verified dependency-aware archival.',
 'handoff':'Docs/Handoffs/ENVIRONMENT_HOME.md'}
(OUT/'source_map_v01.json').write_text(json.dumps(mapping,indent=2),encoding='utf-8')
(OUT/'READY.json').write_text(json.dumps({'status':'READY','scope':'Versioned source audit and furniture pin only. Missing separate home window/curtains/door and final camera validation remain explicitly pending.','map':'source_map_v01.json','map_sha256':sha(OUT/'source_map_v01.json'),'furniture_pin':'furniture_pin_v01.json','handoff':'Docs/Handoffs/ENVIRONMENT_HOME.md'},indent=2),encoding='utf-8')
print(json.dumps({'items':[(a['id'],a['status']) for a in items],'pinned_furniture':[a['id'] for a in pins],'crop_matches':{a['id']:a['master_to_export']['exact_RGBA_crop_comparison'] for a in items if 'master_to_export' in a}},indent=2))
