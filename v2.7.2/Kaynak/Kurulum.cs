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
[assembly:AssemblyVersion(Surum.Assembly)]
class Setup:Form {
 TextBox folder=new TextBox();
 Button install=new Button(),browse=new Button();
 Label info=new Label();
 bool running;
 Setup(){
 Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 Text="Puffy Test   •   "+Surum.No;ClientSize=new Size(570,338);Font=new Font("Segoe UI",10);
 StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;
 BackColor=Color.FromArgb(20,28,42);ForeColor=Color.White;
 var title=new Label{Text="Puffy "+Surum.No+"   /   Kurulum",Font=new Font("Segoe UI",18,FontStyle.Bold)};
 title.SetBounds(24,18,510,45);Controls.Add(title);
 folder.Text=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Puffy-Test");
 folder.SetBounds(28,78,412,32);Controls.Add(folder);
 browse.Text="Seç…";browse.SetBounds(446,75,96,32);Controls.Add(browse);
 browse.Click+=(o,e)=>{using(var dlg=new FolderBrowserDialog()){dlg.SelectedPath=folder.Text;if(dlg.ShowDialog()==DialogResult.OK)folder.Text=dlg.SelectedPath;}};
 info.SetBounds(26,110,516,48);info.Text="Önce Puffy’yi kapat. Kaynak kodu ve uygulama güncellenir. Ayarlar ve çeviriler korunur.";Controls.Add(info);
 install.Text="Kur veya güncelle";install.BackColor=Color.FromArgb(95,232,201);install.ForeColor=Color.Black;install.SetBounds(322,274,218,42);Controls.Add(install);
 var shortcut=new CheckBox{Text="Masaüstü kısayolu oluştur",Checked=true,AutoSize=true};shortcut.Location=new Point(28,190);Controls.Add(shortcut);
 var archive=new CheckBox{Text="Kurulum dosyasını Puffy klasöründe sakla",Checked=false,AutoSize=true};archive.Location=new Point(28,160);Controls.Add(archive);
 var progress=new ProgressBar{Minimum=0,Maximum=100};progress.SetBounds(28,233,514,9);Controls.Add(progress);
 var open=new Button{Text="Puffy’yi aç",BackColor=install.BackColor,ForeColor=Color.Black,Visible=false};open.Bounds=install.Bounds;Controls.Add(open);
 open.Click+=(o,e)=>{try{System.Diagnostics.Process.Start(Path.Combine(folder.Text,"Puffy.exe"));Close();}catch(Exception ex){info.Text=ex.Message;}};
 install.Click+=async(o,e)=>{
 if(running)return;
 running=true;archive.Enabled=false;shortcut.Enabled=false;folder.Enabled=browse.Enabled=install.Enabled=false;info.Text="Dosyalar hazırlanıyor…";
 try{
 var dest=folder.Text.Trim();folder.Text=dest;
 var reporter=new Progress<int>(value=>progress.Value=value);
 await Task.Run(()=>Deploy(dest,reporter));
 info.Text="Puffy "+Surum.No+" kuruldu. Oyunlarını ve kayıtlı bağlantını kullanabilirsin.";
 if(shortcut.Checked){
 try{
 var file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Puffy-Test.lnk");
 if(!File.Exists(file)){
 dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
 dynamic link=shell.CreateShortcut(file);link.TargetPath=Path.Combine(dest,"Puffy.exe");link.WorkingDirectory=dest;link.Save();
 }else info.Text="Kurulum tamamlandı. Mevcut masaüstü kısayolu korundu.";
 }catch{info.Text="Kurulum tamamlandı ancak kısayol oluşturulamadı.";}
 }
 if(archive.Checked){
 try{await Task.Run(()=>Archive(dest));}
 catch(Exception){info.Text="Uygulama kuruldu. Kurucu kopyalanamadı, mevcut dosyalar korundu.";}
 }
 install.Visible=false;open.Visible=true;
 }
 catch(Exception ex){info.Text=ex.Message;shortcut.Enabled=true;folder.Enabled=browse.Enabled=install.Enabled=true;}
 finally{running=false;archive.Enabled=true;}};
 FormClosing+=(o,e)=>{e.Cancel=running;};
 }
 static void Archive(string root){
 var src=Assembly.GetExecutingAssembly().Location;
 var dest=Path.Combine(root,"Puffy-Kurulum-"+Assembly.GetExecutingAssembly().GetName().Version.ToString(3)+".exe");
 if(String.Equals(Path.GetFullPath(src),Path.GetFullPath(dest),StringComparison.OrdinalIgnoreCase))return;
 if(File.Exists(dest)){
 using(var hash=System.Security.Cryptography.SHA256.Create())
 using(var a=File.OpenRead(src))using(var b=File.OpenRead(dest))
 if(hash.ComputeHash(a).SequenceEqual(hash.ComputeHash(b)))return;
 throw new IOException();
 }
 var stage=dest+"."+Guid.NewGuid().ToString("N")+".tmp";
 try{File.Copy(src,stage,false);File.Move(stage,dest);}
 finally{if(File.Exists(stage))File.Delete(stage);}
 }
 static void Deploy(string dest,IProgress<int> progress=null){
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
 int index=0;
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
 if(progress!=null)progress.Report(++index*100/zip.Entries.Count);
 }
 Directory.CreateDirectory(Path.Combine(root,"Veri"));
 }catch{while(undo.Count>0)undo.Pop()();throw;}
 }
 }}
 [STAThread]static int Main(string[] args){
 if(args.Length>=1&&args[0]=="--test"){
 var temp=Path.Combine(Path.GetTempPath(),"Puffy-"+Guid.NewGuid().ToString("N"));
 if(args.Length==2){
 Directory.CreateDirectory(Path.Combine(temp,"Kaynak"));
 Directory.CreateDirectory(Path.Combine(temp,"Veri"));
 File.WriteAllText(Path.Combine(temp,"Veri","profil-test.json"),"{}");
 File.Copy(Path.Combine(args[1],"Puffy.exe"),Path.Combine(temp,"Puffy.exe"));
 File.Copy(Path.Combine(args[1],"Kaynak","game.cjs"),Path.Combine(temp,"Kaynak","game.cjs"));
 }
 Deploy(temp);Archive(temp);Archive(temp);
 if(!File.Exists(Path.Combine(temp,"Puffy-Kurulum-"+Assembly.GetExecutingAssembly().GetName().Version.ToString(3)+".exe")))return 4;
 if(args.Length==2){
 if(File.ReadAllText(Path.Combine(temp,"Veri","profil-test.json"))!="{}")return 5;
 var rollback=Directory.GetDirectories(Path.Combine(temp,"Yedek")).Single();
 if(!File.ReadAllBytes(Path.Combine(rollback,"Puffy.exe")).SequenceEqual(File.ReadAllBytes(Path.Combine(args[1],"Puffy.exe"))))return 6;
 }
 var test=Path.Combine(temp,"Veri","test.txt");File.WriteAllText(test,"OK");Deploy(temp);
 if(AssemblyName.GetAssemblyName(Path.Combine(temp,"Puffy.exe")).Version!=new Version(Surum.Assembly))return 2;
 if(File.ReadAllText(test)!="OK"||!File.Exists(Path.Combine(temp,"Motor","node.exe")))return 1;
 Directory.Delete(temp,true);return 0;}
 Application.EnableVisualStyles();Application.Run(new Setup());return 0;}
}