"""Shared two-view material rig. All motion samples the same saved part pixels.
No per-key generation, relighting, whole-character frame resizing or recentering.
"""
from pathlib import Path
import json,math
import numpy as np
from PIL import Image,ImageDraw,ImageFilter
from scipy.ndimage import map_coordinates
from scipy.ndimage import distance_transform_edt
from scipy.ndimage import binary_closing,binary_fill_holes
from scipy.interpolate import RBFInterpolator
from scipy.spatial import ConvexHull

R=Path(__file__).resolve().parents[1]
W,H=480,640;ROOT=np.array([240.,610.]);PPU=331.03447187244575
LEG_SCALE=.95;SHORTENING=288*(1-LEG_SCALE)
WALK_N=8;WALK_DT=.12;PERIOD=WALK_N*WALK_DT;SPEED=.72;TRAVEL=SPEED*PPU*PERIOD
STANCE=.6;IDLE_N=8;IDLE_DT=.5
LAST_CAPTURE={}
ARM_J=np.array([[33.4,23.2],[28.1,114.6],[41.7,194.8]])
ROT=lambda a:np.array([[math.cos(a),-math.sin(a)],[math.sin(a),math.cos(a)]])
mix=lambda a,b,t:np.asarray(a)*(1-t)+np.asarray(b)*t
ease=lambda q:q*q*(3-2*q)

def clean(im):
    im=im.convert('RGBA');im.putalpha(im.getchannel('A').point(lambda a:0 if a<8 else 255 if a>=247 else a));return im

def blend(a,b,t):
    if t<=0:return a
    if t>=1:return b
    aa=np.asarray(a).astype(float)/255;bb=np.asarray(b).astype(float)/255
    alpha=aa[:,:,3:4]*(1-t)+bb[:,:,3:4]*t
    rgb=(aa[:,:,:3]*aa[:,:,3:4]*(1-t)+bb[:,:,:3]*bb[:,:,3:4]*t)/np.maximum(alpha,1e-8)
    ma=aa[:,:,3]>.5;mb=bb[:,:,3]>.5
    da=distance_transform_edt(ma)-distance_transform_edt(~ma)
    db=distance_transform_edt(mb)-distance_transform_edt(~mb)
    coverage=np.clip(.5+(da*(1-t)+db*t)/1.5,0,1)[:,:,None]
    return Image.fromarray(np.clip(np.concatenate((rgb,coverage),axis=-1)*255,0,255).astype('uint8'))

def shorten(im,j):
    old_h=im.height;new_h=math.ceil(old_h-SHORTENING)
    yy,xx=np.mgrid[0:new_h,0:im.width]
    hip=j[0,1];ank=j[2,1];new_ank=hip+(ank-hip)*LEG_SCALE
    sy=np.where(yy<hip,yy,np.where(yy<new_ank,hip+(yy-hip)/LEG_SCALE,yy+SHORTENING))
    sj=j.copy();sj[1:]=j[0]+(sj[1:]-j[0])*LEG_SCALE
    old_center=np.interp(sy,j[:,1],j[:,0])
    new_center=np.interp(yy,sj[:,1],sj[:,0])
    sx=xx+old_center-new_center
    arr=np.asarray(im).astype(float)
    out=np.stack([map_coordinates(arr[:,:,k],[sy,sx],order=1,mode='constant',cval=0) for k in range(4)],axis=-1)
    return Image.fromarray(np.clip(out,0,255).astype('uint8')),sj

