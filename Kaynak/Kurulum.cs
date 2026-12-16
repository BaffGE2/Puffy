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
 static int language;
 static string L(string tr,string de,string ru){return language==2?de:language==4?ru:tr;}
 Setup(){
 Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 Text="Puffy   •   "+Surum.Title;ClientSize=new Size(570,338);Font=new Font("Segoe UI",10);
 StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;
 BackColor=Color.FromArgb(20,28,42);ForeColor=Color.White;
 var title=new Label{Font=new Font("Segoe UI",18,FontStyle.Bold)};
 title.SetBounds(24,18,352,45);Controls.Add(title);
 var pick=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName="Türkçe / Deutsch / Русский"};
 pick.Items.AddRange(new[]{"Türkçe","Deutsch","Русский"});pick.SetBounds(382,25,160,32);Controls.Add(pick);
 folder.Text=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Puffy-Test");
 folder.SetBounds(28,78,412,32);Controls.Add(folder);
 browse.SetBounds(446,75,96,32);Controls.Add(browse);
 browse.Click+=(o,e)=>{using(var dlg=new FolderBrowserDialog()){dlg.SelectedPath=folder.Text;if(dlg.ShowDialog()==DialogResult.OK)folder.Text=dlg.SelectedPath;}};
 info.SetBounds(26,110,516,48);Controls.Add(info);
 install.BackColor=Color.FromArgb(95,232,201);install.ForeColor=Color.Black;install.SetBounds(322,274,218,42);Controls.Add(install);
 var shortcut=new CheckBox{Checked=true,AutoSize=true};shortcut.Location=new Point(28,190);Controls.Add(shortcut);
 var archive=new CheckBox{Checked=false,AutoSize=true};archive.Location=new Point(28,160);Controls.Add(archive);
 var progress=new ProgressBar{Minimum=0,Maximum=100};progress.SetBounds(28,233,514,9);Controls.Add(progress);
 var open=new Button{BackColor=install.BackColor,ForeColor=Color.Black,Visible=false};open.Bounds=install.Bounds;Controls.Add(open);
 pick.SelectedIndexChanged+=(o,e)=>{
 language=pick.SelectedIndex*2;
 title.Text="Puffy "+Surum.No+"   /   "+L("Kurulum","Installation","Установка");
 browse.Text=L("Seç…","Ordner…","Обзор…");
 info.Text=L("Önce Puffy’yi kapat. Ayarlar ve çeviriler korunur.","Schließe zuerst Puffy. Einstellungen und Übersetzungen bleiben erhalten.","Сначала закройте Puffy. Настройки и переводы сохранятся.");
 shortcut.Text=L("Masaüstü kısayolu oluştur","Desktopverknüpfung erstellen","Создать ярлык на рабочем столе");
 archive.Text=L("Kurulum dosyasını Puffy klasöründe sakla","Installationsdatei im Puffy-Ordner speichern","Сохранить установщик в папке Puffy");
 install.Text=L("Kur veya güncelle","Installieren / Update","Установить / обновить");
 open.Text=L("Puffy’yi aç","Puffy öffnen","Открыть Puffy");
 };
 var locale=System.Globalization.CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
 pick.SelectedIndex=locale=="de"?1:locale=="ru"?2:0;
 open.Click+=(o,e)=>{try{System.Diagnostics.Process.Start(Path.Combine(folder.Text,"Puffy.exe"));Close();}catch(Exception ex){info.Text=ex.Message;}};
 install.Click+=async(o,e)=>{
 if(running)return;
 running=true;pick.Enabled=archive.Enabled=false;shortcut.Enabled=false;folder.Enabled=browse.Enabled=install.Enabled=false;info.Text=L("Dosyalar hazırlanıyor…","Dateien werden vorbereitet…","Подготовка файлов…");
 try{
 var dest=folder.Text.Trim();folder.Text=dest;
 var reporter=new Progress<int>(value=>progress.Value=value);
 await Task.Run(()=>Deploy(dest,reporter));
 info.Text="Puffy "+Surum.Title+L(" kuruldu."," wurde installiert."," установлена.");
 if(shortcut.Checked){
 try{
 var file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"Puffy-Test.lnk");
 if(!File.Exists(file)){
 dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
 dynamic link=shell.CreateShortcut(file);link.TargetPath=Path.Combine(dest,"Puffy.exe");link.WorkingDirectory=dest;link.Save();
 }else info.Text=L("Kurulum tamamlandı. Mevcut masaüstü kısayolu korundu.","Fertig. Die vorhandene Desktopverknüpfung blieb erhalten.","Готово. Существующий ярлык сохранён.");
 }catch{info.Text=L("Kurulum tamamlandı ancak kısayol oluşturulamadı.","Installiert. Die Verknüpfung konnte nicht erstellt werden.","Программа установлена, но ярлык создать не удалось.");}
 }
 if(archive.Checked){
 try{await Task.Run(()=>Archive(dest));}
 catch(Exception){info.Text=L("Uygulama kuruldu. Kurucu kopyalanamadı, mevcut dosyalar korundu.","Installiert. Die Kopie des Installationsprogramms konnte nicht gespeichert werden.","Программа установлена, но установщик скопировать не удалось.");}
 }
 install.Visible=false;open.Visible=true;
 }
 catch(Exception ex){info.Text=ex.Message;pick.Enabled=shortcut.Enabled=true;folder.Enabled=browse.Enabled=install.Enabled=true;}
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
 static void CheckTarget(string root,string path){
  string full=Path.GetFullPath(path);
  if(!full.StartsWith(root,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException();
  for(var here=full;here!=null&&here.Length>=root.Length-1;here=Path.GetDirectoryName(here)){
   try{if((File.GetAttributes(here)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException(L("Bağlantı içermeyen bir klasör seç.","Wähle einen Ordner ohne Verknüpfungen.","Выберите папку без ссылок."));}
   catch(FileNotFoundException){}catch(DirectoryNotFoundException){}
  }
 }
 static void Deploy(string dest,IProgress<int> progress=null){
 if(!System.Text.RegularExpressions.Regex.IsMatch(dest,@"^[A-Za-z]:[\\/]")&&!dest.StartsWith(@"\\",StringComparison.Ordinal))throw new Exception(L("Tam klasör yolu seç.","Wähle einen vollständigen Ordnerpfad.","Укажите полный путь к папке."));
 var root=Path.GetFullPath(dest).TrimEnd('\\')+"\\";
 if(root==Path.GetPathRoot(root))throw new Exception(L("Bir uygulama klasörü seç.","Wähle einen Programmordner.","Выберите папку приложения."));
 bool first;
 using(var mutex=new Mutex(true,@"Local\PuffyTranslate1",out first)){
 if(!first)throw new Exception(L("Puffy açık. Uygulamayı kapatıp tekrar dene.","Schließe Puffy und versuche es erneut.","Закройте Puffy и повторите попытку."));
 var app=Path.Combine(root,"Puffy.exe");
 CheckTarget(root,app);CheckTarget(root,Path.Combine(root,"Veri","ui.txt"));CheckTarget(root,Path.Combine(root,"Yedek"));
 if(Directory.Exists(root)&&Directory.EnumerateFileSystemEntries(root).Any()){
 if(!File.Exists(app)||!File.Exists(Path.Combine(root,@"Kaynak\game.cjs")))throw new Exception(L("Boş bir klasör veya Puffy klasörünü seç.","Wähle einen leeren Ordner oder einen Puffy-Ordner.","Выберите пустую папку или папку Puffy."));
 if(AssemblyName.GetAssemblyName(app).Version>Assembly.GetExecutingAssembly().GetName().Version)throw new Exception(L("Daha yeni bir sürüm zaten kurulu.","Eine neuere Version ist bereits installiert.","Уже установлена более новая версия."));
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
 if(!(rel.StartsWith(@"Kaynak\")||rel==@"Motor\node.exe"||rel=="Puffy.exe"||rel=="README.md"||rel=="README.en.md"||rel==".gitignore")||rel.Contains("..")||rel.Contains(":"))throw new InvalidDataException();
 var dst=Path.GetFullPath(Path.Combine(root,rel));
 CheckTarget(root,dst);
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
 var ui=Path.Combine(root,"Veri","ui.txt");
 if(!File.Exists(ui)){
 using(var writer=new StreamWriter(new FileStream(ui,FileMode.CreateNew,FileAccess.Write)))writer.Write(language);
 }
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
 language=2;Deploy(temp);Archive(temp);Archive(temp);
 if(File.ReadAllText(Path.Combine(temp,"Veri","ui.txt"))!="2")return 7;
 language=4;
 if(!File.Exists(Path.Combine(temp,"Puffy-Kurulum-"+Assembly.GetExecutingAssembly().GetName().Version.ToString(3)+".exe")))return 4;
 if(args.Length==2){
 if(File.ReadAllText(Path.Combine(temp,"Veri","profil-test.json"))!="{}")return 5;
 var rollback=Directory.GetDirectories(Path.Combine(temp,"Yedek")).Single();
 if(!File.ReadAllBytes(Path.Combine(rollback,"Puffy.exe")).SequenceEqual(File.ReadAllBytes(Path.Combine(args[1],"Puffy.exe"))))return 6;
 }
 var test=Path.Combine(temp,"Veri","test.txt");File.WriteAllText(test,"OK");Deploy(temp);
 if(File.ReadAllText(Path.Combine(temp,"Veri","ui.txt"))!="2")return 8;
 if(AssemblyName.GetAssemblyName(Path.Combine(temp,"Puffy.exe")).Version!=new Version(Surum.Assembly))return 2;
 if(File.ReadAllText(test)!="OK"||!File.Exists(Path.Combine(temp,"Motor","node.exe")))return 1;
 Directory.Delete(temp,true);return 0;}
 Application.EnableVisualStyles();Application.Run(new Setup());return 0;}
}