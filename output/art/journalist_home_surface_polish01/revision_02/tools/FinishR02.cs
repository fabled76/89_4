using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
public static class FinishR02 {
 public class Settings {public double[] wall_target_mean_RGB8,wood_target_mean_RGB8;public double wall_local_contrast,wood_local_contrast;public int tile_edge_repair_px;}
 public class Occluder {public string name,kind;public double[][] points;public string[] files;}
 public class Occluders {public Occluder[] warm,ambient;}
 static byte[] Bytes(Bitmap b){var d=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var a=new byte[b.Width*b.Height*4];Marshal.Copy(d.Scan0,a,0,a.Length);b.UnlockBits(d);return a;}
 static Bitmap Img(byte[] a,int w,int h){var b=new Bitmap(w,h,PixelFormat.Format32bppArgb);var d=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);Marshal.Copy(a,0,d.Scan0,a.Length);b.UnlockBits(d);return b;}
 static Bitmap Load(string p){using(var im=Image.FromFile(p)){var b=new Bitmap(im.Width,im.Height,PixelFormat.Format32bppArgb);using(var g=Graphics.FromImage(b)){g.CompositingMode=CompositingMode.SourceCopy;g.DrawImageUnscaled(im,0,0);}return b;}}
 static void Save(Bitmap b,string p){Directory.CreateDirectory(Path.GetDirectoryName(p));b.Save(p,ImageFormat.Png);}
 static Bitmap Size(Bitmap b,int w,int h){var o=new Bitmap(w,h);using(var g=Graphics.FromImage(o)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.HighQuality;g.DrawImage(b,0,0,w,h);}return o;}
 static double C(double x,double l,double h){return Math.Max(l,Math.Min(h,x));}
 static double L(double v){v/=255;return v<=.04045?v/12.92:Math.Pow((v+.055)/1.055,2.4);}
 static byte S(double v){return (byte)Math.Round(255*C(v<=.0031308?v*12.92:1.055*Math.Pow(v,1/2.4)-.055,0,1));}
 static void Text(Graphics g,string s,int x,int y,int z){using(var f=new Font("Segoe UI",z))g.DrawString(s,f,Brushes.Gainsboro,x,y);}
 static Bitmap Finish(Bitmap art,double[] target,double gain,int edge,bool wood){
 using(var aligned=Size(art,2048,2048)){
 int w=aligned.Width,h=aligned.Height;var a=Bytes(aligned);var v=new double[w*h*3];double[] mean=new double[3];for(int p=0;p<w*h;p++)for(int c=0;c<3;c++)mean[c]+=a[p*4+c]/(double)(w*h);
 for(int p=0;p<w*h;p++)for(int c=0;c<3;c++)v[p*3+c]=target[2-c]+gain*(a[p*4+c]-mean[c]);
 // Pair-match only the24px outer strip, preserving8-course layout and interior art.
 for(int y=0;y<h;y++)for(int c=0;c<3;c++){double d=v[(y*w)*3+c]-v[(y*w+w-1)*3+c];for(int k=0;k<edge;k++){double t=1-k/(double)edge;t=t*t*(3-2*t);v[(y*w+k)*3+c]-=d*.5*t;v[(y*w+w-1-k)*3+c]+=d*.5*t;}}
 for(int x=0;x<w;x++)for(int c=0;c<3;c++){double d=v[x*3+c]-v[((h-1)*w+x)*3+c];for(int k=0;k<edge;k++){double t=1-k/(double)edge;t=t*t*(3-2*t);v[(k*w+x)*3+c]-=d*.5*t;v[((h-1-k)*w+x)*3+c]+=d*.5*t;}}
 if(wood)for(int x=0;x<w;x++)for(int c=0;c<3;c++){v[x*3+c]*=.87;v[((h-1)*w+x)*3+c]*=.87;v[(w+x)*3+c]*=.97;v[((h-2)*w+x)*3+c]*=.97;}
 var avg=new double[3];for(int p=0;p<w*h;p++)for(int c=0;c<3;c++)avg[c]+=v[p*3+c]/(w*h);
 for(int p=0;p<w*h;p++){for(int c=0;c<3;c++)a[p*4+c]=(byte)Math.Round(C(v[p*3+c]+target[2-c]-avg[c],0,255));a[p*4+3]=255;}
 return Img(a,w,h);
 }}
 static double Frac(double d){return d-Math.Floor(d);}
 static double Sample(byte[] a,int w,int h,double u,double v,int c){double x=Frac(u)*w-.5,y=(1-Frac(v))*h-.5;int x0=(int)Math.Floor(x),y0=(int)Math.Floor(y);double fx=x-x0,fy=y-y0;int xa=(x0%w+w)%w,xb=(xa+1)%w,ya=(y0%h+h)%h,yb=(ya+1)%h;
 return (1-fy)*((1-fx)*a[(ya*w+xa)*4+c]+fx*a[(ya*w+xb)*4+c])+fy*((1-fx)*a[(yb*w+xa)*4+c]+fx*a[(yb*w+xb)*4+c]);}
 static bool Rect(double x,double y,double l,double t,double r,double b){return x>=l&&x<r&&y>=t&&y<b;}
 static int Role(int x,int y,double shift,bool ambient){
 int role=y<276?1:y>=286&&y<411?2:y>=434&&y<503?3:0;
 double q=x+shift;
 if(y<151&&x<660)role=0;
 if(ambient&&x>914)role=0;
 return role;}
 static Bitmap Occlusion(string root,bool ambient){
 var data=new JavaScriptSerializer().Deserialize<Occluders>(File.ReadAllText(Path.Combine(root,"source/occluder_projection.json")));string project=Directory.GetParent(root).Parent.Parent.Parent.FullName;
 var mask=new Bitmap(960,540);using(var g=Graphics.FromImage(mask)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.HighQuality;
 foreach(var o in ambient?data.ambient:data.warm){if(o.name.Contains("ContactShadow"))continue;
 var pts=new PointF[o.points.Length];for(int j=0;j<pts.Length;j++)pts[j]=new PointF((float)o.points[j][0],(float)o.points[j][1]);
 if(o.kind=="polygon"){g.FillPolygon(Brushes.White,pts);continue;}
 foreach(string p in o.files)using(var im=Load(Path.Combine(project,p))){var a=Bytes(im);for(int k=0;k<a.Length;k+=4)a[k]=a[k+1]=a[k+2]=255;using(var alpha=Img(a,im.Width,im.Height))g.DrawImage(alpha,pts);}
 }
 // Conservative safety contour from the actual captured R10 silhouette: runtime pose can differ from serialized idle_00.
 float[][] actor={new float[]{487,179},new float[]{509,184},new float[]{513,199},new float[]{520,207},new float[]{513,221},new float[]{521,252},new float[]{524,295},new float[]{522,344},new float[]{517,374},new float[]{518,410},new float[]{522,469},new float[]{535,483},new float[]{527,494},new float[]{501,494},new float[]{484,496},new float[]{454,494},new float[]{451,482},new float[]{458,450},new float[]{458,406},new float[]{448,367},new float[]{441,324},new float[]{440,268},new float[]{448,238},new float[]{463,219},new float[]{469,209},new float[]{462,196},new float[]{470,184}};
 var safety=new PointF[actor.Length];for(int i=0;i<safety.Length;i++)safety[i]=new PointF(actor[i][0]+(ambient?254:0),actor[i][1]);g.FillPolygon(Brushes.White,safety);
 }Save(mask,Path.Combine(root,"source/"+(ambient?"ambient":"warm")+"_occluders.png"));return mask;
 }
 static Bitmap Mock(Bitmap shot,Bitmap oldWall,Bitmap oldWood,Bitmap wall,Bitmap wood,double camX,bool ambient,string root,string id){
 int w=960,h=540;var a=Bytes(shot);var o=(byte[])a.Clone();var mask=new byte[a.Length];byte[] cover;using(var occ=Occlusion(root,ambient))cover=Bytes(occ);
 using(var ow=Size(oldWall,512,512))using(var on=Size(oldWood,256,256))using(var nw=Size(wall,512,512))using(var nn=Size(wood,256,256)){
 var aw=Bytes(ow);var ao=Bytes(on);var bw=Bytes(nw);var bo=Bytes(nn);
 double sn=Math.Sin(Math.PI/15),co=Math.Cos(Math.PI/15),D=180,shift=camX*180;
 for(int y=0;y<h;y++)for(int x=0;x<w;x++){
 int p=y*w+x,k=p*4,role=Role(x,y,shift,ambient);mask[k+3]=255;if(role==0)continue;
 // Surface-only UV-ratio approximation: existing illumination/tint stay in source frame.
 double wx=(x+.5-w*.5)/D+camX,projected=(h*.5-y-.5)/D;
 double axis=role==3?(projected+1.22*co)/sn:(projected+1.22*co-sn*1.51)/co;
 double u=wx/2,v=axis/2;double su=role==1?1:5.0/6,sv=role==1?1:role==2?15.0/17:5.0/6;
 int sz=role==1?512:256;var old=role==1?aw:ao;var next=role==1?bw:bo;
 double weight=1-cover[k+3]/255.0;
 // Keep fade and architectural cap/trim untouched; narrow feather inside the floor edge.
 if(role==3)weight*=Math.Min(1,(503-y)/7.0);
 for(int c=0;c<3;c++){double before=Sample(old,sz,sz,u,v,c),after=Sample(next,sz,sz,u*su,v*sv,c);double ratio=C(L(after)/Math.Max(.0001,L(before)),.40,3.0);o[k+c]=S(L(a[k+c])*(1-weight+weight*ratio));}
 mask[k+(role==1?2:role==2?1:0)]=(byte)(255*weight);
 }}
 using(var m=Img(mask,w,h))Save(m,Path.Combine(root,"source/"+id+"_surface_mask.png"));
 return Img(o,w,h);
 }
 static Bitmap Label(Bitmap b,string s){var o=new Bitmap(960,580);using(var g=Graphics.FromImage(o)){g.Clear(Color.FromArgb(30,29,35));Text(g,s,12,9,13);g.DrawImageUnscaled(b,0,40);}return o;}
 public static void Run(string root){var cfg=new JavaScriptSerializer().Deserialize<Settings>(File.ReadAllText(Path.Combine(root,"settings.json")));
 using(var wa=Load(Path.Combine(root,"source/Stucco_art_edit.png")))using(var wo=Load(Path.Combine(root,"source/Wood_art_edit.png")))using(var wall=Finish(wa,cfg.wall_target_mean_RGB8,cfg.wall_local_contrast,cfg.tile_edge_repair_px,false))using(var wood=Finish(wo,cfg.wood_target_mean_RGB8,cfg.wood_local_contrast,cfg.tile_edge_repair_px,true))using(var origWall=Load(Path.Combine(root,"source/Stucco_original.png")))using(var origWood=Load(Path.Combine(root,"source/Wood_original.png"))){
 Save(wall,Path.Combine(root,"exports/Stucco_HomeR02.png"));Save(wood,Path.Combine(root,"exports/Wood_WideBoardsR02.png"));
 using(var board=new Bitmap(1280,1400)){using(var g=Graphics.FromImage(board)){g.Clear(Color.FromArgb(30,29,35));g.InterpolationMode=InterpolationMode.HighQualityBicubic;Text(g,"ORIGINAL MATERIAL / PREFERRED LARGE FORMS R02",22,18,22);g.DrawImage(origWall,20,70,600,600);g.DrawImage(wall,660,70,600,600);g.DrawImage(origWood,20,750,600,600);g.DrawImage(wood,660,750,600,600);Text(g,"8 board courses / floor .30m / lower wall .2833m",22,1360,17);}Save(board,Path.Combine(root,"preview/texture_comparison_1280.png"));using(var sm=Size(board,960,1050))Save(sm,Path.Combine(root,"preview/texture_comparison_960.png"));}
 using(var oldWall=Load(Path.Combine(root,"source/current_Stucco_Polish01.png")))using(var oldWood=Load(Path.Combine(root,"source/current_Wood_Polish01.png"))){
 foreach(string id in new[]{"warm","ambient"}){bool amb=id=="ambient";using(var shot=Load(Path.Combine(root,"source/"+id+"_R10.png")))using(var after=Mock(shot,oldWall,oldWood,wall,wood,amb?1.013333:0,amb,root,id)){
 Save(after,Path.Combine(root,"preview/"+id+"_mockup_960.png"));using(var left=Label(shot,"ACTUAL CURRENT R10 / "+(amb?"DIM AMBIENT, NOT UNIT NEUTRAL":"EXISTING WARM / NEON")))using(var right=Label(after,"OFFLINE R02 SURFACE MOCKUP / SAME FIXED R10 AND OBJECTS"))using(var pair=new Bitmap(960,1160)){using(var g=Graphics.FromImage(pair)){g.DrawImageUnscaled(left,0,0);g.DrawImageUnscaled(right,0,580);}Save(pair,Path.Combine(root,"preview/"+id+"_comparison_960.png"));}
 }}
 }
 // Matched unit-neutral material chart: same current tints, original vs preferred. No global grade.
 using(var chart=new Bitmap(960,900)){using(var g=Graphics.FromImage(chart)){g.Clear(Color.FromArgb(45,43,48));Text(g,"OFFLINE UNIT-NEUTRAL MATERIAL CHECK / BEFORE - R02",18,18,18);
 Bitmap[] imgs={origWall,wall,origWood,wood,origWood,wood};double[][] tint={new[]{.8352941,.70980394,.62745106},new[]{.8352941,.70980394,.62745106},new[]{.8431372,.7411765,.6509804},new[]{.8431372,.7411765,.6509804},new[]{.5882353,.462745,.36470586},new[]{.5882353,.462745,.36470586}};
 for(int n=0;n<6;n++){using(var tile=Size(imgs[n],420,220)){var a=Bytes(tile);for(int k=0;k<a.Length;k+=4)for(int c=0;c<3;c++)a[k+c]=S(L(a[k+c])*tint[n][2-c]);using(var sw=Img(a,420,220))g.DrawImageUnscaled(sw,20+(n%2)*480,60+(n/2)*280);}Text(g,n/2==0?"WALL / ivory pigment + coral tint":n/2==1?"FLOOR / natural wood + existing tint":"LOWER WALL / same wood + darker tint",20,285+(n/2)*280,15);}}
 Save(chart,Path.Combine(root,"preview/neutral_material_comparison_960.png"));}
 }}
}