class RasterMesh:
    def __init__(self,im,rows=18,extra_y=(),extra_x=()):
        self.im=im;raw=np.asarray(im).astype(float)/255
        self.arr=raw.copy();self.arr[:,:,:3]*=self.arr[:,:,3:4]
        xs=np.unique(np.clip(np.r_[np.linspace(0,im.width-1,7),extra_x],0,im.width-1))
        ys=np.unique(np.clip(np.r_[np.linspace(0,im.height-1,rows),extra_y],0,im.height-1))
        self.points=np.array([(x,y) for y in ys for x in xs]);self.tri=[]
        nx=len(xs)
        for row in range(len(ys)-1):
            for col in range(nx-1):
                a=row*nx+col;b=a+1;c=a+nx;d=c+1
                self.tri.extend([(a,b,c),(b,d,c)])
    def render(self,dst,shade=1):
        result=np.zeros((H,W,4),dtype=float)
        for ids in self.tri:
            src=self.points[list(ids)];tri=dst[list(ids)]
            x0=max(0,int(np.floor(tri[:,0].min())));x1=min(W-1,int(np.ceil(tri[:,0].max())))
            y0=max(0,int(np.floor(tri[:,1].min())));y1=min(H-1,int(np.ceil(tri[:,1].max())))
            if x1<x0 or y1<y0:continue
            M=np.column_stack((tri[1]-tri[0],tri[2]-tri[0]))
            if abs(np.linalg.det(M))<1e-7:continue
            yy,xx=np.mgrid[y0:y1+1,x0:x1+1]
            bary=np.stack((xx-tri[0,0],yy-tri[0,1]),axis=-1)@np.linalg.inv(M).T
            inside=(bary[:,:,0]>=-1e-6)&(bary[:,:,1]>=-1e-6)&(bary.sum(axis=-1)<=1.000001)
            uv=src[0]+bary[:,:,0,None]*(src[1]-src[0])+bary[:,:,1,None]*(src[2]-src[0])
            value=np.stack([map_coordinates(self.arr[:,:,k],[uv[:,:,1],uv[:,:,0]],order=1,mode='constant',cval=0) for k in range(4)],axis=-1)
            value[:,:,:3]*=shade
            result[y0:y1+1,x0:x1+1][inside]=value[inside]
        result[:,:,:3]/=np.maximum(result[:,:,3:4],1e-8)
        return Image.fromarray(np.clip(result*255,0,255).astype('uint8'))

class Limb(RasterMesh):
    def __init__(self,im,j,boot=False):
        super().__init__(im,22,list(j[:,1])+[j[1,1]-10,j[1,1]+10])
        self.j=j;self.boot=boot
    def forward(self,points,target,angle=0):
        def bone(s0,s1,t0,t1):
            a=math.atan2(*(t1-t0)[::-1])-math.atan2(*(s1-s0)[::-1])
            return (points-s0)@ROT(a).T+t0
        j=self.j
        upper=bone(j[0],j[1],target[0],target[1]);lower=bone(j[1],j[2],target[1],target[2])
        weight=np.clip((points[:,1]-j[1,1]+10)/20,0,1)[:,None]
        dst=upper*(1-weight)+lower*weight
        if self.boot:
            foot=(points-j[2])@ROT(angle).T+target[2]
            f=np.clip((points[:,1]-j[2,1]+6)/12,0,1)[:,None]
            dst=dst*(1-f)+foot*f
        return dst
    def draw(self,target,angle=0,shade=1):return self.render(self.forward(self.points,target,angle),shade)

