using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
class Logo {
 static byte[] Draw(int n){
 using(var b=new Bitmap(n,n))
 using(var g=Graphics.FromImage(b)){
 g.SmoothingMode=SmoothingMode.AntiAlias;g.ScaleTransform(n/256f,n/256f);
 var path=new GraphicsPath();
 path.AddArc(6,6,112,112,180,90);path.AddArc(138,6,112,112,270,90);path.AddArc(138,138,112,112,0,90);path.AddArc(6,138,112,112,90,90);path.CloseFigure();
 var bg=new LinearGradientBrush(new Point(34,6),new Point(208,250),Color.FromArgb(20,183,249),Color.FromArgb(73,28,200));
 bg.InterpolationColors=new ColorBlend{Colors=new[]{Color.FromArgb(24,193,250),Color.FromArgb(39,98,238),Color.FromArgb(75,31,197)},Positions=new[]{0f,.54f,1f}};
 g.FillPath(bg,path);
 g.TranslateTransform(128,128);
 foreach(var c in new[]{Color.White,Color.FromArgb(98,255,230)}){
 var pen=new Pen(c,19){StartCap=LineCap.Round};
 g.DrawArc(pen,-77,-77,154,154,188,126);
 g.FillPolygon(new SolidBrush(c),new[]{new Point(29,-40),new Point(69,-79),new Point(81,-26)});
 g.RotateTransform(180);
 }
 var tri=new GraphicsPath();tri.AddPolygon(new[]{new Point(-17,-33),new Point(37,0),new Point(-17,33)});
 g.FillPath(Brushes.White,tri);g.DrawPath(new Pen(Color.White,13){LineJoin=LineJoin.Round},tri);
 if(n==256)b.Save("logo.png",ImageFormat.Png);
 var ms=new MemoryStream();b.Save(ms,ImageFormat.Png);return ms.ToArray();
 }}
 static void Main(){int[] sizes={16,20,24,32,40,48,64,96,128,256};
 using(var w=new BinaryWriter(File.Create("Flow.ico"))){w.Write((short)0);w.Write((short)1);w.Write((short)sizes.Length);
 int offset=6+16*sizes.Length;var blobs=Array.ConvertAll(sizes,Draw);
 for(int i=0;i<sizes.Length;i++){w.Write((byte)sizes[i]);w.Write((byte)sizes[i]);w.Write((short)0);w.Write((short)1);w.Write((short)32);w.Write(blobs[i].Length);w.Write(offset);offset+=blobs[i].Length;}
 foreach(var a in blobs)w.Write(a);}}
}
