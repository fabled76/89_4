"""Read-only projection of existing scene objects for accurate offline review masks."""
from pathlib import Path
import re,json,yaml,struct
import numpy as np
R=Path(__file__).resolve().parent.parent;P=R.parents[3]
scene=P/'Assets/_Game/Scenes/JournalistHome.unity'
def docs(text):
    out={}
    for block in re.split(r'^--- !u!',text,flags=re.M)[1:]:
        head,body=block.split('\n',1);kind,ident=re.match(r'(\d+) &(-?\d+)',head).groups();out[int(ident)]=(int(kind),yaml.safe_load(body))
    return out
d=docs(scene.read_text());go={k:v['GameObject'] for k,(t,v) in d.items() if t==1};tr={k:v['Transform'] for k,(t,v) in d.items() if t==4}
bygo={v['m_GameObject']['fileID']:k for k,v in tr.items()}
guid={}
for p in (P/'Assets/_Game').rglob('*.meta'):
    m=re.search(r'^guid: (\w+)',p.read_text(errors='replace'),re.M)
    if m:guid[m[1]]=Path(str(p)[:-5])
def active(t):
    q=tr[t]
    if not go[q['m_GameObject']['fileID']]['m_IsActive']:return False
    parent=q['m_Father']['fileID'];return not parent or active(parent)
def ancestry(t):
    q=tr[t];name=go[q['m_GameObject']['fileID']]['m_Name'];f=q['m_Father']['fileID'];return ([name]+ancestry(f)) if f else [name]
def mat(t,amb=False):
    q=tr[t];pos=q['m_LocalPosition'];rot=q['m_LocalRotation'];s=q['m_LocalScale'];x,y,z,w=[rot[k] for k in ['x','y','z','w']]
    M=np.eye(4);M[:3,:3]=np.array([[1-2*y*y-2*z*z,2*x*y-2*z*w,2*x*z+2*y*w],[2*x*y+2*z*w,1-2*x*x-2*z*z,2*y*z-2*x*w],[2*x*z-2*y*w,2*y*z+2*x*w,1-2*x*x-2*y*y]])@np.diag([s[k] for k in ['x','y','z']]);M[:3,3]=[pos[k] for k in ['x','y','z']]
    f=q['m_Father']['fileID'];M=mat(f,amb)@M if f else M
    if go[q['m_GameObject']['fileID']]['m_Name']=='PlayerBody':M[0,3]=2.45 if amb else 0
    return M
def project(M,pts,amb):
    out=[];co=np.cos(np.pi/15);sn=np.sin(np.pi/15);camx=1.013333 if amb else 0
    for pt in pts:
        v=M@np.array([*pt,1]);out.append([480+(v[0]-camx)*180,270-((v[1]-1.22)*co+v[2]*sn)*180])
    return out
def hull(pts):
    p=sorted(set(tuple(v) for v in pts))
    def cross(o,a,b):return(a[0]-o[0])*(b[1]-o[1])-(a[1]-o[1])*(b[0]-o[0])
    lo=[];hi=[]
    for v in p:
        while len(lo)>1 and cross(lo[-2],lo[-1],v)<=0:lo.pop()
        lo.append(v)
    for v in reversed(p):
        while len(hi)>1 and cross(hi[-2],hi[-1],v)<=0:hi.pop()
        hi.append(v)
    return lo[:-1]+hi[:-1]
result={'source_scene':str(scene.relative_to(P)),'camera':'12deg, ortho1.5; captures warmX0, ambientX1.013333','warm':[],'ambient':[]}
for ident,(kind,val) in d.items():
    if kind not in [212,23]:continue
    v=val['SpriteRenderer' if kind==212 else 'MeshRenderer'];tid=bygo.get(v['m_GameObject']['fileID'])
    if not tid or not active(tid) or not v.get('m_Enabled',1):continue
    names=ancestry(tid);name='/'.join(reversed(names));paths=[];local=None;polygon=False
    if kind==212:
        ref=v.get('m_Sprite',{});p=guid.get(ref.get('guid')); 
        if not p or p.suffix.lower()!='.png':continue
        md=yaml.safe_load(Path(str(p)+'.meta').read_text())['TextureImporter'];den=md.get('spritePixelsToUnits',100);pivot=md.get('spritePivot',{'x':.5,'y':.5})
        from PIL import Image
        with Image.open(p) as im:w,h=im.size
        local=[[-pivot['x']*w/den,(1-pivot['y'])*h/den,0],[(1-pivot['x'])*w/den,(1-pivot['y'])*h/den,0],[-pivot['x']*w/den,-pivot['y']*h/den,0]]
        paths=[p]
    else:
        mats=[guid.get(m.get('guid')) for m in v.get('m_Materials',[])]
        if not mats or any(p and any(x in p.name for x in ['Warm_Plaster','Wood_Floor','Wood_LowerWall','Boundary','Oval','ReviewGuide']) for p in mats):continue
        filt=next((z['MeshFilter'] for t,z in d.values() if t==33 and z['MeshFilter']['m_GameObject']['fileID']==v['m_GameObject']['fileID']),None)
        if not filt:continue
        mesh=guid.get(filt['m_Mesh'].get('guid'))
        if not mesh:continue
        raw=mesh.read_text(errors='replace');m=re.search(r'm_LocalAABB:\s*\n\s*m_Center: \{x: ([^,]+), y: ([^,]+), z: ([^}]+)\}\s*\n\s*m_Extent: \{x: ([^,]+), y: ([^,]+), z: ([^}]+)\}',raw)
        if not m:continue
        cx,cy,cz,ex,ey,ez=map(float,m.groups())
        for mp in mats:
            if not mp:continue
            refs=re.findall(r'm_Texture: \{fileID: \d+, guid: (\w+)',mp.read_text(errors='replace'))
            paths.extend(guid[g] for g in refs if g in guid and guid[g].suffix.lower()=='.png')
        paths=list(dict.fromkeys(paths))
        if paths and ez<.001:
            local=[[cx-ex,cy+ey,cz],[cx+ex,cy+ey,cz],[cx-ex,cy-ey,cz]]
        else:
            local=[[cx+sx*ex,cy+sy*ey,cz+sz*ez] for sx in [-1,1] for sy in [-1,1] for sz in [-1,1]];polygon=True;paths=[]
    for amb in [False,True]:
        points=project(mat(tid,amb),local,amb)
        if polygon:points=hull(points)
        if len(points)<3:continue
        row={'name':name,'kind':'polygon' if polygon else 'alpha','points':points,'files':[str(p.relative_to(P)) for p in paths]}
        result['ambient' if amb else 'warm'].append(row)
(R/'source/occluder_projection.json').write_text(json.dumps(result,indent=2),encoding='utf-8')
print({k:len(result[k]) for k in ['warm','ambient']})