class View:
    def __init__(self,name):
        self.name=name;folder=R/'source/masters'/name
        self.parts={n:clean(Image.open(folder/f'part_{n}.png')) for n in ['torso','arm','arm_far','leg','leg_far']}
        authority=clean(Image.open(folder/'profile_authority.png'))
        self.parts['head']=authority.crop((350,0,700 if name=='three_quarter' else 650,350)).resize((141 if name=='three_quarter' else 121,141),Image.Resampling.LANCZOS)
        self.parts['head'].save(folder/'head_original_full_crop.png')
        # Separate head/neck from the coat already owned by the torso source.
        hm=Image.new('L',self.parts['head'].size);hd=ImageDraw.Draw(hm)
        hd.polygon([(30,90),(109,90),(108,104),(85,109),(77,122),(66,124),(41,105)] if name=='three_quarter' else [(33,90),(111,90),(109,103),(88,109),(77,120),(68,123),(46,105)],fill=255)
        pixels=np.asarray(self.parts['head']).astype(float);hy,hx=np.indices(pixels.shape[:2])
        skin=(pixels[:,:,0]>140)&(pixels[:,:,1]>110)&(pixels[:,:,2]>85)&(pixels[:,:,0]>pixels[:,:,1]*1.08)
        nape=(hx<62)&(hy<101)&(pixels[:,:,0]<100)&(pixels[:,:,1]<90)
        semantic=(hy<=94)|((np.asarray(hm)>0)&(skin|nape))
        semantic=binary_fill_holes(binary_closing(semantic,iterations=1))
        semantic[hy<94]=True
        hm=Image.fromarray((semantic*255).astype('uint8'))
        hm=hm.filter(ImageFilter.GaussianBlur(.6));hm.save(folder/'head_neck_mask.png')
        im=self.parts['head'].copy();im.putalpha(Image.fromarray((np.asarray(im.getchannel('A')).astype(float)*np.asarray(hm)/255).astype('uint8')))
        self.parts['head']=im.crop((0,0,121,125))
        if name=='three_quarter':
            # Static clone cleanup: neighboring cloth replaces the old dark armhole oval once.
            before=self.parts['torso'].copy();patch=before.crop((45,24,88,95))
            mask=Image.new('L',before.size);d=ImageDraw.Draw(mask);d.ellipse((1,24,44,95),fill=255)
            mask=mask.filter(ImageFilter.GaussianBlur(2.5))
            clone=before.copy();clone.paste(patch,(1,24));clone.putalpha(before.getchannel('A'))
            fixed=Image.composite(clone,before,mask);fixed.putalpha(before.getchannel('A'))
            self.parts['torso']=fixed;mask.save(folder/'shoulder_clone_mask.png')
            j=np.array([[36.5,20.],[29.2,172.],[31.,308.]])
            sole_x=43.
        else:
            j=np.array([[49.8,20.],[40.3,172.],[41.7,308.]])
            sole_x=52.5
            # One static alignment of the two identical profile boot sources.
            for n in ('leg','leg_far'):
                im=self.parts[n];aligned=Image.new('RGBA',im.size);aligned.alpha_composite(im,(0,1));self.parts[n]=aligned
        # Round the proximal thigh in source coordinates, inside the pelvis.
        # Unlike the R07 frame masks, this shape rotates with the thigh.
        for n in ('leg','leg_far'):
            arr=np.asarray(self.parts[n]).copy();yy,xx=np.indices(arr.shape[:2])
            radius=34 if name=='profile' else 32
            cap=np.sqrt((xx-j[0,0])**2+(yy-j[0,1])**2)
            round_alpha=np.clip(radius+.5-cap,0,1)
            # Below the joint preserve the existing trouser width gradually.
            taper=np.clip((yy-j[0,1])/45,0,1)
            alpha=np.where(yy<j[0,1],round_alpha,np.maximum(np.clip(radius+.5-np.abs(xx-j[0,0]),0,1),taper))
            arr[:,:,3]=(arr[:,:,3]*alpha).astype('uint8');self.parts[n]=Image.fromarray(arr)
        self.old_j=j.copy();self.old_legs={n:self.parts[n].copy() for n in ('leg','leg_far')}
        for n in ('leg','leg_far'):self.parts[n],self.j=shorten(self.parts[n],j)
        sole_x+=self.j[2,0]-j[2,0]
        self.limbs={n:Limb(self.parts[n],self.j,True) for n in ('leg','leg_far')}
        self.limbs.update({n:Limb(self.parts[n],ARM_J) for n in ('arm','arm_far')})
        t=self.parts['torso'];tx=(np.array([.24,.39,.55,.76]) if name=='three_quarter' else np.array([.72,.84,.97,.99]))*(t.width-1)
        ty=np.array([.06,.22,.4,.6,.68,.82,.96])*(t.height-1)
        self.torso=RasterMesh(t,12,ty,tx)
        # Static UV padding: one canonical coat texture can cover either view's geometry.
        colors=np.asarray(t).copy();inside=colors[:,:,3]>128
        nearest=distance_transform_edt(~inside,return_distances=False,return_indices=True)
        colors[~inside,:3]=colors[nearest[0][~inside],nearest[1][~inside],:3]
        colors[:,:,3]=255
        padded=Image.fromarray(colors);padded.save(folder/'torso_texture_padded.png')
        self.torso_color=RasterMesh(padded,12,ty,tx)
        self.head=RasterMesh(self.parts['head'],10)
        ql=np.array([[0,0],[120,0],[0,124],[120,124],[70,25],[22,70],[45,91],[67,116],[89,62],[88,69],[102,80],[93,87],[91,101],[55,76],[95,49]],float)
        pl=np.array([[0,0],[120,0],[0,124],[120,124],[69,22],[22,70],[51,96],[68,116],[94,63],[93,69],[105,80],[99,87],[95,101],[62,76],[95,48]],float)
        src,dst=(ql,pl) if name=='three_quarter' else (pl,ql)
        self.head_turn=RBFInterpolator(src,dst-src,kernel='thin_plate_spline',smoothing=.15)
        self.foot={}
        for n in ('leg','leg_far'):
            a=np.asarray(self.parts[n].getchannel('A'))
            yy,xx=np.where((a>128)&(np.indices(a.shape)[0]>self.j[2,1]+6))
            points=np.column_stack((xx,yy)).astype(float);bottom=points[:,1].max()
            band=points[points[:,1]>=bottom-4]
            hx=band[:,0].min();tx=band[:,0].max()
            heel=np.array([hx,points[np.abs(points[:,0]-hx)<1.1,1].max()])
            toe=np.array([tx,points[np.abs(points[:,0]-tx)<1.1,1].max()])
            sole=np.array([sole_x,bottom])
            self.foot[n]={'points':points-self.j[2],'heel':heel-self.j[2],
                          'toe':toe-self.j[2],'sole':sole-self.j[2]}
        for n,im in self.parts.items():im.save(folder/f'bind_{n}.png')

