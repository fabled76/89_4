using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;

public static class SurfacePolish {
 public class Knob { public double medium_gain,fine_gain,guide_band_gain,seam_protection; }
 public class Settings { public int fine_radius_px,coarse_radius_px,box_passes,guide_edge_fade_px; public Knob wall,wood; }
 static byte[] Bytes(Bitmap b){var d=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var a=new byte[b.Width*b.Height*4];Marshal.Copy(d.Scan0,a,0,a.Length);b.UnlockBits(d);return a;}
 static Bitmap Image(byte[] a,int w,int h){var b=new Bitmap(w,h,PixelFormat.Format32bppArgb);var d=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);Marshal.Copy(a,0,d.Scan0,a.Length);b.UnlockBits(d);return b;}
 static Bitmap Load(string p){using(var src=System.Drawing.Image.FromFile(p)){var b=new Bitmap(src.Width,src.Height,PixelFormat.Format32bppArgb);using(var g=Graphics.FromImage(b)){g.CompositingMode=CompositingMode.SourceCopy;g.DrawImageUnscaled(src,0,0);}return b;}}
 static void Save(Bitmap b,string p){Directory.CreateDirectory(Path.GetDirectoryName(p));b.Save(p,ImageFormat.Png);}
 static float[] Floats(Bitmap b){var a=Bytes(b);var f=new float[b.Width*b.Height*3];for(int i=0;i<b.Width*b.Height;i++)for(int c=0;c<3;c++)f[i*3+c]=a[i*4+c]/255f;return f;}
 static int Wrap(int i,int n){return (i%n+n)%n;}
 // Periodic O(N) box filtering; three passes approximate scale bands without moving texture phase.
 static float[] Pass(float[] a,int w,int h,int r,bool vertical){var o=new float[a.Length];int lines=vertical?w:h,n=vertical?h:w;
 for(int line=0;line<lines;line++)for(int c=0;c<3;c++){double sum=0;for(int k=-r;k<=r;k++){int pos=Wrap(k,n);sum+=a[(vertical?(pos*w+line):(line*w+pos))*3+c];}
 for(int k=0;k<n;k++){int idx=(vertical?(k*w+line):(line*w+k))*3+c;o[idx]=(float)(sum/(r*2+1));int minus=Wrap(k-r,n),plus=Wrap(k+r+1,n);sum+=a[(vertical?(plus*w+line):(line*w+plus))*3+c]-a[(vertical?(minus*w+line):(line*w+minus))*3+c];}}
 return o;}
 static float[] Blur(float[] a,int w,int h,int r,int count){var o=a;for(int i=0;i<count;i++){o=Pass(o,w,h,r,false);o=Pass(o,w,h,r,true);}return o;}
 static double Clamp(double v,double a,double b){return Math.Max(a,Math.Min(b,v));}
 static float Lum(float[] f,int idx){return .0722f*f[idx*3]+.7152f*f[idx*3+1]+.2126f*f[idx*3+2];}
 static Bitmap Process(Bitmap source,Bitmap guide,Settings cfg,Knob knob,string root,string id){
 int w=source.Width,h=source.Height;
 if(guide.Width* h!=guide.Height*w)throw new Exception("Guide aspect differs; do not distort material");
 var src=Floats(source);float[] gd;using(var aligned=Small(guide,w,h))gd=Floats(aligned);
 var fine=Blur(src,w,h,cfg.fine_radius_px,cfg.box_passes);var broad=Blur(src,w,h,cfg.coarse_radius_px,cfg.box_passes);
 var gf=Blur(gd,w,h,cfg.fine_radius_px,cfg.box_passes);var gb=Blur(gd,w,h,cfg.coarse_radius_px,cfg.box_passes);gd=null;
 float[] guard=null;
 if(knob.seam_protection>0){
 var gradient=new float[src.Length];for(int y=0;y<h;y++)for(int x=0;x<w;x++){
 int i=y*w+x;gradient[i*3]=Math.Abs(Lum(src,y*w+Wrap(x+2,w))-Lum(src,y*w+Wrap(x-2,w)))/4;
 gradient[i*3+1]=Math.Abs(Lum(src,Wrap(y+2,h)*w+x)-Lum(src,Wrap(y-2,h)*w+x))/4;}
 var horizontal=Pass(gradient,w,h,36,false);var vertical=Pass(gradient,w,h,16,true);guard=new float[w*h];
 for(int i=0;i<guard.Length;i++)guard[i]=(float)Clamp((Math.Max(horizontal[i*3+1],vertical[i*3])-.0013)/.0045,0,1);
 }
 var output=new float[src.Length];double[] srcMean=new double[3],outMean=new double[3];
 for(int y=0;y<h;y++)for(int x=0;x<w;x++){
 int p=y*w+x;double dist=Math.Min(Math.Min(x,w-1-x),Math.Min(y,h-1-y));double t=Clamp(dist/cfg.guide_edge_fade_px,0,1);double fade=t*t*(3-2*t);double protect=guard==null?0:guard[p]*knob.seam_protection;
 for(int c=0;c<3;c++){int k=p*3+c;double edited=broad[k]+knob.medium_gain*(fine[k]-broad[k])+knob.fine_gain*(src[k]-fine[k])+fade*knob.guide_band_gain*(gf[k]-gb[k]);
 output[k]=(float)(edited*(1-protect)+src[k]*protect);srcMean[c]+=src[k];outMean[c]+=output[k];}}
 var a=new byte[w*h*4];for(int p=0;p<w*h;p++){for(int c=0;c<3;c++)a[p*4+c]=(byte)Math.Round(Clamp(output[p*3+c]+(srcMean[c]-outMean[c])/(w*h),0,1)*255);a[p*4+3]=255;}
 return Image(a,w,h);
 }
 static void Text(Graphics g,string s,int x,int y,int size){using(var f=new Font("Segoe UI",size))g.DrawString(s,f,Brushes.Gainsboro,x,y);}
 static Bitmap Small(Bitmap b,int w,int h){var o=new Bitmap(w,h);using(var g=Graphics.FromImage(o)){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(b,0,0,w,h);}return o;}
 static bool In(int x,int y,int l,int t,int r,int b){return x>=l&&x<r&&y>=t&&y<b;}
 static Bitmap LabelFrame(Bitmap im,string title){var o=new Bitmap(960,580);using(var g=Graphics.FromImage(o)){g.Clear(Color.FromArgb(30,29,35));Text(g,title,14,9,14);g.DrawImage(im,0,40,960,540);}return o;}
 static void Mockup(string root,Settings cfg){
 using(var shot=Load(Path.Combine(root,"source/room_reference.png"))){int w=shot.Width,h=shot.Height;if(w!=1600||h!=900)throw new Exception("Reference mask requires1600x900; do not silently reframe");
 var mask=new float[w*h*3];for(int y=0;y<h;y++)for(int x=0;x<w;x++){
 int role=0;if(In(x,y,100,270,1500,456))role=1;if(In(x,y,100,466,1500,609)||y>=628)role=2;
 if(In(x,y,548,145,974,433)||In(x,y,1177,178,1403,645)||In(x,y,895,340,1008,707)||In(x,y,94,460,498,678)||In(x,y,486,460,612,661)||In(x,y,608,437,897,691)||In(x,y,975,599,1080,695))role=0;
 if(role>0)mask[(y*w+x)*3+role-1]=1;
 }
 var soft=Blur(mask,w,h,3,2);var raw=Bytes(shot);var src=Floats(shot);var fine=Blur(src,w,h,1,1);var broad=Blur(src,w,h,6,2);var outBytes=(byte[])raw.Clone();var maskBytes=new byte[w*h*4];
 for(int p=0;p<w*h;p++){int role=mask[p*3]>0?1:mask[p*3+1]>0?2:0;maskBytes[p*4+3]=255;if(role==0)continue;double weight=Clamp((soft[p*3+role-1]-.5)*2,0,1);var k=role==1?cfg.wall:cfg.wood;
 for(int c=0;c<3;c++){double edited=broad[p*3+c]+k.medium_gain*(fine[p*3+c]-broad[p*3+c])+k.fine_gain*(src[p*3+c]-fine[p*3+c]);outBytes[p*4+c]=(byte)Math.Round(Clamp(src[p*3+c]*(1-weight)+edited*weight,0,1)*255);}
 maskBytes[p*4+(role==1?2:1)]=(byte)(255*weight);
 }
 using(var after=Image(outBytes,w,h))using(var m=Image(maskBytes,w,h)){
 Save(after,Path.Combine(root,"preview/room_after_detail_mockup_1600.png"));Save(m,Path.Combine(root,"source/mockup_surface_mask.png"));
 using(var before960=Small(shot,960,540))using(var after960=Small(after,960,540))using(var left=LabelFrame(before960,"BEFORE / LAST VERIFIED HOME FRAME"))using(var right=LabelFrame(after960,"OFFLINE DETAIL MOCKUP / NOT UNITY IMPORT EVIDENCE")){
 Save(left,Path.Combine(root,"preview/room_before_960.png"));Save(right,Path.Combine(root,"preview/room_after_960.png"));using(var pair=new Bitmap(960,1160)){using(var g=Graphics.FromImage(pair)){g.DrawImageUnscaled(left,0,0);g.DrawImageUnscaled(right,0,580);}Save(pair,Path.Combine(root,"preview/room_comparison_960.png"));}
 }}
 }}
 public static void Run(string root){
 var cfg=new JavaScriptSerializer().Deserialize<Settings>(File.ReadAllText(Path.Combine(root,"settings.json")));
 string[] names={"Stucco","Wood"};var before=new Bitmap[2];var after=new Bitmap[2];
 for(int n=0;n<2;n++){before[n]=Load(Path.Combine(root,"source/"+names[n]+"_Quiet_original.png"));using(var guide=Load(Path.Combine(root,"source/"+names[n]+"_detail_edit.png")))after[n]=Process(before[n],guide,cfg,n==0?cfg.wall:cfg.wood,root,names[n]);
 Save(after[n],Path.Combine(root,"exports/"+names[n]+"_HomePolish01.png"));}
 // Matched native texel crops; no enlargement/sharpening difference between sides.
 using(var board=new Bitmap(1280,1400)){using(var g=Graphics.FromImage(board)){g.Clear(Color.FromArgb(32,31,37));Text(g,"CURRENT MATERIAL / PREFERRED HOME POLISH01",25,18,23);
 for(int n=0;n<2;n++){int y=70+n*650;g.DrawImage(before[n],new Rectangle(20,y,600,600),new Rectangle(670,670,600,600),GraphicsUnit.Pixel);g.DrawImage(after[n],new Rectangle(660,y,600,600),new Rectangle(670,670,600,600),GraphicsUnit.Pixel);Text(g,n==0?"STUCCO / native crop":"WOOD / native crop",25,y+606,17);}}
 Save(board,Path.Combine(root,"preview/texture_crops_1280.png"));using(var sm=Small(board,960,1050))Save(sm,Path.Combine(root,"preview/texture_crops_960.png"));}
 // Full tiles at equal reduction; also verifies pattern phase visually.
 using(var board=new Bitmap(1280,1400)){using(var g=Graphics.FromImage(board)){g.Clear(Color.FromArgb(32,31,37));g.InterpolationMode=InterpolationMode.HighQualityBicubic;Text(g,"MATCHED FULL TILES / SAME SIZE, SCALE AND PIGMENT",20,18,23);for(int n=0;n<2;n++){int y=70+n*650;g.DrawImage(before[n],20,y,600,600);g.DrawImage(after[n],660,y,600,600);}}Save(board,Path.Combine(root,"preview/full_tiles_1280.png"));}
 for(int n=0;n<2;n++){before[n].Dispose();after[n].Dispose();}
 if(File.Exists(Path.Combine(root,"source/room_reference.png")))Mockup(root,cfg);
 }
}
