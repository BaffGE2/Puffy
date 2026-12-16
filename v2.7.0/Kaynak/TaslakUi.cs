#if PUFFY_TEST
using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
partial class Opus {
 public static int DraftSmoke(){
 Application.EnableVisualStyles();
 Control.CheckForIllegalCrossThreadCalls=true;
 Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
 using(var app=new Opus())
 using(var clock=new Timer{Interval=150}){
 int langIndex=0,phase=0,elapsed=0,questions=0;
 var dir=Path.Combine(Path.GetTempPath(),"PuffyDraft-"+Guid.NewGuid().ToString("N"));
 Directory.CreateDirectory(dir);
 app.meta=new Meta{lines=2,total=2,done=2};
 app.askDraft=(f,text,buttons)=>{questions++;return questions==1?DialogResult.No:DialogResult.Yes;};
 clock.Tick+=(s,e)=>{
 if(++elapsed>160)throw new Exception("Timeout "+phase+" "+app.status.Text);
 if(phase==0){
 questions=0;app.targetBox.SelectedIndex=langIndex;
 app.folder=Path.Combine(dir,app.target);Directory.CreateDirectory(app.folder);
 File.WriteAllText(app.P("katalog.json"),app.js.Serialize(new[]{new Row{src="Hello",tr="Hallo",id="1234567890123456",file="x.rpy"},new Row{src="Hi",tr="Hi!",id="2234567890123456",file="x.rpy"}}));
 File.WriteAllText(app.P("duzen.json"),"{\"edits\":{},\"terms\":{\"A\":\"B\"}}");
 phase=1;app.openEditor(false);return;
 }
 var win=Application.OpenForms.Cast<Form>().FirstOrDefault(f=>f.Controls.OfType<TabControl>().Any());
 if(phase==4&&win==null){phase=5;app.openEditor(false);return;}
 if(phase==6&&win==null){
 if(questions!=4)throw new Exception("question count "+questions);
 Console.WriteLine("PASS draft "+app.target);langIndex++;phase=0;
 if(langIndex==4){clock.Stop();Application.ExitThread();}
 return;}
 if(win==null)return;
 var grid=win.Controls.OfType<TabControl>().Single().TabPages[0].Controls.OfType<DataGridView>().Single();
 if(phase==1){grid.CurrentCell=grid.Rows[0].Cells[3];grid.BeginEdit(true);grid.EditingControl.Text="Taslak "+app.target;phase=2;return;}
 if(phase==2&&File.Exists(app.P(DraftName))){
 var draft=app.js.Deserialize<EditorDraft>(File.ReadAllText(app.P(DraftName)));
 if(draft.terms.Count!=1||draft.edits["1234567890123456"]!="Taslak "+app.target)throw new Exception("snapshot");
 phase=3;win.Close();return;}
 if(phase==3){if(!win.Visible||questions!=1)throw new Exception("cancel");phase=4;win.Close();return;}
 if(phase==5){
 if(Convert.ToString(grid.Rows[0].Cells[3].Value)!="Taslak "+app.target)throw new Exception("recover");
 phase=6;win.Close();}
 };
 try{clock.Start();Application.Run();}finally{Directory.Delete(dir,true);}
 }return 0;
 }
}
class DraftSmokeApp {
 [STAThread] static int Main(){try{return Opus.DraftSmoke();}catch(Exception ex){Console.Error.WriteLine(ex);return 1;}}
}
#endif