Q=View('three_quarter');P=View('profile')

# Continuous upper-body masters: neck, collar and shoulder never separated.
def upper_master(view):
    folder=R/'source/masters'/view.name
    original=Image.open(folder/'profile_authority.png').convert('RGBA')
    mask=Image.new('L',original.size,0);d=ImageDraw.Draw(mask)
    if view is Q:
        # Keep the coherent waist; extend only the two sleeves/hands below it.
        d.rectangle((0,0,1014,735),fill=255)
        d.polygon([(320,710),(414,710),(421,785),(451,895),(440,915),(390,915),(365,880),(355,800)],fill=255)
        d.polygon([(595,710),(660,710),(660,785),(650,900),(625,915),(605,895),(605,780)],fill=255)
    else:
        d.polygon([(397,114),(425,75),(469,58),(531,64),(583,88),(611,119),(602,161),(610,199),(600,223),(595,250),(566,273),(532,284),(539,308),(555,362),(567,445),(572,555),(584,729),(504,737),(508,791),(529,852),(527,891),(510,915),(481,913),(466,898),(456,866),(451,823),(422,808),(403,747),(359,741),(356,645),(356,452),(358,373),(380,319),(414,280),(428,248),(410,229),(395,199),(393,158)],fill=255)
    alpha=np.minimum(np.asarray(original.getchannel('A')),np.asarray(mask))
    original.putalpha(Image.fromarray(alpha))
    small=original.resize((410,621),Image.Resampling.LANCZOS)
    canvas=Image.new('RGBA',(W,H));canvas.alpha_composite(small,(54,16))
    canvas.save(folder/'continuous_upper.png')
    return RasterMesh(canvas,40,extra_y=[110,125,145,165,190,225,260,300,335,370],extra_x=[170,185,200,215,230,245,260,280,300,320])
QU=upper_master(Q);PU=upper_master(P)

def continuous_upper(v,hip,body_roll,breath,sway,arm_angles):
    def draw(mesh,is_q):
        def project(p):
            out=p.copy();yy=p[:,1]
            upper=np.clip((325-yy)/200,0,1)
            chest=np.exp(-((yy-190)/65)**2)
            out[:,0]+=(p[:,0]-245)*.011*breath*chest+sway*upper
            out[:,1]-=1.8*breath*upper
            # One continuous cloth deformation through shoulder, sleeve and hand.
            shoulder=np.array([196.,165.]) if is_q else np.array([228.,165.])
            arm_edge=224 if is_q else 267
            lateral=np.clip((arm_edge+8-p[:,0])/16,0,1)
            distal=np.clip((yy-285)/35,0,1)
            lateral=np.maximum(lateral,distal)
            w=np.clip((yy-165)/65,0,1)*lateral
            angle=arm_angles['near']-math.radians(-1)
            moved=(out-shoulder)@ROT(angle).T+shoulder
            out=out*(1-w[:,None])+moved*w[:,None]
            turn_amount=v if is_q else 1-v
            body_weight=np.clip((yy-115)/55,0,1)*(1-np.clip((yy-295)/35,0,1))
            scale=1-.27*turn_amount if is_q else 1+.37*turn_amount
            center=242 if is_q else 244
            projected=(out[:,0]-center)*scale+center+(2*turn_amount if is_q else -2*turn_amount)
            out[:,0]=out[:,0]*(1-body_weight)+projected*body_weight
            sleeve=np.clip((yy-235)/90,0,1)*np.clip(((240 if is_q else 277)-p[:,0])/18,0,1)
            out[:,0]+=(25 if is_q else -25)*turn_amount*sleeve
            out+=np.array([hip[0]-230,hip[1]-STAND_HIP])
            return (out-hip)@ROT(body_roll).T+hip
        return mesh.render(project(mesh.points)),project
    a,pa=draw(QU,True)
    if v<=0:return a
    b,pb=draw(PU,False)
    if v>=1:return b
    return a if v<.5 else b

