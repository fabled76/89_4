from pathlib import Path
import json,re,shutil,hashlib
R=Path(__file__).resolve().parent.parent
P=R.parents[2]
def digest(p):return hashlib.sha256(p.read_bytes()).hexdigest()
rows=[]
for name,export in [('Warm_Plaster','Stucco_HomePolish01.png'),('Wood_Floor','Wood_HomePolish01.png'),('Wood_LowerWall','Wood_HomePolish01.png')]:
    path=P/'Assets/_Game/Data/JournalistHome/Materials'/f'{name}.mat'
    dst=R/'source/current_materials'/path.name
    dst.parent.mkdir(parents=True,exist_ok=True);shutil.copy2(path,dst)
    raw=path.read_text();tint=re.search(r'- _Tint: \{r: ([^,]+), g: ([^,]+), b: ([^,]+), a: ([^}]+)\}',raw)
    assert tint
    rows.append({'material':path.relative_to(P).as_posix(),'snapshot':'source/current_materials/'+path.name,'snapshot_sha256':digest(path),'suggested_export':'exports/'+export,'tint_RGBA_KEEP':[float(v) for v in tint.groups()],'_UvTransform_KEEP':[1,1,0,0],'keep_UV_mesh_and_phase':True,'do_not_change_other_material_knobs':True})
for n in ['TextureProvenance.json','TextureLicense.txt']:
    shutil.copy2(P/'Assets/_Game/Art/JournalistHome/Surfaces'/n,R/'source'/n)
shutil.copy2(P/'Docs/Handoffs/ENVIRONMENT_HOME.md',R/'source/ENVIRONMENT_HOME.before.md')
contract={'version':'HOME_SURFACES_01','ownership':{'PNG':'Existing average pigment and quiet photographic material structure, no room tint/light/edge fade baked. Mean channel values preserved.','material':'KEEP existing _Tint values below; no second coral grade or wood recolour. No adjustments to character/props/materials by designer.','light':'Existing per-renderer SharedLightField owns lighting; no new light effect supplied.','lower_wall':'Reuse the exact same wood export as floor; KEEP separate darker Wood_LowerWall tint. This is deliberate material assignment, not an extra baked derivative.'},'shader':'Assets/_Game/Shaders/SpriteLightLab/SharedLightField.shader','shader_note':'Current shader samples _MainTex * _Tint then authored illumination. Serialized _BaseMap/_BaseColor are retained compatibility properties; _Saturation/_Contrast on wall are not used by this shader. Do not infer a working control merely from serialized leftovers. Programmer should wire applicable _MainTex and keep compatible _BaseMap in sync.','materials':rows,'import_suggestion':{'type':'Default','sRGB':True,'wrap':'Repeat','mipmaps':True,'max_size':2048,'compression':'Uncompressed for comparison','dimensions_px':[2048,2048],'physical_repeat_m':2,'note':'Preserve actual current world-UV /2 mapping, phase and orientation; no new tiling multiplier.'},'agreement':'Designer proposal is intentionally compatible with the captured current material tints/UVs. Programmer owns import/scene and verifies any later owner changes; no cross-thread approval or engine test claimed.'}
(R/'source/tint_contract.json').write_text(json.dumps(contract,indent=2),encoding='utf-8')
print('Current material tint/UV contract captured; input materials not changed.')
