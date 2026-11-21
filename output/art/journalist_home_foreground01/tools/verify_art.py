"""Read-only inspection of the prepared cropped silhouette; not scene acceptance."""
from pathlib import Path
from collections import deque
import json,hashlib
import numpy as np
from PIL import Image
R=Path(__file__).resolve().parent.parent
p=R/'sprites/cabinet_edge.png';a=np.array(Image.open(p).convert('RGBA'));h,w=a.shape[:2];mask=a[:,:,3]>=8
seen=np.zeros_like(mask);sizes=[]
for yy,xx in zip(*np.where(mask)):
    if seen[yy,xx]:continue
    q=deque([(yy,xx)]);seen[yy,xx]=True;n=0
    while q:
        y,x=q.popleft();n+=1
        for dy,dx in [(1,0),(-1,0),(0,1),(0,-1)]:
            ny,nx=y+dy,x+dx
            if 0<=ny<h and 0<=nx<w and mask[ny,nx] and not seen[ny,nx]:seen[ny,nx]=True;q.append((ny,nx))
    sizes.append(n)
assert len(sizes)==1,'Loose opacity fragments would cause unwanted auto-slices'
assert a[:,:,3].min()==0 and a[:,:,3].max()==255
assert np.all(a[100:h-10,150:240,3]==255),'Intended opaque cabinet core is not opaque'
assert not np.any(a[:,:,:3][a[:,:,3]==0]),'Zero-alpha RGB should be clean'
y,x=np.where(mask)
report={'status':'ART_ALPHA_CHECKS_PASS','file':'sprites/cabinet_edge.png','sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'canvas_px':[w,h],'alpha_bounds_xyxy':[int(x.min()),int(y.min()),int(x.max()+1),int(y.max()+1)],'coverage_components':len(sizes),'opaque_pixels':int((a[:,:,3]==255).sum()),'soft_contour_pixels':int(((a[:,:,3]>0)&(a[:,:,3]<255)).sum()),'opaque_core_samples':'PASS','zero_alpha_RGB':'PASS','no_Unity_or_engine_acceptance_claim':True}
(R/'source/alpha_report.json').write_text(json.dumps(report,indent=2),encoding='utf-8')
print(json.dumps(report,indent=2))
