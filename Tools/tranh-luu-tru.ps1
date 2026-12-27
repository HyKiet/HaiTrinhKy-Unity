# Vẽ bộ tranh in và giao diện máy quét. Chạy trong thư mục gốc dự án bằng PowerShell 5.1 hoặc pwsh. File phải giữ BOM để 5.1 đọc đúng dấu tiếng Việt.
# Hoàng Sa, Trường Sa là đảo san hô thấp: chân trời là biển và dải cát, không núi, không cọ (góp ý C8).
param([string]$dir=(Resolve-Path Assets/HaiTrinhKy/Art/Textures).Path)
Add-Type -AssemblyName System.Drawing
$ref=if($PSVersionTable.PSVersion.Major -ge 6){[Drawing.Graphics].Assembly.Location,([Drawing.Point].Assembly.Location),([System.ComponentModel.TypeConverter].Assembly.Location),([System.ComponentModel.Component].Assembly.Location),'System.Runtime.dll','System.Drawing.Primitives.dll','System.Private.Windows.Core.dll','System.Private.Windows.GdiPlus.dll'}else{'System.Drawing'}
Add-Type -ReferencedAssemblies $ref -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
public class Plate {
 static Graphics g;
 static Random ran=new Random(1838);
 static Color C(string c){return ColorTranslator.FromHtml("#"+c);}
 const string navy="113847", sea="237574", paper="ffe7b2", red="b73f26", ochre="e79245", mist="85c0aa";
 static void box(string c,float x,float y,float w,float h){using(var b=new SolidBrush(C(c)))g.FillRectangle(b,x,y,w,h);}
 static void dot(string c,float x,float y,float d){using(var b=new SolidBrush(C(c)))g.FillEllipse(b,x-d/2,y-d/2,d,d);}
 static PointF[] path(float[] p){var a=new PointF[p.Length/2];for(int i=0;i<a.Length;i++)a[i]=new PointF(p[2*i],p[2*i+1]);return a;}
 static void poly(string c,params float[] pts){using(var b=new SolidBrush(C(c)))g.FillPolygon(b,path(pts));}
 static void line(string c,float w,params float[] pts){using(var p=new Pen(C(c),w))g.DrawLines(p,path(pts));}
 static void label(string s,int size,string c,int x,int y){
 using(var f=new Font("Georgia",size,FontStyle.Bold,GraphicsUnit.Pixel))
 using(var b=new SolidBrush(C(c)))g.DrawString(s,f,b,x,y);}
 static void boat(int x,int y,float k){
 var save=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(k,k);
 line(navy,4,-250,-27,-40,-337,123,-228,250,-70);
 line(navy,7,-40,-357,-40,-20);line(navy,6,123,-244,123,-36);
 poly(red,-42,-353,-132,-332,-40,-333);
 for(int j=0;j<2;j++){
 var v=g.Save();if(j>0){g.TranslateTransform(150,-8);g.ScaleTransform(.64f,.64f);}
 for(int i=0;i<8;i++){
 float t=i/8f,u=(i+1)/8f;
 float a=-53-132*(float)Math.Pow(t,.56),b=-53-132*(float)Math.Pow(u,.56);
 poly(j==0?red:ochre,a,-326+207*t,b,-326+207*u,48+23*u,-250+196*u,48+23*t,-250+196*t);
 line(paper,2,a,-326+207*t,48+23*t,-250+196*t);
 line(navy,2,a,-326+207*t,b,-326+207*u);
 }
 line(navy,3,-53,-326,48,-250,71,-54,-185,-119);
 line(navy,3,-40,-318,-40,-16);
 g.Restore(v);
 }
 box(ochre,-140,-68,91,32);box(navy,-127,-63,20,25);box(navy,-88,-63,20,25);
 poly(navy,-171,-70,-145,-84,-58,-83,-29,-71);
 poly(navy,-268,-69,-115,-42,23,-39,194,-58,287,-107,246,-42,182,-12,90,0,-180,0,-229,-19);
 line(ochre,5,-253,-53,-119,-29,23,-26,190,-46,267,-84);
 dot(paper,230,-58,13);dot(navy,231,-58,6);
 for(int i=0;i<8;i++)line(paper,2,-100+i*38,-33,-128+i*38,3);
 g.Restore(save);
 }
 // Cây phong ba: thân thấp chia nhánh, tán xòe từng tầng tròn, lá sáng ở mặt trên
 static void phongba(int x,int y,float k){
 var s=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(k,k);
 line(navy,17,6,8,-3,-38,12,-82);line(navy,12,-2,-36,-44,-78,-62,-112);line(navy,12,10,-76,50,-112,62,-140);line(navy,9,12,-80,4,-130);
 float[] t={-66,-122,64, 62,-150,66, 0,-160,74, -30,-196,56, 34,-206,54, 84,-116,44};
 for(int i=0;i<t.Length;i+=3)using(var b=new SolidBrush(C(navy)))g.FillEllipse(b,t[i]-t[i+2],t[i+1]-t[i+2]*.55f,t[i+2]*2,t[i+2]*1.1f);
 for(int i=0;i<t.Length;i+=3)for(int j=0;j<7;j++){float a=(float)(Math.PI*(1.12+j*.127)),u=t[i]+(float)Math.Cos(a)*t[i+2]*.66f,v=t[i+1]+(float)Math.Sin(a)*t[i+2]*.30f;
 poly(j%3==1?mist:sea,u-13,v+7,u-6,v-5,u+8,v-6,u+14,v+4,u+2,v+10);}
 g.Restore(s);}
 static void plate(string dir,bool island){
 using(var im=new Bitmap(1440,1000)){
 g=Graphics.FromImage(im);g.SmoothingMode=SmoothingMode.AntiAlias;
 g.Clear(C(paper));g.SetClip(new Rectangle(37,35,1366,831));
 using(var b=new LinearGradientBrush(new Rectangle(0,0,1440,610),C(island?"438892":"f19151"),C(paper),90f))g.FillRectangle(b,0,0,1440,610);
 int sun=island?437:955;
 dot(island?paper:"ffe8a0",sun,312,262);
 for(int i=0;i<25;i++){
 int x=ran.Next(1430),y=ran.Next(64,450);
 line(paper,ran.Next(2,10),x-100,y,x+ran.Next(30,210),y);}
 box(sea,0,531,1440,30);line(paper,3,0,531,1440,531);
 if(!island){poly("c08b57",838,561,905,541,1010,530,1130,521,1262,524,1360,515,1440,512,1440,561);poly("f3cf95",905,541,1010,530,1130,521,1262,524,1360,515,1440,512,1440,523,1362,527,1262,535,1130,533,1010,540);
 foreach(int x in new[]{1096,1112,1236,1322,1340,1352})dot(navy,x,522-(x%5),20);}
 box(mist,0,558,1440,315);
 for(int y=560;y<874;y+=3){
 int x=sun+ran.Next(-44,44),w=ran.Next(15,136);
 line(paper,2,x-w,y,x+w,y);
 for(int j=0;j<4;j++){
 int a=ran.Next(1440);
 line(j==0?paper:sea,ran.Next(1,6),a,y,a+ran.Next(15,160),y+ran.Next(-2,3));}}
 if(!island){boat(465,698,1.57f);boat(1110,622,.56f);}
 else{
 boat(313,648,.47f);
 poly(navy,470,650,652,572,790,540,1010,532,1240,530,1430,536,1430,693);
 poly("c08b57",537,637,657,592,830,560,1010,551,1240,549,1410,554,1410,683);
 poly(paper,806,538,861,208,944,208,1003,540);
 poly("c99f76",915,538,909,208,944,208,1003,540);
 for(int j=0;j<3;j++){
 int y=220+j*107,w=43+j*18;
 poly(red,903-w,y,903+w,y,913+w,y+55,893-w,y+55);
 box(navy,884,y+65,18,27);}
 box(navy,820,193,166,20);box(navy,852,124,102,69);box(ochre,864,132,77,47);
 line(navy,4,901,122,901,188);
 poly(red,827,125,903,79,978,125);
 line(navy,4,902,90,902,52);
 for(int x=824;x<985;x+=16)box(navy,x,166,4,30);
 line(navy,4,822,165,982,165);
 box(paper,1010,456,222,90);poly(red,980,458,1044,400,1200,400,1259,458);
 for(int x=1030;x<1221;x+=59)box(navy,x,478,32,54);
 phongba(1330,556,1f);
 }
 for(int i=0;i<8;i++){
 int x=ran.Next(690,1310),y=ran.Next(115,295);if(island)x-=480;
 line(navy,4,x-21,y-8,x-7,y-5,x,y,x+12,y-11,x+28,y-15);}
 for(int j=0;j<5;j++){
 int y=721+42*j;
 for(int i=-1;i<13;i++){
 int x=i*135+(j%2)*67;
 for(int k=0;k<4;k++)using(var pen=new Pen(C(k==0?paper:j<2?sea:navy), k==0?7:14))g.DrawBezier(pen,x,y+k*10,x+68,y-44+k*10,x+96,y+19+k*10,x+144,y+k*10);
 }}
 g.ResetClip();
 box(navy,36,864,1368,102);label(island?"T R Ư Ờ N G   S A":"H O À N G   S A",54,paper,island?425:445,878);
 line(ochre,3,102,915,368,915);line(ochre,3,1072,915,1338,915);
 for(int i=0;i<51000;i++){
 int x=ran.Next(1440),y=ran.Next(1000);using(var b=new SolidBrush(Color.FromArgb(31,i%2==0?C(navy):C(paper))))g.FillRectangle(b,x,y,ran.Next(1,6),1);}
 g.Dispose();im.Save(dir+(island?"/T_TruongSaIn.png":"/T_HoangSaIn.png"),ImageFormat.Png);
 }}
 static void screen(string dir){
 using(var im=new Bitmap(1024,568)){
 g=Graphics.FromImage(im);g.SmoothingMode=SmoothingMode.AntiAlias;g.Clear(C("142b39"));
 box(sea,0,0,1024,58);label("PHÒNG LƯU TRỮ     /     Số hóa tư liệu",24,paper,26,13);
 for(int j=0;j<3;j++)dot(j==0?ochre:mist,931+j*27,27,13);
 box("233e4a",0,59,202,520);
 for(int i=0;i<6;i++){int y=100+i*64;box(i==1?sea:"233e4a",0,y-10,201,54);box(ochre,17,y+5,25,18);box(ochre,17,y+1,12,6);label("HS  /  0"+(i+1),19,paper,54,y);}
 box("bd9460",316,103,289,386);box(paper,312,99,288,384);
 label("HOÀNG SA",30,navy,349,145);box(navy,347,192,212,3);
 for(int j=0;j<12;j++)box(navy,347,214+j*14,j%4==3?119:205,3);
 box(red,477,401,57,47);box(paper,486,409,39,31);box(red,491,412,29,25);
 box("223f4b",710,60,314,509);label("HỒ SƠ  /  1838",28,paper,734,105);
 for(int i=0;i<6;i++){box(mist,739,184+i*32,ran.Next(80,196),6);box(sea,739,198+i*32,224,2);}
 label("Đang quét",20,mist,737,422);box(navy,739,463,230,13);box("6dd9bc",739,463,163,13);
 line(mist,2,245,515,650,515);dot(ochre,452,515,16);
 g.Dispose();im.Save(dir+"/T_PhongMay.png",ImageFormat.Png);
 }}
 public static void Draw(string dir){plate(dir,false);plate(dir,true);screen(dir);}
}
'@
[Plate]::Draw($dir)

