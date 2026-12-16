#if PUFFY_TEST
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
partial class Opus {
 [STAThread] static int VoiceSmoke(){
 Application.EnableVisualStyles();
 lang=0;
 var dir=Path.Combine(Path.GetTempPath(),"puffy-ui-"+Guid.NewGuid().ToString("N"));
 Directory.CreateDirectory(dir);
 int code=1,stage=0,ticks=0;
 try{
 using(var app=new Opus()){
 app.loading=true;app.targetBox.SelectedIndex=0;app.loading=false;
 app.folder=dir;app.meta=new Meta{lines=3,total=3,done=3};
 var rows=new[]{new Row{file="test.rpy",who="Maya",line=1,id="1234567890123456",src="Hi!",tr="Selam!"},
 new Row{file="test.rpy",who="Ali",line=2,id="2234567890123456",src="Hello!",tr="Merhaba!"},
 new Row{file="test.rpy",who="Maya",line=3,id="3234567890123456",src="How are you?",tr="Nasılsınız?"}};
 File.WriteAllText(app.P("katalog.json"),app.js.Serialize(rows));
 using(var timer=new Timer{Interval=100}){
 timer.Tick+=(s,e)=>{
 if(++ticks>150){Console.Error.WriteLine("Timeout "+stage+" "+app.status.Text);Environment.Exit(4);}
 var win=Application.OpenForms.Cast<Form>().FirstOrDefault(x=>x!=app&&x.Visible);
 if(stage==0){stage=1;app.voiceSettings();return;}
 if(win==null)return;
 try{
 if(stage==1){
 var g=win.Controls.OfType<DataGridView>().Single();
 g.Rows.Add("Maya","Ali",app.toneName("informal"),"Short sentences","test.rpy",1,4);
 stage=2;
 win.Controls.OfType<Panel>().Single().Controls.OfType<Button>().Single().PerformClick();return;
 }
 if(stage==2&&win.Controls.OfType<TabControl>().Any()){
 var grid=win.Controls.OfType<TabControl>().Single().TabPages[0].Controls.OfType<DataGridView>().Single();
 if(grid.Rows.Count!=1||Convert.ToString(grid.Rows[0].Cells[0].Value)!=rows[2].id)throw new Exception("QA filter "+grid.Rows.Count);
 if(!File.ReadAllText(app.P("ai-analiz.json")).Contains("Short sentences"))throw new Exception("Style");
 code=0;timer.Stop();win.Close();Application.ExitThread();
 }
 }catch(Exception error){Console.Error.WriteLine(error);Environment.Exit(2);}
 };
 timer.Start();Application.Run();
 }
 }
 }finally{Directory.Delete(dir,true);}
 return code;
 }
}
class VoiceSmokeApp{
 [STAThread]static int Main(){return (int)typeof(Opus).GetMethod("VoiceSmoke",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Static).Invoke(null,null);}
}
#endif