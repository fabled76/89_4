using System;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Web.Script.Serialization;

public static class BuildFurniture {
 const double D=1080.0/4.10, Sn=.20791169081775934;
 class Item { public string id,src; public double width,ax,ay,sx,sz; public Bitmap art,shadow,master; public int px,py; public Rectangle bounds; public double scale; }
 static byte[] Read(Bitmap b){var d=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var a=new byte[b.Width*b.Height*4];Marshal.Copy(d.Scan0,a,0,a.Length);b.UnlockBits(d);return a;}
 static Bitmap From(byte[] a,int w,int h){var b=new Bitmap(w,h,PixelFormat.Format32bppArgb);var d=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);Marshal.Copy(a,0,d.Scan0,a.Length);b.UnlockBits(d);return b;}
 static Bitmap Load(string p){using(var a=Image.FromFile(p)){var b=new Bitmap(a.Width,a.Height,PixelFormat.Format32bppArgb);using(var g=Graphics.FromImage(b)){g.CompositingMode=CompositingMode.SourceCopy;g.DrawImageUnscaled(a,0,0);}return b;}}
 static Rectangle Bounds(Bitmap b){var a=Read(b);int l=b.Width,t=b.Height,r=0,d=0;for(int y=0;y<b.Height;y++)for(int x=0;x<b.Width;x++)if(a[(y*b.Width+x)*4+3]>8){l=Math.Min(l,x);t=Math.Min(t,y);r=Math.Max(r,x+1);d=Math.Max(d,y+1);}return Rectangle.FromLTRB(l,t,r,d);}
 static Bitmap Clean(Bitmap b){var a=Read(b);for(int k=0;k<a.Length;k+=4){if(a[k+3]<=2){a[k]=a[k+1]=a[k+2]=a[k+3]=0;}else if(a[k+3]>=250)a[k+3]=255;}return From(a,b.Width,b.Height);}
 static void Save(Bitmap b,string p){Directory.CreateDirectory(Path.GetDirectoryName(p));b.Save(p,ImageFormat.Png);}
 static void Quality(Graphics g){g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.HighQuality;g.CompositingQuality=CompositingQuality.HighQuality;}
 static Bitmap Scale(Bitmap b,int w,int h){var o=new Bitmap(w,h);using(var g=Graphics.FromImage(o)){Quality(g);g.DrawImage(b,0,0,w,h);}return o;}
 static void DrawAt(Graphics g,Item i,double x,double y){g.DrawImageUnscaled(i.shadow,(int)Math.Round(x)-i.px,(int)Math.Round(y)-i.py);g.DrawImageUnscaled(i.art,(int)Math.Round(x)-i.px,(int)Math.Round(y)-i.py);}
 static void Label(Graphics g,string s,int x,int y,int size){using(var f=new Font("Segoe UI",size))g.DrawString(s,f,Brushes.Gainsboro,x,y);}
 public static void Run(string root){
 Directory.CreateDirectory(Path.Combine(root,"source/masters"));
 var specs=new[]{
 new Item{id="desk",src="desk_corrected.png",width=1.35,ax=768,ay=861.5-.2925*Sn*(994/1.35),sx=.59,sz=.265},
 new Item{id="chair",src="chair_generated.png",width=.45,ax=767.5,ay=845-.1975*Sn*(335/.45),sx=.19,sz=.18},
 new Item{id="bed",src="bed_generated.png",width=1.95,ax=768.5,ay=874.5-.3925*Sn*(1437/1.95),sx=.845,sz=.36}};
 var records=new List<object>();
 foreach(var i in specs){
 using(var raw=Load(Path.Combine(root,"source/"+i.src)))i.master=Clean(raw);
 var b=Bounds(i.master);i.scale=D*i.width/b.Width;
 int left=(int)Math.Floor((b.Left-i.ax)*i.scale)-12,top=(int)Math.Floor((b.Top-i.ay)*i.scale)-12;
 int right=(int)Math.Ceiling((b.Right-i.ax)*i.scale)+12,bottom=(int)Math.Ceiling((b.Bottom-i.ay)*i.scale)+12;
 i.px=-left;i.py=-top;i.art=new Bitmap(right-left,bottom-top,PixelFormat.Format32bppArgb);
 using(var g=Graphics.FromImage(i.art)){Quality(g);g.CompositingMode=CompositingMode.SourceCopy;g.DrawImage(i.master,new RectangleF((float)(i.px-i.ax*i.scale),(float)(i.py-i.ay*i.scale),(float)(i.master.Width*i.scale),(float)(i.master.Height*i.scale)));}
 // Coverage only: each pad is a disclosed floor-contact approximation, not a lamp cast shadow.
 var a=new byte[i.art.Width*i.art.Height*4];var pts=new List<object>();
 foreach(int side in new[]{-1,1})foreach(int depth in new[]{-1,1})pts.Add(new {name=(depth<0?"front":"rear")+(side<0?"_left":"_right"),local_world_m=new[]{side*i.sx,0,depth*i.sz},pixel=new[]{i.px+D*side*i.sx,i.py-D*Sn*depth*i.sz}});
 for(int y=0;y<i.art.Height;y++)for(int x=0;x<i.art.Width;x++){
 double coverage=0;foreach(int side in new[]{-1,1})foreach(int depth in new[]{-1,1}){double dx=(x+.5-(i.px+D*side*i.sx))/(D*.026),dy=(y+.5-(i.py-D*Sn*depth*i.sz))/(D*Sn*.026);coverage+=.18*Math.Exp(-.5*(dx*dx+dy*dy));}
 int k=(y*i.art.Width+x)*4;a[k]=33;a[k+1]=24;a[k+2]=28;a[k+3]=(byte)Math.Round(Math.Min(.26,coverage)*255);if(a[k+3]==0)a[k]=a[k+1]=a[k+2]=0;
 }i.shadow=From(a,i.art.Width,i.art.Height);i.bounds=Bounds(i.art);
 Save(i.art,Path.Combine(root,"sprites/"+i.id+".png"));Save(i.shadow,Path.Combine(root,"shadows/"+i.id+"_contact.png"));Save(i.master,Path.Combine(root,"source/masters/"+i.id+"_clean_master.png"));
 using(var blank=new Bitmap(i.art.Width,i.art.Height))Save(blank,Path.Combine(root,"source/ora_layers/"+i.id+"_retouch.png"));
 using(var merged=new Bitmap(i.art.Width,i.art.Height)){using(var g=Graphics.FromImage(merged)){g.DrawImageUnscaled(i.shadow,0,0);g.DrawImageUnscaled(i.art,0,0);}Save(merged,Path.Combine(root,"source/ora_layers/"+i.id+"_merged.png"));}
 records.Add(new {id=i.id,file="sprites/"+i.id+".png",canvas_px=new[]{i.art.Width,i.art.Height},ground_anchor_px=new[]{i.px,i.py},alpha_bounds_px=new[]{i.bounds.Left,i.bounds.Top,i.bounds.Right,i.bounds.Bottom},export_pixels_per_projected_metre=D,source_file="source/"+i.src,source_canvas_px=new[]{i.master.Width,i.master.Height},source_ground_anchor_px=new[]{i.ax,i.ay},source_alpha_bounds_px=new[]{b.Left,b.Top,b.Right,b.Bottom},uniform_resample_factor=i.scale,actual_supports=pts,shadow=new{file="shadows/"+i.id+"_contact.png",canvas_px=new[]{i.art.Width,i.art.Height},ground_anchor_px=new[]{i.px,i.py},method="four local Gaussian foot-contact pads; sigma .026m X/Z; peak .18 coverage; no directional cast shadow"}});
 }
 File.WriteAllText(Path.Combine(root,"source/registration.json"),new JavaScriptSerializer().Serialize(records));
 var neutral=new Bitmap(1920,1080);using(var g=Graphics.FromImage(neutral)){g.Clear(Color.FromArgb(64,62,69));Quality(g);Label(g,"OFFLINE ART COMPARISON / SAME GAMEPLAY DENSITY / 1920 > 960",45,40,23);
 int[] xs={365,900,1450};for(int n=0;n<3;n++){DrawAt(g,specs[n],xs[n],770);Label(g,specs[n].id.ToUpper()+" / D=263.4146",xs[n]-100,840,21);}Label(g,"Soft form shading is baked. Separate contact pads. Dynamic relighting is not proven.",45,965,22);}
 Save(neutral,Path.Combine(root,"preview/neutral_1920.png"));using(var small=Scale(neutral,960,540))Save(small,Path.Combine(root,"preview/neutral_960.png"));neutral.Dispose();
 // Review-only assembly over an existing Unity empty-shell capture, never a runtime room plate.
 using(var old=Load(Path.Combine(root,"source/room_empty_reference.png")))using(var room=Scale(old,1920,1080)){
 using(var g=Graphics.FromImage(room)){Quality(g);
 DrawAt(g,specs[0],736.0975609756098,831.9511504011923);DrawAt(g,specs[2],1500,826.4744522040417);DrawAt(g,specs[1],722.9268292682926,853.8579431897953);
 using(var hero=Load(Path.Combine(root,"source/hero_reference.png"))){double hscale=D/331.03447;double hx=960+.85*D,hy=540-D*(.9781476007338057*(-1.25)+Sn*(-.15));g.DrawImage(hero,new RectangleF((float)(hx-240*hscale),(float)(hy-610*hscale),(float)(hero.Width*hscale),(float)(hero.Height*hscale)));}
 using(var bg=new SolidBrush(Color.FromArgb(220,27,26,32)))g.FillRectangle(bg,0,0,1920,65);Label(g,"OFFLINE MOCKUP / FURNITURE ONLY / EXISTING UNITY EMPTY-SHELL REFERENCE",35,16,24);}
 Save(room,Path.Combine(root,"preview/room_mockup_1920.png"));using(var small=Scale(room,960,540))Save(small,Path.Combine(root,"preview/room_mockup_960.png"));}
 // Edge review at 2x native size on light, teal and dark surfaces.
 var edges=new Bitmap(1920,1080);using(var g=Graphics.FromImage(edges)){g.Clear(Color.FromArgb(30,29,34));Quality(g);Color[] colors={Color.FromArgb(220,208,189),Color.FromArgb(80,127,128),Color.FromArgb(52,57,83)};
 for(int row=0;row<3;row++){using(var br=new SolidBrush(colors[row]))g.FillRectangle(br,0,50+row*330,1920,330);int[] xx={40,820,1260};for(int n=0;n<3;n++)g.DrawImage(specs[n].art,new Rectangle(xx[n],75+row*330,Math.Min(650,specs[n].art.Width),Math.Min(310,specs[n].art.Height)));}Label(g,"ALPHA EDGE REVIEW / LIGHT, TEAL, DARK / native sprite scale",35,10,21);}
 Save(edges,Path.Combine(root,"preview/alpha_edges_1920.png"));edges.Dispose();
 foreach(var i in specs){i.art.Dispose();i.shadow.Dispose();i.master.Dispose();}
 }
}
