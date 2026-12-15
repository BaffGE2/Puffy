using System;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections.Generic;
[assembly:AssemblyVersion("1.4.0.0")]
class Setup:Form {
 TextBox folder=new TextBox();
 Button install=new Button(),browse=new Button();
 Label info=new Label();
 bool running;
 Setup(){
 Text="Puffy   •   1.4.0";ClientSize=new Size(570,250);Font=new Font("Segoe UI",10);
 StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;
 BackColor=Color.FromArgb(28,30,46);ForeColor=Color.White;
 var title=new Label{Text="Puffy kurulumu",Font=new Font("Segoe UI",18,FontStyle.Bold)};
 title.SetBounds(24,18,510,45);Controls.Add(title);
 folder.Text=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Puffy");
 folder.SetBounds(28,78,412,32);Controls.Add(folder);
 browse.Text="Seç…";browse.SetBounds(446,75,96,32);Controls.Add(browse);
 browse.Click+=(o,e)=>{using(var dlg=new FolderBrowserDialog()){dlg.SelectedPath=folder.Text;if(dlg.ShowDialog()==DialogResult.OK)folder.Text=dlg.SelectedPath;}};
 info.SetBounds(26,116,516,64);info.Text="Puffy kapalı olmalı. Mevcut çevirilerin ve ayarların korunur. Yeni kurulumda Google bağlantısı ayrıca yapılandırılır.";Controls.Add(info);
 install.Text="Kur veya güncelle";install.BackColor=Color.FromArgb(183,166,255);install.ForeColor=Color.Black;install.SetBounds(322,185,218,40);Controls.Add(install);
 install.Click+=async(o,e)=>{
 if(running)return;
 running=true;folder.Enabled=browse.Enabled=install.Enabled=false;info.Text="Dosyalar hazırlanıyor…";
 try{var dest=folder.Text;await Task.Run(()=>Deploy(dest));info.Text="Puffy 1.4.0 hazır. Klasöründeki Puffy.exe ile açabilirsin.";install.Visible=false;}
 catch(Exception ex){info.Text=ex.Message;folder.Enabled=browse.Enabled=install.Enabled=true;}
 finally{running=false;}};
 FormClosing+=(o,e)=>{e.Cancel=running;};
 }
 static void Deploy(string dest){
 if(!Path.IsPathRooted(dest))throw new Exception("Tam klasör yolu seç.");
 var root=Path.GetFullPath(dest).TrimEnd('\\')+"\\";
 if(root==Path.GetPathRoot(root))throw new Exception("Bir uygulama klasörü seç.");
 bool first;
 using(var mutex=new Mutex(true,@"Local\PuffyTranslate1",out first)){
 if(!first)throw new Exception("Puffy açık. Uygulamayı kapatıp tekrar dene.");
 var app=Path.Combine(root,"Puffy.exe");
 if(Directory.Exists(root)&&Directory.EnumerateFileSystemEntries(root).Any()){
 if(!File.Exists(app)||!File.Exists(Path.Combine(root,@"Kaynak\game.cjs")))throw new Exception("Boş bir klasör veya Puffy klasörünü seç.");
 if(AssemblyName.GetAssemblyName(app).Version>Assembly.GetExecutingAssembly().GetName().Version)throw new Exception("Daha yeni bir sürüm zaten kurulu.");
 }
 Directory.CreateDirectory(root);
 var backup=Path.Combine(root,"Yedek","Kurulum-"+Guid.NewGuid().ToString("N"));
 var undo=new Stack<Action>();
 using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("Puffy.zip"))
 using(var zip=new ZipArchive(stream,ZipArchiveMode.Read)){
 try{
 foreach(var file in zip.Entries){
 var rel=file.FullName.Replace('/','\\');
 if(!(rel.StartsWith(@"Kaynak\")||rel==@"Motor\node.exe"||rel=="Puffy.exe"||rel=="README.md"||rel==".gitignore")||rel.Contains("..")||rel.Contains(":"))throw new InvalidDataException();
 var dst=Path.GetFullPath(Path.Combine(root,rel));
 if(!dst.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException();
 Directory.CreateDirectory(Path.GetDirectoryName(dst));

 var old=Path.Combine(backup,rel);var tmp=dst+"."+Guid.NewGuid().ToString("N")+".tmp";
 try{
 file.ExtractToFile(tmp);
 if(File.Exists(dst)){
 Directory.CreateDirectory(Path.GetDirectoryName(old));File.Replace(tmp,dst,old);
 undo.Push(()=>File.Copy(old,dst,true));
 }else{File.Move(tmp,dst);undo.Push(()=>File.Delete(dst));}
 }finally{if(File.Exists(tmp))File.Delete(tmp);}
 }
 Directory.CreateDirectory(Path.Combine(root,"Veri"));
 }catch{while(undo.Count>0)undo.Pop()();throw;}
 }
 }}
 [STAThread]static int Main(string[] args){
 if(args.Length==1&&args[0]=="--test"){
 var temp=Path.Combine(Path.GetTempPath(),"Puffy-"+Guid.NewGuid().ToString("N"));
 Deploy(temp);var test=Path.Combine(temp,"Veri","test.txt");File.WriteAllText(test,"OK");Deploy(temp);
 if(File.ReadAllText(test)!="OK"||!File.Exists(Path.Combine(temp,"Motor","node.exe")))return 1;
 Directory.Delete(temp,true);return 0;}
 Application.EnableVisualStyles();Application.Run(new Setup());return 0;}
}