LENGTHS=(np.linalg.norm(np.diff(Q.j,axis=0),axis=1)+np.linalg.norm(np.diff(P.j,axis=0),axis=1))/2
ARM_LENGTHS=np.linalg.norm(np.diff(ARM_J,axis=0),axis=1)
STAND_HIP=291.5+SHORTENING
OFF=lambda v:mix([30.,-6.],[6.,-2.],v)

def foot_spec(v,side,ref,pitch=0,pivot=0,planted=True,strength=1):
    n='leg_far' if side=='far' else 'leg'
    fd={k:mix(Q.foot[n][k],P.foot[n][k],v) for k in ('heel','toe','sole')}
    p=fd['sole'] if pivot==0 else mix(fd['sole'],fd['toe'] if pivot>0 else fd['heel'],abs(pivot))
    support=np.asarray(ref)+np.array([p[0]-fd['sole'][0],0.])
    ankle_x=support[0]-(ROT(pitch)@p)[0]
    bottom=(1-v)*(Q.foot[n]['points']@ROT(pitch).T)[:,1].max()+v*(P.foot[n]['points']@ROT(pitch).T)[:,1].max()
    ankle=np.array([ankle_x,ref[1]-bottom])
    return {'reference':np.asarray(ref),'ankle':ankle,'pitch':pitch,'pivot':pivot,
            'support':support,'pressure_point':support.copy(),'pressure_pivot':pivot,
            'planted':planted,'strength':strength}

def set_pressure(f,v,side,pivot):
    n='leg_far' if side=='far' else 'leg'
    sole=mix(Q.foot[n]['sole'],P.foot[n]['sole'],v)
    edge=mix(Q.foot[n]['toe' if pivot>=0 else 'heel'],P.foot[n]['toe' if pivot>=0 else 'heel'],v)
    p=mix(sole,edge,abs(pivot))
    f['pressure_point']=f['reference']+np.array([p[0]-sole[0],0.])
    f['pressure_pivot']=pivot
    return f

def walk_foot(p,side):
    p%=1;off=OFF(1) if side=='far' else np.zeros(2)
    if p<STANCE:
        x=TRAVEL*(STANCE/2-p);lift=0
        if p<.12:pitch=math.radians(-10)*(1-ease(p/.12));pivot=-1
        elif p<.44:pitch=0;pivot=0
        else:pitch=math.radians(16)*ease((p-.44)/(.6-.44));pivot=1
        strength=min(1,.35+p/.05)*min(1,(STANCE-p)/.04)
        contact=True
    else:
        q=(p-STANCE)/(1-STANCE);e=ease(q)
        x=TRAVEL*STANCE*(e-.5)-TRAVEL*(1-STANCE)*(2*q**3-3*q**2+q)
        lift=18*math.sin(math.pi*q)**1.2
        if q<.2:pitch=math.radians(16)*(1-ease(q/.2))
        elif q<.6:pitch=math.radians(-8)*ease((q-.2)/.4)
        else:pitch=math.radians(-8-2*ease((q-.6)/.4))
        # Owner notes: toe-down passing poses in 02/06; lower/extend the far swing leg in 03.
        passing=max(0,1-abs(p-.75)/.12)
        passing=passing*passing*(3-2*passing)
        pitch+=math.radians(23.25390625)*passing
        if side=='far':
            late=max(0,1-abs(p-.875)/.10)
            late=late*late*(3-2*late)
            lift=max(1.5,lift-12.8*late)
        pivot=1-2*e;contact=False;strength=0
    result=foot_spec(1,side,ROOT+np.array([x,-lift])+off,pitch,pivot,contact,strength)
    pressure=-1+ease(min(1,p/.16)) if p<.4 else ease(min(1,(p-.4)/.2))
    return set_pressure(result,1,side,pressure) if contact else result

def ik(a,b,l1,l2):
    d=b-a;n=float(np.linalg.norm(d))
    if n>l1+l2+.02:raise ValueError(('unreachable',n,l1+l2))
    n=max(n,.001);u=d/n;x=(l1*l1-l2*l2+n*n)/(2*n)
    return a+u*x+np.array([u[1],-u[0]])*math.sqrt(max(0,l1*l1-x*x))

