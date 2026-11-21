using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
public static class PrepareForeground {
 public class Settings {public int[] source_crop_xywh,opaque_target_RGB8,canvas_px; public double export_pixels_per_projected_metre,projected_art_height_m,soft_edge_sigma_export_px,internal_form_gain; public int padding_top_right_px,inner_padding_px;public string side;public bool extend_cropped_mass;}
 static byte[] Bytes(Bitmap b){var d=b.LockBits(new Rectangle(0,0,b.Width,b.Height),ImageLockMode.ReadOnly,PixelFormat.Format32bppArgb);var a=new byte[b.Width*b.Height*4];Marshal.Copy(d.Scan0,a,0,a.Length);b.UnlockBits(d);return a;}
 static Bitmap Img(byte[] a,int w,int h){var b=new Bitmap(w,h,PixelFormat.Format32bppArgb);var d=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format32bppArgb);Marshal.Copy(a,0,d.Scan0,a.Length);b.UnlockBits(d);return b;}
 static Bitmap Load(string p){using(var src=Image.FromFile(p)){var b=new Bitmap(src.Width,src.Height,PixelFormat.Format32bppArgb);using(var g=Graphics.FromImage(b)){g.CompositingMode=CompositingMode.SourceCopy;g.DrawImageUnscaled(src,0,0);}return b;}}
 static double C(double x,double l,double h){return Math.Max(l,Math.Min(h,x));}
 static float[] Soft(float[] a,int w,int h,double sigma){int r=(int)Math.Ceiling(sigma*3);var k=new double[r*2+1];double sum=0;for(int j=-r;j<=r;j++){k[j+r]=Math.Exp(-.5*j*j/(sigma*sigma));sum+=k[j+r];}for(int j=0;j<k.Length;j++)k[j]/=sum;
 var tmp=new float[a.Length];var o=new float[a.Length];for(int y=0;y<h;y++)for(int x=0;x<w;x++){double v=0;for(int j=-r;j<=r;j++)v+=a[y*w+(int)C(x+j,0,w-1)]*k[j+r];tmp[y*w+x]=(float)v;}
 for(int y=0;y<h;y++)for(int x=0;x<w;x++){double v=0;for(int j=-r;j<=r;j++)v+=tmp[(int)C(y+j,0,h-1)*w+x]*k[j+r];o[y*w+x]=(float)v;}return o;}
 public static void Run(string root){var cfg=new JavaScriptSerializer().Deserialize<Settings>(File.ReadAllText(Path.Combine(root,"settings.json")));var crop=cfg.source_crop_xywh;
 using(var raw=Load(Path.Combine(root,"source/cabinet_edge_generated.png"))){var a=Bytes(raw);double[] mean=new double[3];int count=0;for(int k=0;k<a.Length;k+=4)if(a[k+3]>=250){for(int c=0;c<3;c++)mean[c]+=a[k+c];count++;}for(int c=0;c<3;c++)mean[c]/=count;
 for(int k=0;k<a.Length;k+=4){a[k+3]=a[k+3]>=16?(byte)255:(byte)0;for(int c=0;c<3;c++)a[k+c]=(byte)Math.Round(C(cfg.opaque_target_RGB8[2-c]+cfg.internal_form_gain*(a[k+c]-mean[c]),cfg.opaque_target_RGB8[2-c]-4,cfg.opaque_target_RGB8[2-c]+4));}
 using(var clean=Img(a,raw.Width,raw.Height))using(var cut=clean.Clone(new Rectangle(crop[0],crop[1],crop[2],crop[3]),PixelFormat.Format32bppArgb)){
 if(cfg.side=="right")cut.RotateFlip(RotateFlipType.RotateNoneFlipX);
 int pad=cfg.padding_top_right_px;double scale=(cfg.canvas_px[1]-pad)/(double)crop[3];int iw=(int)Math.Ceiling(crop[2]*scale),ih=(int)Math.Round(crop[3]*scale),w=cfg.canvas_px[0],h=cfg.canvas_px[1],ox=cfg.inner_padding_px;
 using(var canvas=new Bitmap(w,h,PixelFormat.Format32bppArgb)){using(var g=Graphics.FromImage(canvas)){g.CompositingMode=CompositingMode.SourceCopy;g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(cut,new RectangleF(ox,pad,(float)(crop[2]*scale),(float)(crop[3]*scale)));}
 var data=Bytes(canvas);
 if(cfg.extend_cropped_mass)for(int y=0;y<h;y++){int refx=ox+iw-3,k=(y*w+refx)*4;for(int x=refx+1;x<w;x++){int dest=(y*w+x)*4;for(int c=0;c<3;c++)data[dest+c]=data[k+c];data[dest+3]=data[k+3]>=128?(byte)255:(byte)0;}}
 var alpha=new float[w*h];for(int p=0;p<alpha.Length;p++)alpha[p]=data[p*4+3];alpha=Soft(alpha,w,h,cfg.soft_edge_sigma_export_px);
 for(int p=0;p<alpha.Length;p++){byte cov=(byte)Math.Round(C(alpha[p],0,255));if(cov>=253)cov=255;if(cov<=1)cov=0;data[p*4+3]=cov;for(int c=0;c<3;c++){if(cov==0)data[p*4+c]=0;else if(data[p*4+c]==0)data[p*4+c]=(byte)cfg.opaque_target_RGB8[2-c];}}
 using(var result=Img(data,w,h)){result.Save(Path.Combine(root,"sprites/cabinet_edge.png"),ImageFormat.Png);
 using(var board=new Bitmap(960,600)){using(var g=Graphics.FromImage(board)){g.Clear(Color.FromArgb(88,80,83));using(var f=new Font("Segoe UI",16))g.DrawString("ART ONLY / FOREGROUND EDGE / no room placement proof",f,Brushes.Gainsboro,20,16);g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.DrawImage(result,new RectangleF(50,80,w*.5f,h*.5f));g.DrawImage(result,new RectangleF(250,80,w,h));}board.Save(Path.Combine(root,"preview/alpha_form_review_960.png"));}
 }
 var rec=new{file="sprites/cabinet_edge.png",canvas_px=new[]{w,h},export_pixels_per_projected_metre=cfg.export_pixels_per_projected_metre,anchor_px=new[]{w/2,h},pivot_normalized=new[]{.5,0.0},anchor_semantics="bottom-centre of cropped slot canvas; NOT visible cabinet feet",uniform_contour_resample_scale=scale,source_crop_xywh=crop,projected_size_m=new[]{w/cfg.export_pixels_per_projected_metre,h/cfg.export_pixels_per_projected_metre},opacity="interior255; Gaussian feather only silhouette alpha; right/bottom crop edge clamped",soft_sigma_export_px=cfg.soft_edge_sigma_export_px,side=cfg.side,construction="mirror one narrow source corner, then continue cropped opaque plane offscreen; no contour stretching"};File.WriteAllText(Path.Combine(root,"source/registration.json"),new JavaScriptSerializer().Serialize(rec));
 }} }}
}
