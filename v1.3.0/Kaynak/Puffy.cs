using System;
using System.IO;
using System.Text;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Linq;

[assembly:System.Reflection.AssemblyVersion("1.3.0.0")]
partial class Opus : Form {
 static readonly string home=AppDomain.CurrentDomain.BaseDirectory;
 static string H(string f){return Path.Combine(home,f);}
 static Color ink=Color.FromArgb(19,20,32), slate=Color.FromArgb(39,41,60), mint=Color.FromArgb(183,166,255), dim=Color.FromArgb(192,195,215);
 static string steam=@"C:\Program Files (x86)\Steam\steamapps\common";
 static string original=Path.Combine(steam,"No More Money","NoMoreMoney.exe");
 string exe,folder;
 string P(string f){return Path.Combine(folder,f);}
 class Meta { public int review{get;set;} public string lang{get;set;} public int nativeCount{get;set;} public int sources{get;set;} public int unsupported{get;set;} public int lines{get;set;} public int total{get;set;} public int done{get;set;} }
 class State { public int translated{get;set;} public int review{get;set;}public string message{get;set;} public int done{get;set;} public int total{get;set;} public int eta{get;set;}}
 Meta meta;
 JavaScriptSerializer js=new JavaScriptSerializer{MaxJsonLength=134217728};
 Timer timer=new Timer{Interval=600};
 bool busy,working,loading;
 ListBox list=new ListBox();
 List<string> games=new List<string>();
 Label title,sub,stats,detail,status,session;
 Panel fill,track;
 Button translate,pause,sample,play,review,import;
 Label L(string t,int x,int y,int w,int h,float size,Color color,bool bold=false){
 var l=new Label{Text=t,ForeColor=color,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),AutoEllipsis=true};
 l.BackColor=Color.Transparent;l.SetBounds(x,y,w,h);Controls.Add(l);return l;}
 Button B(string t,int x,int y,int w,Action fn,bool primary=false){
 var b=new Button{Text=t,BackColor=primary?mint:slate,ForeColor=primary?ink:Color.White,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};
 b.SetBounds(x,y,w,44);b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=primary?Color.FromArgb(207,194,255):Color.FromArgb(60,63,90);b.Region=new Region(round(b.ClientRectangle,12));Controls.Add(b);
 b.Click+=(o,e)=>{try{fn();}catch(Exception ex){status.Text=ex.Message;}};return b;}
 static bool valid(string path){
 if(!File.Exists(path)||!path.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))return false;
 string root=Path.GetDirectoryName(path);
 return Directory.Exists(Path.Combine(root,"game"))&&Directory.Exists(Path.Combine(root,"renpy"))&&File.Exists(Path.ChangeExtension(path,".py"));
 }
 void add(string path){
 if(!valid(path)||games.Contains(path,StringComparer.OrdinalIgnoreCase))return;
 games.Add(path);list.Items.Add(Path.GetFileName(Path.GetDirectoryName(path)));
 }
 void library(){
 loading=true;
 games.Clear();list.Items.Clear();
 foreach(string root in steamGames()){
 if(!Directory.Exists(Path.Combine(root,"renpy")))continue;
 try{foreach(var f in Directory.GetFiles(root,"*.exe"))add(f);}catch(IOException){}catch(UnauthorizedAccessException){}
 }
 if(File.Exists(H("Veri/oyunlar.txt")))foreach(var f in File.ReadAllLines(H("Veri/oyunlar.txt")))add(f);
 loading=false;
 }
 void choose(){
 using(var dlg=new OpenFileDialog{Filter="Ren'Py oyun dosyası|*.exe",InitialDirectory=steam}){
 if(dlg.ShowDialog()!=DialogResult.OK)return;
 if(!valid(dlg.FileName)){status.Text="Ren’Py oyun klasörü doğrulanamadı. Ana .exe dosyasını seç.";return;}
 add(dlg.FileName);File.WriteAllLines(H("Veri/oyunlar.txt"),games.ToArray());
 list.SelectedIndex=games.FindIndex(p=>p.Equals(dlg.FileName,StringComparison.OrdinalIgnoreCase));
 }}
 void select(){
 if(loading||busy||list.SelectedIndex<0)return;
 exe=games[list.SelectedIndex];
 string hash=BitConverter.ToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(exe.ToUpperInvariant()))).Replace("-","").Substring(0,20);
 folder=exe.Equals(original,StringComparison.OrdinalIgnoreCase)?H("Veri/NoMoreMoney"):H("Veri/Profiller\\"+hash);
 Directory.CreateDirectory(folder);title.Text=pretty(list.Text);meta=null;stats.Text="Taranıyor…";detail.Text=sub.Text=session.Text=count.Text=remaining.Text="";fill.Width=0;
 run("scan",null);
 }
 void enabled(){
 foreach(Control c in Controls)if(c is Button)c.Enabled=!busy;
 list.Enabled=!busy;pause.Enabled=working;
 bool available=meta!=null&&meta.lines>0&&String.IsNullOrEmpty(meta.lang);
 translate.Text=meta!=null&&meta.done>0?"Çeviriye devam et":"Çeviriyi başlat";translate.Enabled=sample.Enabled=!busy&&available&&meta.done<meta.total;
 review.Enabled=import.Enabled=!busy&&available;
 play.Enabled=!busy&&meta!=null&&(!String.IsNullOrEmpty(meta.lang)||(meta.done>0&&available));
 bool local=meta!=null&&!String.IsNullOrEmpty(meta.lang);
 translate.Visible=!local&&!working;pause.Visible=working;sample.Visible=review.Visible=import.Visible=!local;
 play.Left=local?291:719;play.BackColor=local?mint:slate;play.ForeColor=local?ink:Color.White;
 }
 void meter(int done,int total){fill.Width=total>0?(int)Math.Round(track.Width*Math.Min(1,done/(double)total)):0;}
 void refresh(){
 meta=js.Deserialize<Meta>(File.ReadAllText(P("oyun.json")));
 if(!String.IsNullOrEmpty(meta.lang)){
 sub.Text="REN’PY     /     YERLEŞİK TÜRKÇE";stats.Text="Türkçe hazır";count.Text="Yerleşik dil paketi";remaining.Text="Çevrimdışı";
 detail.Text=meta.nativeCount+" dil dosyası   •   Google çevirisi gerekmiyor";meter(1,1);
 }else{
 sub.Text="REN’PY     /     İNGİLİZCE → TÜRKÇE";
 numbers(meta.done,meta.total,meta.review);
  meter(meta.done,meta.total);
 }}
 void update(){
 if(!File.Exists(P("ilerleme.json")))return;
 try{
 var r=js.Deserialize<State>(File.ReadAllText(P("ilerleme.json")));
 status.Text=r.message;
 session.Text=working?String.Format("Bu işlem     {0:N0} / {1:N0}",r.done,r.total)+(r.eta>0?"      •      Yaklaşık "+Math.Ceiling(r.eta/60.0)+" dk kaldı":""):"Google bağlantısı";
 if(working&&r.total>0&&r.done<r.total&&meta!=null)numbers(Math.Min(meta.total,meta.done+r.translated),meta.total,r.review);
 }catch(IOException){}catch(ArgumentException){}
 }
 string secret(){
 var h=File.ReadAllText(H("Veri/opus.key")).Trim();byte[] bytes=new byte[h.Length/2];
 for(int i=0;i<bytes.Length;i++)bytes[i]=Convert.ToByte(h.Substring(i*2,2),16);
 return Encoding.Unicode.GetString(ProtectedData.Unprotect(bytes,null,DataProtectionScope.CurrentUser));
 }
 async void run(string mode,string file){
 if(busy||exe==null)return;
 bool online=mode=="all"||mode=="sample"||mode=="test";
 busy=true;working=online&&mode!="test";enabled();
 status.Text=online?"Google bağlantısı kuruluyor…":"Kaynaklar taranıyor…";session.Text="";
 try{
 string token=online?secret():null;
 if(online){File.Delete(P("opus.stop"));File.Delete(P("ilerleme.json"));timer.Start();}
 var args="\""+H(online?"Kaynak/otomatik.cjs":"Kaynak/game.cjs")+"\" \""+Path.Combine(Path.GetDirectoryName(exe),"game")+"\"";
 if(mode=="edit")args+=" --edit";
 if(online)args+=" "+mode;
 if(file!=null)args+=" --google \""+file+"\"";
 var pi=new ProcessStartInfo(H("Motor\\node.exe"),args){WorkingDirectory=folder,CreateNoWindow=true,UseShellExecute=false,RedirectStandardInput=online,RedirectStandardError=true,StandardErrorEncoding=Encoding.UTF8};
 using(var p=Process.Start(pi)){
 if(online){p.StandardInput.WriteLine(token);p.StandardInput.Close();}
 var err=await p.StandardError.ReadToEndAsync();await Task.Run(()=>p.WaitForExit());
 if(p.ExitCode!=0){
 File.WriteAllText(P("son-hata.txt"),err);
 if(mode=="edit"){status.Text="Kaydedilemedi. Etiketleri, satır sonlarını ve sözlüğü kontrol et.";return;}
 if(!online)meta=null;
 status.Text="İşlem durdu. Oyun dosyalarını veya içe aktarılan çevirileri kontrol et.";
 if(online)update();return;
 }}
 refresh();
 if(mode=="edit"){status.Text="Düzenlemeler kaydedildi. Açık oyunu yeniden başlat.";return;}
 if(online){working=false;update();if(mode!="test")session.Text="Son işlem     "+js.Deserialize<State>(File.ReadAllText(P("ilerleme.json"))).done+" metin";}
 else status.Text=meta.nativeCount>0?"Türkçe oyna ile oyunun kendi çevirisini açabilirsin.":meta.lines==0?"Bu sürüm yalnızca okunabilir .rpy kaynakları veya hazır Türkçe dil paketi olan oyunları destekler.":"Başlatınca eksik metinler Google’a gider. Oyun dosyaları değişmez.";
 }catch(Exception ex){status.Text=ex.Message;}
 finally{busy=working=false;timer.Stop();enabled();}
 }
 void stop(){if(!working)return;File.WriteAllText(P("opus.stop"),"pause");pause.Enabled=false;status.Text="Mevcut paket tamamlanıyor…";}
 void launch(){
 var pi=new ProcessStartInfo(exe){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(exe)};
 if(!String.IsNullOrEmpty(meta.lang))pi.EnvironmentVariables["RENPY_LANGUAGE"]=meta.lang;
 else{pi.EnvironmentVariables["RENPY_SEARCHPATH"]=P("OpusV2");pi.EnvironmentVariables["OPUS_TEST_DIR"]=folder;}
 Process.Start(pi);status.Text="Başlatma isteği gönderildi.";
 }
 Label count,remaining;
 static string pretty(string s){return s=="StepsOfDebauchery"?"Steps of Debauchery":s;}
 void numbers(int n,int total,int inspect){
 stats.Text=total>0?String.Format("%{0:0.0}",100.0*n/total):"—";
 count.Text=String.Format("{0:N0} / {1:N0} metin",n,total);
 remaining.Text=String.Format("{0:N0} kaldı",Math.Max(0,total-n));
 detail.Text=total==0?"Okunabilir diyalog bulunamadı":String.Format("{0:N0} metin inceleme bekliyor   ·   {1:N0} kaynak dosyası",inspect,meta.sources)+(meta.unsupported>0?"   ·   "+meta.unsupported+" okunamadı":"");
 meter(n,total);
 }
 static System.Drawing.Drawing2D.GraphicsPath round(Rectangle r,int radius){
 var p=new System.Drawing.Drawing2D.GraphicsPath();int d=radius*2;
 p.AddArc(r.Left,r.Top,d,d,180,90);p.AddArc(r.Right-d,r.Top,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.Left,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;
 }
 static void card(Graphics g,Color c,int x,int y,int w,int h){
 using(var b=new SolidBrush(c))using(var p=round(new Rectangle(x,y,w,h),16))g.FillPath(b,p);
 }
 protected override void OnPaint(PaintEventArgs e){
 base.OnPaint(e);var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 card(g,Color.FromArgb(28,30,46),14,14,246,587);
 card(g,Color.FromArgb(32,34,52),289,145,657,212);
 using(var b=new SolidBrush(mint)){g.FillEllipse(b,36,50,23,23);g.FillEllipse(b,47,40,31,32);g.FillEllipse(b,65,52,20,21);g.FillRectangle(b,47,57,29,16);}
 using(var pen=new Pen(ink,2)){g.DrawLine(pen,55,56,55,60);g.DrawLine(pen,66,56,66,60);g.DrawArc(pen,57,60,7,5,0,180);}
 }
 Opus(){
 Text="Puffy 1.3   •   Oyun çevirisi";ClientSize=new Size(976,620);BackColor=ink;ForeColor=Color.White;DoubleBuffered=true;
 Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;
 L("Puffy",93,34,106,48,20,Color.White,true);
 L("1.3",199,49,48,26,10,mint,true);
 L("OYUNLARIM",35,107,205,25,9,dim,true);
 list.SetBounds(27,142,220,299);list.BorderStyle=BorderStyle.None;list.Font=new Font("Segoe UI",10);list.BackColor=Color.FromArgb(28,30,46);list.ForeColor=Color.White;list.DrawMode=DrawMode.OwnerDrawFixed;list.ItemHeight=53;
 list.DrawItem+=(o,e)=>{if(e.Index<0)return;var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;bool selected=list.SelectedIndex==e.Index;
 using(var brush=new SolidBrush(list.BackColor))g.FillRectangle(brush,e.Bounds);
 if(selected)card(g,Color.FromArgb(64,56,95),0,e.Bounds.Y+1,218,50);
 using(var brush=new SolidBrush(selected?mint:dim))g.FillEllipse(brush,12,e.Bounds.Y+23,8,8);
 TextRenderer.DrawText(g,pretty(list.Items[e.Index].ToString()),list.Font,new Rectangle(31,e.Bounds.Y,183,53),Color.White,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);};
 list.SelectedIndexChanged+=(o,e)=>select();Controls.Add(list);
 B("+   Oyun ekle",30,470,214,choose);B("Bağlantıyı test et",30,527,214,()=>run("test",null));
 sub=L("REN’PY",293,33,440,24,10,mint,true);title=L("Oyun ekleyerek başla",289,65,650,63,24,Color.White,true);
 L("ÇEVİRİ DURUMU",315,166,310,22,9,dim,true);
 stats=L("",311,196,200,58,25,mint,true);count=L("",505,211,261,33,13,Color.White,true);remaining=L("",754,211,168,33,12,dim);remaining.TextAlign=ContentAlignment.TopRight;
 track=new Panel{BackColor=Color.FromArgb(67,67,89)};track.SetBounds(316,263,602,11);Controls.Add(track);
 fill=new Panel{BackColor=mint};fill.SetBounds(0,0,0,11);track.Controls.Add(fill);
 detail=L("",314,292,604,25,10,dim);session=L("",314,319,604,27,10,mint);
 translate=B("Çeviriyi başlat",291,380,222,()=>run("all",null),true);
 pause=B("Duraklat",291,380,222,stop,true);
 sample=B("10 satır dene",526,380,180,()=>run("sample",null));
 play=B("Türkçe oyna   ›",719,380,225,launch);
 status=L("Steam oyunlarını otomatik bulurum. Diğer oyunlar için Oyun ekle’ye tıkla.",293,445,652,67,11,dim);
 B("Steam’i tara",292,527,185,rescan);review=B("Düzenle ve sözlük",491,527,222,editor);
 import=B("Çeviri içe aktar",727,527,216,()=>{using(var d=new OpenFileDialog{Filter="Çeviri dosyası|*.opustr;*.json"})if(d.ShowDialog()==DialogResult.OK)run("import",d.FileName);});
 timer.Tick+=(o,e)=>update();FormClosing+=(o,e)=>{if(busy){e.Cancel=true;stop();}};
 library();enabled();Shown+=(o,e)=>{if(games.Count>0)list.SelectedIndex=0;};
 }
 [STAThread]static void Main(string[] args){
 Directory.SetCurrentDirectory(home);Application.EnableVisualStyles();bool first;
 using(var m=new System.Threading.Mutex(true,"Local\\PuffyTranslate1",out first)){
 if(!first){MessageBox.Show("Puffy zaten açık.");return;}
 using(var f=new Opus()){
 if(args.Length>0&&args[0]=="check"){f.CreateControl();Environment.ExitCode=f.secret().Length==44?0:1;return;}
 Application.Run(f);}}}
}