def reachable_hip(feet,view,hip_x,desired):
    length=float(LENGTHS.sum())-.08;out=desired
    for side,f in feet.items():
        off=OFF(view) if side=='far' else np.zeros(2)
        dx=f['ankle'][0]-hip_x-off[0]-16*view
        out=max(out,f['ankle'][1]-off[1]-math.sqrt(max(1,length*length-dx*dx)))
    return out

def limbs_both(name,target,v,angle=0,shade=1):
    if v<=0:return Q.limbs[name].draw(target,angle,shade)
    if v>=1:return P.limbs[name].draw(target,angle,shade)
    return (Q if v<.5 else P).limbs[name].draw(target,angle,shade)

def pelvis_patch(hip,v,joints):
    tex=np.asarray((P if v>=.5 else Q).parts['leg']).copy()
    inside=tex[:,:,3]>128
    nearest=distance_transform_edt(~inside,return_distances=False,return_indices=True)
    tex[~inside,:3]=tex[nearest[0][~inside],nearest[1][~inside],:3]
    center=hip+np.array([16*v,0.])
    points=[center+[-38,-8],center+[39,-8]]
    for side in ('near','far'):
        h=np.array(joints[side]['hip']);k=np.array(joints[side]['knee']);u=(k-h)/np.linalg.norm(k-h)
        normal=np.array([u[1],-u[0]])
        points.extend([h+u*45+normal*29,h+u*45-normal*29])
    points=np.asarray(points);points=points[ConvexHull(points).vertices]
    mask=Image.new('L',(W,H));ImageDraw.Draw(mask).polygon([tuple(p) for p in points],fill=255)
    mask=mask.filter(ImageFilter.GaussianBlur(.45))
    yy,xx=np.indices((H,W));sx=xx-center[0]+(P.j[0,0] if v>=.5 else Q.j[0,0]);sy=yy-center[1]+20
    rgba=np.stack([map_coordinates(tex[:,:,k].astype(float),[sy,sx],order=1,mode='nearest') for k in range(3)]+[np.asarray(mask)],axis=-1)
    return Image.fromarray(np.clip(rgba,0,255).astype('uint8'))

