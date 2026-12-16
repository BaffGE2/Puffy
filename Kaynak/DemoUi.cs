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
    if(++ticks>380)throw new Exception("Timeout "+phase+" "+app.status.Text);
    if(app.busy)return;
    if(phase==0&&app.meta!=null){
     if(!app.isDemo||!app.translate.Enabled||app.meta.total!=50||app.meta.done!=0)throw new Exception("Demo startup");
     captureDemo(app,"startup");phase=1;app.translate.PerformClick();return;
    }
    if(phase==1){
     if(app.meta.done!=50||app.meta.warnings!=0)throw new Exception("Demo failed "+app.status.Text);
     if(app.level!=Result.Success||!app.hideNotice.Enabled||app.events.Count!=1)throw new Exception("Missing success");
     app.verifyPatch();
     var state=app.P("puffy-manifest.json");var before=File.ReadAllBytes(state);
     try{File.WriteAllText(state,"{}");app.verifyPatch();throw new Exception("Invalid manifest accepted");}
     catch(InvalidDataException){}finally{File.WriteAllBytes(state,before);}
     app.toggleMotion();
     if(app.motion||app.frames.Enabled||app.shownProgress!=app.progress)throw new Exception("Reduced motion");
     using(var other=new Opus()){if(other.motion)throw new Exception("Motion preference");}
     app.toggleMotion();
     app.advancedView.PerformClick();
     if(!app.advanced||!app.quickAI.Visible||File.ReadAllText(H("Veri/view.txt"))!="advanced")throw new Exception("Advanced view");
     captureDemo(app,"advanced");
     app.simpleView.PerformClick();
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
     var tabs=win.Controls.OfType<TabControl>().Single();
     tabs.SelectedIndex=1;if(!tabs.TabPages[1].Visible)throw new Exception("Glossary");
     tabs.SelectedIndex=0;captureDemo(win,"editor");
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
    if(phase==15){app.advancedView.PerformClick();phase=16;app.review.PerformClick();return;}
    if(phase==16){
     var win=Application.OpenForms.Cast<Form>().Single(x=>x!=app&&x.Visible);
     var button=win.Controls.OfType<FlowLayoutPanel>().SelectMany(x=>x.Controls.OfType<Button>()).Single(x=>x.Text=="Вставить отчёт");
     button.PerformClick();if(!summary.Contains("Проверьте стиль"))throw new Exception("Paste");
     var grid=win.Controls.OfType<TabControl>().Single().TabPages[0].Controls.OfType<DataGridView>().Single();
     if(grid.Rows.Count!=1||!grid.Rows[0].Cells[1].Value.ToString().Contains("[player_name]"))throw new Exception("Row");
     captureDemo(win,"ru-editor");win.Close();phase=17;return;
    }
    if(phase==17){app.simpleView.PerformClick();app.languages.SelectedIndex=0;phase=18;app.targetBox.SelectedIndex=0;return;}
    if(phase==18){
     if(app.target!="tr"||app.meta.done!=50||app.folder.Contains("Diller"))throw new Exception("Back to Turkish");
     app.languages.SelectedIndex=2;phase=19;app.targetBox.SelectedIndex=2;return;
    }
    if(phase==19){
     if(app.target!="de"||app.meta.done!=0||app.meta.total!=50||readTarget("Veri/demo-target.txt",demoCodes)!=2)throw new Exception("German profile");
     phase=20;app.translate.PerformClick();return;
    }
    if(phase==20){
     if(app.meta.done!=50||app.meta.warnings!=0||app.session.Text!="")throw new Exception("German demo "+app.status.Text);
     captureDemo(app,"de-start");phase=21;app.play.PerformClick();return;
    }
    if(phase==21){
     var win=Application.OpenForms.Cast<Form>().Single(x=>x!=app&&x.Visible);
     var bar=win.Controls.OfType<FlowLayoutPanel>().Single();
     var box=bar.Controls.OfType<CheckBox>().Single();
     var buttons=win.Controls.OfType<TableLayoutPanel>().Single().Controls.OfType<Button>().ToArray();
     var body=win.Controls.OfType<Panel>().Single(x=>x.GetType()==typeof(Panel)&&x.Controls.OfType<TextBox>().Any()).Controls.OfType<TextBox>().Single();
     if(!body.Text.Contains("Vor zwölf Jahren")||box.Text!="Deutsch")throw new Exception("Deutsch");
     box.Checked=false;if(!body.Text.Contains("last ferry"))throw new Exception("Original");
     box.Checked=true;bar.Controls.OfType<TextBox>().Single().Text="Jörg";buttons[0].PerformClick();buttons[0].PerformClick();
     if(!body.Text.Contains("Jörg"))throw new Exception("German player name");
     for(int i=0;i<6;i++)buttons[0].PerformClick();
     if(!buttons[1].Text.Contains("Die Rückseite der Fahrkarte lesen"))throw new Exception("German choices");
     captureDemo(win,"de-preview");buttons[1].PerformClick();
     if(!body.Text.Contains("Wasserzeichen"))throw new Exception("German branch");
     win.Close();phase=22;return;
    }
    if(phase==22){phase=23;app.review.PerformClick();return;}
    if(phase==23){
     var win=Application.OpenForms.Cast<Form>().Single(x=>x!=app&&x.Visible);
     var grid=win.Controls.OfType<TabControl>().Single().TabPages[0].Controls.OfType<DataGridView>().Single();
     if(grid.Rows.Count!=50||!win.Controls.OfType<FlowLayoutPanel>().SelectMany(x=>x.Controls.OfType<ComboBox>()).Any(x=>x.Items.Contains("Deutsche Grammatik")))throw new Exception("German editor");
     captureDemo(win,"de-editor");win.Close();phase=24;return;
    }
    if(phase==24){
     app.languages.SelectedIndex=0;
     if(app.target!="de")throw new Exception("UI changed target");
     int prior=app.activeLaunch;
     app.Size=new Size(1024,700);
     if(app.busy||app.activeLaunch!=prior)throw new Exception("Resize triggered a scan");
     app.advancedView.PerformClick();
     app.finishTranslation("all",new State{state="error"},true);
     if(app.level!=Result.Error||app.hideNotice.Enabled)throw new Exception("Network success false positive");
     app.finishTranslation("all",new State{state="quota"},true);
     if(app.level!=Result.Warning||app.hideNotice.Enabled)throw new Exception("Quota");
     app.finishTranslation("all",new State{state="paused"},true);
     if(app.level!=Result.Warning)throw new Exception("Pause");
     app.finishTranslation("all",null,true);
     if(app.level!=Result.Error)throw new Exception("No result");
     app.finishTranslation("batch",new State{state="finished",size=2,results=new[]{new ResultRow{lang="tr",done=1,total=1},new ResultRow{lang="de",native=true}}},true);
     if(app.level!=Result.Success)throw new Exception("Batch");
     var file=H("bad.puffypack");File.WriteAllText(file,"{}");
     phase=25;app.run("import",file);return;
    }
    if(phase==25){
     if(app.level!=Result.Error||!app.dismiss.Visible||app.hideNotice.Enabled||!app.status.Text.Contains("Paketi")||app.meta.done!=50)throw new Exception("Bad pack error "+app.level+" "+app.dismiss.Visible+" "+app.hideNotice.Enabled+" "+app.status.Text+" "+app.folder);
     captureDemo(app,"error");
     app.dismiss.PerformClick();
     if(app.level!=Result.Info||app.dismiss.Visible)throw new Exception("Reset");
     phase=26;app.historyButton.PerformClick();return;
    }
    if(phase==26){
     var win=Application.OpenForms.Cast<Form>().Single(x=>x!=app&&x.Visible);
     if(!win.Controls.OfType<TextBox>().Single().Text.Contains("Paketi"))throw new Exception("History");
     captureDemo(win,"history");win.Close();phase=27;return;
    }
    if(phase==27){
     for(int i=0;i<22;i++)app.ok("Test "+i);
     if(app.events.Count!=20||app.events[0].body!="Test 21")throw new Exception("History limit");
     app.hideNotice.Interval=250;phase=28;return;
    }
    if(phase==28){
     if(app.level==Result.Success)return;
     if(app.level!=Result.Info)throw new Exception("Auto hide");
     using(var another=new Opus()){if(!another.advanced)throw new Exception("View persistence");}
     app.simpleView.PerformClick();
     string token;
     app.exe=H("Fake.exe");app.meta=new Meta{lang="German"};
     app.loading=true;app.targetBox.Items.Clear();app.targetBox.Items.AddRange(targetNames);app.targetBox.SelectedIndex=1;
     var start=app.gameStart(out token);
     if(app.target!="de"||start.EnvironmentVariables["RENPY_LANGUAGE"]!="German"||start.EnvironmentVariables.ContainsKey("RENPY_SEARCHPATH")||token!=null)throw new Exception("Native launch");
     app.targetBox.SelectedIndex=4;
     if(app.gameStart(out token).EnvironmentVariables.ContainsKey("RENPY_LANGUAGE"))throw new Exception("Original launch");
     clock.Stop();app.Close();
    }
   };
   clock.Start();Application.Run(app);if(phase!=28)return 1;
  }
  Console.WriteLine("PASS demo startup, offline run, preview, names, branching, editor, remove and reapply, Russian profile, preview report, private name, copy/paste, row selection, German preview, editing, UI and native language isolation, view memory, glossary, real bad import, state classification, notification expiry and history");return 0;
 }
}
class DemoSmokeApp{
 [STAThread] static int Main(){try{return Opus.SmokeDemo();}catch(Exception e){Console.Error.WriteLine(e);return 1;}}
}
#endif
