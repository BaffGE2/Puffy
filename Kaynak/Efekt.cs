using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;

partial class Opus {
 readonly Timer frames=new Timer{Interval=32};
 readonly Stopwatch hop=new Stopwatch(),slide=new Stopwatch();
 bool motion=true;
 float shownProgress,fromProgress;
 bool animate {get{return motion && Visible && WindowState!=FormWindowState.Minimized && !SystemInformation.HighContrast && SystemInformation.IsMenuAnimationEnabled;}}
 void initEffects(){
  try{motion=File.ReadAllText(H("Veri/motion.txt")).Trim()!="off";}
  catch(IOException){}catch(UnauthorizedAccessException){}
  frames.Tick+=(s,e)=>advanceEffects();
  Shown+=(s,e)=>celebrate();
  VisibleChanged+=(s,e)=>{if(!Visible)stopEffects();};
  Resize+=(s,e)=>{if(WindowState==FormWindowState.Minimized)stopEffects();};
  Disposed+=(s,e)=>frames.Dispose();
 }
 string motionLabel(){
  return motion?F("Efektleri kapat","Turn effects off","Effekte ausschalten","Désactiver les effets","Отключить эффекты")
               :F("Efektleri aç","Turn effects on","Effekte einschalten","Activer les effets","Включить эффекты");
 }
 void toggleMotion(){
  try{
   Directory.CreateDirectory(H("Veri"));writeAtomic(H("Veri/motion.txt"),motion?"off":"on");
   motion=!motion;
   if(motion)celebrate();else stopEffects();
  }catch(Exception ex){fail(ex.Message);}
 }
 void repaintPart(int x,int y,int w,int h){
  Invalidate(Rectangle.Ceiling(new RectangleF(offsetX+x*zoom,offsetY+y*zoom,w*zoom,h*zoom)));
 }
 void displayMeter(float value){
  shownProgress=value;fill.Width=(int)Math.Round(track.Width*value);
  repaintPart(304,170,68,68);
 }
 void moveMeter(float value){
  if(value==progress&&slide.IsRunning)return;
  progress=value;
  if(!animate||value<=shownProgress){slide.Reset();displayMeter(value);return;}
  fromProgress=shownProgress;slide.Restart();frames.Start();
 }
 void celebrate(){
  if(!animate)return;
  hop.Restart();frames.Start();
 }
 void stopEffects(){
  frames.Stop();hop.Reset();slide.Reset();displayMeter(progress);repaintPart(22,20,71,66);
 }
 void advanceEffects(){
  if(!animate){stopEffects();return;}
  if(slide.IsRunning){
   double t=slide.ElapsedMilliseconds/260.0;
   if(t>=1){slide.Reset();displayMeter(progress);}
   else displayMeter(progress-(progress-fromProgress)*(float)Math.Pow(1-t,3));
  }
  if(hop.IsRunning){
   if(hop.ElapsedMilliseconds>=960)hop.Reset();
   repaintPart(22,20,71,66);
  }
  if(!hop.IsRunning&&!slide.IsRunning)frames.Stop();
 }
 static void sparkle(Graphics g,Color color,float x,float y,float r){
  float k=r*.26f;
  using(var b=new SolidBrush(color))g.FillPolygon(b,new[]{new PointF(x,y-r),new PointF(x+k,y-k),new PointF(x+r,y),new PointF(x+k,y+k),new PointF(x,y+r),new PointF(x-k,y+k),new PointF(x-r,y),new PointF(x-k,y-k)});
 }
 void paintPuffy(Graphics g){
  double t=hop.IsRunning?Math.Min(1,hop.ElapsedMilliseconds/960.0):0;
  float light=(float)Math.Sin(Math.PI*t);
  var state=g.Save();
  g.TranslateTransform(0,-5*light*light);
  using(var b=new SolidBrush(mint)){
   g.FillEllipse(b,36,47,23,23);g.FillEllipse(b,47,37,31,32);g.FillEllipse(b,65,49,20,21);g.FillRectangle(b,47,54,29,16);
  }
  using(var b=new SolidBrush(Color.FromArgb(255,162,157))){
   g.FillEllipse(b,46,57,7,4);g.FillEllipse(b,69,57,7,4);
  }
  using(var pen=new Pen(ink,2)){
   pen.StartCap=pen.EndCap=System.Drawing.Drawing2D.LineCap.Round;
   if(t>.28&&t<.56){g.DrawArc(pen,51,53,6,5,190,160);g.DrawArc(pen,65,53,6,5,190,160);}
   else{g.DrawLine(pen,54,53,54,56);g.DrawLine(pen,68,53,68,56);}
   g.DrawArc(pen,57,56,8,6,0,180);
  }
  g.Restore(state);
  sparkle(g,Color.FromArgb(255,211,118),82,39-7*light,4+2*light);
  if(light>.01){
   sparkle(g,Color.FromArgb((int)(240*light),mint),35,44-11*(float)t,5*light);
   sparkle(g,Color.FromArgb((int)(255*light),Color.White),87,65-8*(float)t,3*light);
  }
 }
}