def render(v,feet,hip_y,hip_x=230,arm_angles=None,body_roll=0,breath=0,sway=0,head_tilt=0):
    LAST_CAPTURE.clear()
    hip=np.array([hip_x,hip_y]);pieces={};joints={}
    if arm_angles is None:arm_angles={'near':math.radians(-1),'far':math.radians(1)}
    for side in ('far','near'):
        off=OFF(v) if side=='far' else np.zeros(2);h=hip+off+np.array([16*v,0.]);f=feet[side]
        knee=ik(h,f['ankle'],*LENGTHS);legs=np.stack((h,knee,f['ankle']))
        name='leg_far' if side=='far' else 'leg';shade=.84 if side=='far' else 1
        pieces[name]=limbs_both(name,legs,v,f['pitch'],shade)
        if side=='near' and (v==0 or v==1):
            mesh=(Q if v==0 else P).limbs[name]
            LAST_CAPTURE['leg']={'image':pieces[name],'source':mesh.im,
                'project':lambda pts,m=mesh,t=legs.copy(),a=f['pitch']:m.forward(pts,t,a)}
        shoulder=mix([285.,146.],[228.,150.],v) if side=='far' else mix([190.,150.],[228.,150.],v)
        shoulder+=np.array([hip_x-230,hip_y-292])
        shoulder[0]+=(-.5 if side=='near' else .5)*breath+sway*.75
        shoulder[1]-=1.5*breath
        shoulder=(shoulder-hip)@ROT(body_roll).T+hip
        aa=arm_angles[side]
        elbow=shoulder+ROT(aa)@np.array([0.,ARM_LENGTHS[0]])
        wrist=elbow+ROT(aa-math.radians(5+.4*breath))@np.array([0.,ARM_LENGTHS[1]])
        arms=np.stack((shoulder,elbow,wrist));aname='arm_far' if side=='far' else 'arm'
        # Arms are part of the continuous upper mesh; retain joint metadata only.
        joints[side]={'hip':h.tolist(),'knee':knee.tolist(),'ankle':f['ankle'].tolist(),
          'reference_sole':f['reference'].tolist(),'support_point':f['support'].tolist(),
          'pressure_point':f['pressure_point'].tolist(),'pressure_pivot':f['pressure_pivot'],
          'planted':f['planted'],'contact_strength':f['strength'],
          'pitch_deg':math.degrees(f['pitch']),'support_pivot':f['pivot'],
          'shoulder':shoulder.tolist(),'elbow':elbow.tolist(),'wrist':wrist.tolist()}
    def torso(view,material=False):
        m=view.torso_color if material else view.torso
        width=143-37*v;left=169+21*v
        qx=np.array([0,.24,.39,.55,.76,1]);px=np.array([0,.72,.84,.97,.99,1])
        qy=np.array([0,.68,.82,.96,1]);py=np.array([0,.73,.85,.98,1])
        tx=mix(qx,px,v);ty=mix(qy,py,v)
        sx=qx if view is Q else px;sy=qy if view is Q else py
        def project(p):
            nx=p[:,0]/(m.im.width-1);ny=p[:,1]/(m.im.height-1)
            if material:
                wx=np.clip((ny-.06)/.16,0,1);wx=wx*wx*(3-2*wx)
                wy=np.clip((ny-.4)/.2,0,1);wy=wy*wy*(3-2*wy)
                nx=nx*(1-wx)+np.interp(nx,sx,tx)*wx
                ny=ny*(1-wy)+np.interp(ny,sy,ty)*wy
            x=left+nx*(width-1)+(hip_x-230)
            y=112+ny*193+(hip_y-292)
            chest=np.exp(-((ny-.3)/.35)**2)
            x+=(x-(left+width/2))*.011*breath*chest+sway*(1-ny)**2
            y-=1.8*breath*(1-ny)**1.2
            return (np.column_stack((x,y))-hip)@ROT(body_roll).T+hip
        return m.render(project(m.points)),project
    def head(view):
        m=view.head;p=m.points.copy()
        p+=view.head_turn(p)*(v if view is Q else 1-v)
        p=p+np.array([194+hip_x-230,1+hip_y-292])
        neck=np.array([250+hip_x-230,123+hip_y-292])
        p=(p-neck)@ROT(body_roll*.4+head_tilt).T+neck
        p+=np.array([sway*.5,-1.1*breath])
        return m.render(p)
    result=Image.new('RGBA',(W,H))
    result.alpha_composite(pelvis_patch(hip,v,joints))
    for n in ('leg_far','leg'):result.alpha_composite(pieces[n])
    result.alpha_composite(continuous_upper(v,hip,body_roll,breath,sway,arm_angles))
    shadow=Image.new('RGBA',(W,H));d=ImageDraw.Draw(shadow)
    for side,f in feet.items():
        if f['strength']<=0:continue
        x,y=f['pressure_point'];y=f.get('shadow_y',y);radius=24-12*abs(f['pressure_pivot'])
        opacity=round(48*f['strength'])
        d.ellipse((x-radius,y-2,x+radius,y+3),fill=(36,26,42,opacity))
    shadow=shadow.filter(ImageFilter.GaussianBlur(1.8))
    return result,shadow,{'view_profile_weight':v,'hip':[hip_x,hip_y],'body_roll_deg':math.degrees(body_roll),
       'breath':breath,'upper_sway_px':sway,'joints':joints}

def settled_feet(v):
    return {s:foot_spec(v,s,ROOT+np.array([-8.,0.] if s=='near' else [18.,0.])+ (OFF(v) if s=='far' else 0)) for s in ('near','far')}

def idle(phase):
    phase%=1
    b=.5-.5*math.cos(2*math.pi*phase);s=.9*math.sin(2*math.pi*phase)
    aa={'near':math.radians(-1+.25*math.sin(2*math.pi*phase)),
        'far':math.radians(1-.20*math.sin(2*math.pi*phase))}
    return render(0,settled_feet(0),STAND_HIP,arm_angles=aa,
                  body_roll=math.radians(.10)*math.sin(2*math.pi*phase),breath=b,sway=s,
                  head_tilt=math.radians(.08)*math.sin(2*math.pi*phase))

def settled(v):return render(v,settled_feet(v),STAND_HIP)

