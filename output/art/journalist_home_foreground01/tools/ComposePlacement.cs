using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Web.Script.Serialization;
public static class ComposePlacement {
 public class V {public double x,y,z;}
 public class Contract {public V cameraPosition,cameraEuler,worldFootAnchor;public double orthographicSize,pixelsPerUnit;public int sortingOrder;public V pivot;}
 static void Text(Graphics g,string s){using(var f=new Font("Segoe UI",12))g.DrawString(s,f,Brushes.Gainsboro,12,10);}
 public static void Run(string root){var c=new JavaScriptSerializer().Deserialize<Contract>(File.ReadAllText(Path.Combine(root,"source/slot_contract.json")));
 using(var src=Image.FromFile(Path.Combine(root,"source/clean960.png")))using(var art=Image.FromFile(Path.Combine(root,"sprites/cabinet_edge.png"))){
 if(src.Width!=960||src.Height!=540||Math.Abs(c.orthographicSize-2)>1e-5||Math.Abs(c.cameraEuler.x-12)>1e-5)throw new Exception("Capture/slot framing changed; review contract");
 double d=540/(2*c.orthographicSize),angle=c.cameraEuler.x*Math.PI/180,sc=d/c.pixelsPerUnit;
 double px=480+(c.worldFootAnchor.x-c.cameraPosition.x)*d,py=270-((c.worldFootAnchor.y-c.cameraPosition.y)*Math.Cos(angle)+(c.worldFootAnchor.z-c.cameraPosition.z)*Math.Sin(angle))*d;
 var rect=new RectangleF((float)(px-c.pivot.x*art.Width*sc),(float)(py-(1-c.pivot.y)*art.Height*sc),(float)(art.Width*sc),(float)(art.Height*sc));
 using(var after=new Bitmap(960,540)){using(var g=Graphics.FromImage(after)){g.DrawImageUnscaled(src,0,0);g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.HighQuality;g.DrawImage(art,rect);}after.Save(Path.Combine(root,"preview/mockup960.png"),ImageFormat.Png);
 using(var pair=new Bitmap(960,1160)){using(var g=Graphics.FromImage(pair)){g.Clear(Color.FromArgb(30,28,35));Text(g,"ACTUAL UNITY CLEAN REFERENCE / SAVED CAMERA ORTHO 2");g.DrawImageUnscaled(src,0,40);g.TranslateTransform(0,580);Text(g,"OFFLINE COMPOSITE / ONE RIGHT CABINET EDGE / IMPORT CHECK PENDING");g.DrawImageUnscaled(after,0,40);}pair.Save(Path.Combine(root,"preview/placement_comparison_960.png"),ImageFormat.Png);}
 using(var labelled=new Bitmap(960,580)){using(var g=Graphics.FromImage(labelled)){g.Clear(Color.FromArgb(30,28,35));Text(g,"OFFLINE COMPOSITE / CURRENT FRAMING / ONE RIGHT FOREGROUND EDGE");g.DrawImageUnscaled(after,0,40);}labelled.Save(Path.Combine(root,"preview/mockup960_labelled.png"),ImageFormat.Png);}
 }
 File.WriteAllText(Path.Combine(root,"source/placement.json"),new JavaScriptSerializer().Serialize(new{world_anchor=new[]{c.worldFootAnchor.x,c.worldFootAnchor.y,c.worldFootAnchor.z},camera_position=new[]{c.cameraPosition.x,c.cameraPosition.y,c.cameraPosition.z},camera_size=c.orthographicSize,pixels_per_projected_metre_at_960=d,pivot=new[]{c.pivot.x,c.pivot.y},sprite_ppu=c.pixelsPerUnit,sorting_order=c.sortingOrder,anchor_screen_px=new[]{px,py},canvas_rect_960=new[]{rect.X,rect.Y,rect.Width,rect.Height},rotation_degrees=new[]{12,0,0},uniform_scale=new[]{1,1,1},note="Orthographic offline composition on real clean capture; no camera, ceiling or fade edits by artist"}));
 }}
}
