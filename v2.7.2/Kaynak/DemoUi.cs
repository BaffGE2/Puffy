#if PUFFY_TEST
using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
partial class Opus {
 static void captureDemo(Form win,string name){
  using(var b=new Bitmap(win.Width,win.Height)){
   win.DrawToBitmap(b,new Rectangle(Point.Empty,b.Size));b.Save(H(name+".png"),System.Drawing.Imaging.ImageFormat.Png);
  }
 }
 public static int SmokeDemo(){
  Application.EnableVisualStyles();
  Control.CheckForIllegalCrossThreadCalls=true;
  Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
  if(File.Exists(H("Veri/Demo/LastFerry/katalog.json")))throw new Exception("Use a clean test directory");
  using(var app=new Opus())
  using(var clock=new Timer{Interval=100}){
   int phase=0,ticks=0;string clipboard="",summary="";
   putReport=value=>clipboard=value;getReport=()=>clipboard;
   displayReport=(owner,value)=>summary=value;
   clock.Tick+=(s,e)=>{
    if(++ticks>220)throw new Exception("Timeout "+phase+" "+app.status.Text);
    if(app.busy)return;
    if(phase==0&&app.meta!=null){
     if(!app.isDemo||!app.translate.Enabled||app.meta.total!=50||app.meta.done!=0)throw new Exception("Demo startup");
     captureDemo(app,"startup");phase=1;app.translate.PerformClick();return;
    }
    if(phase==1){
     if(app.meta.done!=50||app.meta.warnings!=0)throw new Exception("Demo failed "+app.status.Text);
     phase=2;app.play.PerformClick();return;
    }
    if(phase==2){
     var win=Application.OpenForms.Cast<Form>().Single(x=>x!=app&&x.Visible);
     var actions=win.Controls.OfType<TableLayoutPanel>().Single().Controls.OfType<Button>().ToArray();
     var input=win.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<TextBox>().Single();
     var lang=win.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<CheckBox>().Single();
     var content=win.Controls.OfType<Panel>().Single(x=>x.GetType()==typeof(Panel)&&x.Controls.OfType<TextBox>().Any()).Controls.OfType<TextBox>().Single();
     if(!content.Text.Contains("Son vapur"))throw new Exception("First line");
     lang.Checked=false;if(!content.Text.Contains("last ferry"))throw new Exception("English");
     lang.Checked=true;
     input.Text="Çağrı";actions[0].PerformClick();actions[0].PerformClick();
     if(!content.Text.Contains("Çağrı"))throw new Exception("Name");
     for(int i=0;i<6;i++)actions[0].PerformClick();
     if(!actions[1].Text.Contains("Biletin"))throw new Exception("Choice");
     captureDemo(win,"preview");
     actions[1].PerformClick();
     if(!content.Text.Contains("Filigran"))throw new Exception("Route");
     for(int i=0;i<40&&!actions[0].Text.Contains("Baştan");i++)actions[0].PerformClick();
     if(!actions[0].Text.Contains("Baştan"))throw new Exception("Ending");
     actions[0].PerformClick();win.Close();phase=3;return;
    }
    if(phase==3){phase=4;app.review.PerformClick();return;}
    if(phase==4){
     var win=Application.OpenForms.Cast<Form>().Single(x=>x!=app&&x.Visible);
     var grid=win.Controls.OfType<TabControl>().Single().TabPages[0].Controls.OfType<DataGridView>().Single();
     if(grid.Rows.Count!=50)throw new Exception("Editor");
     win.Close();phase=5;return;
    }
    if(phase==5){phase=6;app.run("disable",null);return;}
    if(phase==6){
     if(!app.meta.disabled)throw new Exception("Disable failed");
     phase=7;app.play.PerformClick();return;
    }
    if(phase==7){
     var win=Application.OpenForms.Cast<Form>().Single(x=>x!=app&&x.Visible);
     var box=win.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<CheckBox>().Single();
     if(box.Checked||box.Enabled)throw new Exception("Translation active");
     win.Close();phase=8;return;
    }
    if(phase==8){phase=9;app.togglePatch();return;}
    if(phase==9){
     if(app.meta.disabled||app.meta.done!=50)throw new Exception("Reapply failed");
     phase=10;app.targetBox.SelectedIndex=1;return;
    }
    if(phase==10){
     if(app.target!="ru"||app.meta.done!=0||app.meta.total!=50)throw new Exception("Russian language isolation");
     app.languages.SelectedIndex=4;phase=11;app.translate.PerformClick();return;
    }
    if(phase==11){
     if(app.meta.done!=50||app.meta.warnings!=0)throw new Exception(app.status.Text);
     phase=12;app.play.PerformClick();return;
    }
    if(phase==12){
     var win=Application.OpenForms.Cast<Form>().Single(x=>x!=app&&x.Visible);
     var next=win.Controls.OfType<TableLayoutPanel>().Single().Controls.OfType<Button>().First();
     win.Controls.OfType<FlowLayoutPanel>().Single().Controls.OfType<TextBox>().Single().Text="ТестИмя";
     next.PerformClick();next.PerformClick();
     var report=win.Controls.OfType<Panel>().SelectMany(x=>x.Controls.OfType<Button>()).Single(x=>x.Text=="Сообщить об ошибке");
     captureDemo(win,"ru-preview");phase=13;report.PerformClick();return;
    }
    if(phase==13){
     var form=Application.OpenForms.Cast<Form>().Single(x=>x.Text.StartsWith("Отчёт"));
     form.Controls.OfType<TextBox>().OrderBy(x=>x.Top).Last().Text="Проверьте стиль, пожалуйста.";
     captureDemo(form,"ru-report");
     form.Controls.OfType<Button>().Single(x=>x.Text==copyLabel()).PerformClick();
     var parsed=parseFeedback(clipboard,"LastFerry","ru");
     if(parsed.category!="fluency"||!parsed.source.Contains("[player_name]")||clipboard.Contains("ТестИмя")||!parsed.scene.Contains("15")||!parsed.translation.Contains("Это тебе"))throw new Exception("Report identity");
     form.Close();phase=14;return;
    }
    if(phase==14){Application.OpenForms.Cast<Form>().Single(x=>x!=app&&x.Visible).Close();phase=15;return;}
    if(phase==15){phase=16;app.review.PerformClick();return;}
    if(phase==16){
     var win=Application.OpenForms.Cast<Form>().Single(x=>x!=app&&x.Visible);
     var button=win.Controls.OfType<FlowLayoutPanel>().SelectMany(x=>x.Controls.OfType<Button>()).Single(x=>x.Text=="Вставить отчёт");
     button.PerformClick();if(!summary.Contains("Проверьте стиль"))throw new Exception("Paste");
     var grid=win.Controls.OfType<TabControl>().Single().TabPages[0].Controls.OfType<DataGridView>().Single();
     if(grid.Rows.Count!=1||!grid.Rows[0].Cells[1].Value.ToString().Contains("[player_name]"))throw new Exception("Row");
     captureDemo(win,"ru-editor");win.Close();phase=17;return;
    }
    if(phase==17){app.languages.SelectedIndex=0;phase=18;app.targetBox.SelectedIndex=0;return;}
    if(phase==18){
     if(app.target!="tr"||app.meta.done!=50||app.folder.Contains("Diller"))throw new Exception("Back to Turkish");
     clock.Stop();app.Close();
    }
   };
   clock.Start();Application.Run(app);if(phase!=18)return 1;
  }
  Console.WriteLine("PASS demo startup, offline run, preview, names, branching, editor, remove and reapply, Russian profile, preview report, private name, copy/paste and row selection");return 0;
 }
}
class DemoSmokeApp{
 [STAThread] static int Main(){try{return Opus.SmokeDemo();}catch(Exception e){Console.Error.WriteLine(e);return 1;}}
}
#endif