def walk(phase):
    phase%=1
    f={s:walk_foot(phase if s=='near' else phase+.5,s) for s in ('near','far')}
    hip_x=230+1.0*math.sin(2*math.pi*phase)
    hip_y=reachable_hip(f,1,hip_x,STAND_HIP+3*math.cos(4*math.pi*phase))
    aa={s:math.radians(4)*math.cos(2*math.pi*(phase if s=='near' else phase+.5)-.12) for s in ('near','far')}
    return render(1,f,hip_y,hip_x,aa,math.radians(.55)*math.sin(2*math.pi*phase))

def hermite(q,a,b,va,vb,duration):
    return (2*q**3-3*q**2+1)*a+(q**3-2*q**2+q)*va*duration+(-2*q**3+3*q**2)*b+(q**3-q**2)*vb*duration

def turn(q,enter):
    if q<=0:return idle(0) if enter else settled(1)
    if q>=1:return settled(1) if enter else idle(0)
    v=ease(q) if enter else 1-ease(q)
    old=settled_feet(0 if enter else 1);end=settled_feet(1 if enter else 0)
    refs={s:mix(old[s]['reference'],end[s]['reference'],ease(q)) for s in ('near','far')}
    lift=8*math.sin(math.pi*q)**1.2;refs['far'][1]-=lift
    f={'near':foot_spec(v,'near',refs['near']),
       'far':foot_spec(v,'far',refs['far'],0,0,False,max(0,1-lift/4))}
    f['far']['shadow_y']=refs['far'][1]+lift
    hip_x=230-3*math.sin(math.pi*q)
    hip_y=reachable_hip(f,v,hip_x,STAND_HIP)
    return render(v,f,hip_y,hip_x)

END_WALK=walk(0)[2]
FRONT=walk_foot(0,'near')['reference'][0]-ROOT[0]
BACK=walk_foot(.5,'far')['reference'][0]-ROOT[0]
FAR_STAND=18+OFF(1)[0]
ENTRY_DISTANCE=FAR_STAND-BACK;EXIT_DISTANCE=FRONT+8

def entry(q):
    if q<=0:return settled(1),0.
    if q>=1:return walk(0),ENTRY_DISTANCE
    advance=hermite(q,0,ENTRY_DISTANCE,0,SPEED*PPU,.6);e=ease(q)
    near_world=-8+(ENTRY_DISTANCE+FRONT+8)*e
    near_ref=ROOT+np.array([near_world-advance,-16*math.sin(math.pi*q)**1.2])
    pitch=math.radians(-10)*e
    far_ref=ROOT+np.array([FAR_STAND-advance,OFF(1)[1]])
    final_far=walk_foot(.5,'far')
    f={'near':foot_spec(1,'near',near_ref,pitch,-e,False,0),
       'far':foot_spec(1,'far',far_ref,final_far['pitch']*ease(max(0,(q-.4)/.6)),ease(max(0,(q-.4)/.6)))}
    hip_y=reachable_hip(f,1,230,STAND_HIP*(1-e)+END_WALK['hip'][1]*e)
    aa={'near':mix(math.radians(-1),math.radians(4)*math.cos(-.12),e),
        'far':mix(math.radians(1),-math.radians(4)*math.cos(-.12),e)}
    return render(1,f,hip_y,arm_angles=aa),advance

def exit_step(q):
    if q<=0:return walk(0),0.
    if q>=1:return settled(1),EXIT_DISTANCE
    advance=hermite(q,0,EXIT_DISTANCE,SPEED*PPU,0,.6);e=ease(q)
    near_ref=ROOT+np.array([FRONT-advance,0.])
    far_world=BACK+(EXIT_DISTANCE+FAR_STAND-BACK)*e
    far_ref=ROOT+np.array([far_world-advance,OFF(1)[1]-16*math.sin(math.pi*q)**1.2])
    settle=ease(min(1,q/.3))
    f={'near':foot_spec(1,'near',near_ref,math.radians(-10)*(1-settle),-1 if settle<1 else 0),
       'far':foot_spec(1,'far',far_ref,walk_foot(.5,'far')['pitch']*(1-settle)-math.radians(8)*math.sin(math.pi*q),1-2*e,False,0)}
    set_pressure(f['near'],1,'near',-1+settle)
    hip_y=reachable_hip(f,1,230,END_WALK['hip'][1]*(1-e)+STAND_HIP*e)
    aa={'near':mix(math.radians(4)*math.cos(-.12),math.radians(-1),e),
        'far':mix(-math.radians(4)*math.cos(-.12),math.radians(1),e)}
    return render(1,f,hip_y,arm_angles=aa),advance
