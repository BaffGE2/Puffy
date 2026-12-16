using System;
using System.Text;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Text.RegularExpressions;
partial class Opus {

 float zoom=1;
 int offsetX,offsetY;
 static void fitWindow(Form form,Size size,Rectangle area){
 form.WindowState=FormWindowState.Normal;
 if(size.IsEmpty){form.WindowState=FormWindowState.Maximized;return;}
 form.Size=new Size(Math.Min(area.Width,size.Width),Math.Min(area.Height,size.Height));
 form.Location=new Point(area.Left+(area.Width-form.Width)/2,area.Top+(area.Height-form.Height)/2);
 }
 static void rememberWindow(Form form,string key){
 if(form.WindowState==FormWindowState.Minimized)return;
 try{
 Directory.CreateDirectory(H("Veri"));
 var size=form.WindowState==FormWindowState.Maximized?Size.Empty:form.Size;
 File.WriteAllText(H("Veri/window-"+key+".txt"),size.Width+" "+size.Height);
 }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 void setupWindow(Form form,string key,Size fallback){
 var area=form==this?Screen.PrimaryScreen.WorkingArea:Screen.FromControl(this).WorkingArea;
 form.StartPosition=FormStartPosition.Manual;
 var size=fallback;
 try{
 var fields=File.ReadAllText(H("Veri/window-"+key+".txt")).Split(' ');
 int w,h;
 if(fields.Length==2&&int.TryParse(fields[0],out w)&&int.TryParse(fields[1],out h)&&((w>=800&&h>=480)||(w==0&&h==0)))size=new Size(w,h);
 }catch(IOException){}catch(UnauthorizedAccessException){}
 fitWindow(form,size.IsEmpty?fallback:size,area);
 if(size.IsEmpty)form.WindowState=FormWindowState.Maximized;
 form.FormClosed+=(s,e)=>rememberWindow(form,key);
 }
 void initDisplay(){
 MinimumSize=Size;
 list.IntegralHeight=false;
 var layout=Controls.Cast<Control>().Select(c=>new{control=c,box=c.Bounds,font=c.Font}).ToArray();
 var scaled=new System.Collections.Generic.List<Font>();
 Action resize=()=>{
 if(WindowState==FormWindowState.Minimized)return;
 float factor=Math.Min(ClientSize.Width/976f,ClientSize.Height/620f);
 offsetX=(int)((ClientSize.Width-976*factor)/2);
 offsetY=(int)((ClientSize.Height-620*factor)/2);
 bool changed=factor!=zoom;
 zoom=factor;
 var old=scaled;
 if(changed)scaled=new System.Collections.Generic.List<Font>();
 // Font and item height updates can cause Windows to re-announce the current selection.
 bool previousLoading=loading;loading=true;
 SuspendLayout();
 try{
 foreach(var item in layout){
 var c=item.control;var r=item.box;
 if(changed){
 var font=new Font(item.font.FontFamily,item.font.Size*zoom,item.font.Style);
 scaled.Add(font);c.Font=font;
 }
 c.SetBounds(offsetX+(int)Math.Round(r.X*zoom),offsetY+(int)Math.Round(r.Y*zoom),(int)Math.Round(r.Width*zoom),(int)Math.Round(r.Height*zoom));
 if(c is Button)using(var path=round(c.ClientRectangle,(int)(12*zoom)))c.Region=new Region(path);
 }
 if(changed)foreach(var font in old)font.Dispose();
 list.ItemHeight=Math.Min(255,(int)(49*zoom));
 targetBox.ItemHeight=languages.ItemHeight=(int)(26*zoom);
 fill.Size=new Size((int)Math.Round(track.Width*shownProgress),track.Height);
 positionActions();
 detail.Width=(int)((session.Visible?366:607)*zoom);
 }finally{ResumeLayout(false);loading=previousLoading;}
 Invalidate(true);
 };
 ClientSizeChanged+=(s,e)=>resize();
 Disposed+=(s,e)=>{foreach(var font in scaled)font.Dispose();};
 setupWindow(this,"main",new Size(1440,900));resize();
 }
 bool connected(){return File.Exists(H("Veri/opus.key"))&&File.Exists(H("Veri/google.txt"));}
 void settings(){
 using(var f=new Form{Text=T("Google ayarları"),BackColor=ink,ForeColor=Color.White,Font=Font,StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,ClientSize=new Size(570,290)}){
 var label=new Label{Text=T("Apps Script adresi")};label.SetBounds(20,18,525,25);
 var url=new TextBox();url.SetBounds(20,46,530,32);
 var desc=new Label{Text=T("İmzalama anahtarı")};desc.SetBounds(20,88,525,25);
 var token=new TextBox{UseSystemPasswordChar=true};token.SetBounds(20,116,530,32);
 var state=new Label{Text=connected()?T("Kayıtlı bağlantı var. Değiştirmek için iki alanı da doldur."):T("Önce Google ayarlarını tamamla."),ForeColor=dim};state.SetBounds(20,160,530,54);
 var save=new Button{Text=T("Kaydet ve uygula"),BackColor=mint,ForeColor=ink,FlatStyle=FlatStyle.Flat};save.SetBounds(330,225,220,42);
 f.Controls.AddRange(new Control[]{label,url,desc,token,state,save});
 save.Click+=(o,e)=>{
 try{
 var address=url.Text.Trim();var key=token.Text.Trim();
 if(!Regex.IsMatch(address,@"^https://script\.google\.com/macros/s/[a-zA-Z0-9_-]+/exec$")||!Regex.IsMatch(key,@"^[a-zA-Z0-9+/]{43}=$")){state.ForeColor=accent(Result.Error);state.Text="⚠ "+T("Adres veya anahtar geçersiz.");return;}
 var cipher=ProtectedData.Protect(Encoding.Unicode.GetBytes(key),null,DataProtectionScope.CurrentUser);
 var a=H("Veri/opus.key");var b=H("Veri/google.txt");Directory.CreateDirectory(H("Veri"));
 var previous=File.Exists(a)?File.ReadAllBytes(a):null;
 File.WriteAllText(a+".new",BitConverter.ToString(cipher).Replace("-",""));
 File.WriteAllText(b+".new",address);
 if(File.Exists(a))File.Replace(a+".new",a,null);else File.Move(a+".new",a);
 try{if(File.Exists(b))File.Replace(b+".new",b,null);else File.Move(b+".new",b);}
 catch{if(previous!=null)File.WriteAllBytes(a,previous);else File.Delete(a);throw;}
 token.Clear();f.DialogResult=DialogResult.OK;
 }catch(Exception ex){state.ForeColor=accent(Result.Error);state.Text="⚠ "+ex.Message;}
 };
 if(f.ShowDialog(this)==DialogResult.OK){ok(F("Ayarlar kaydedildi.","Settings saved.","Einstellungen gespeichert.","Réglages enregistrés.","Настройки сохранены."));if(exe!=null)run("test",null);}
 }}
 void restore(){
 try{
 var dir=P("Yedekler");
 if(!Directory.Exists(dir)){warn(T("Yedek bulunamadı."));return;}
 var files=Directory.GetFiles(dir,"*.json").Where(x=>Regex.IsMatch(Path.GetFileName(x),@"^\d{13}-[0-9a-f]{64}\.json$")).OrderByDescending(x=>x).ToList();
 if(files.Count==0){warn(T("Yedek bulunamadı."));return;}
 using(var f=new Form{Text=T("Yedeği geri yükle")+"  /  "+title.Text,Font=Font,BackColor=ink,ForeColor=Color.White,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(510,380)}){
 var label=new Label{Text=T("Mevcut profil yedeklenir ve seçilen kayıt geri yüklenir.")};label.SetBounds(20,15,470,55);
 var options=new ListBox{BackColor=slate,ForeColor=Color.White};options.SetBounds(20,72,470,235);
 foreach(var file in files)options.Items.Add(File.GetLastWriteTime(file).ToString("dd.MM.yyyy   HH:mm:ss")+"     •     "+(new FileInfo(file).Length/1024)+" KB");
 var ok=new Button{Text=T("Yedeği geri yükle"),DialogResult=DialogResult.OK,Enabled=false,BackColor=mint,ForeColor=ink};ok.SetBounds(245,315,245,42);
 options.SelectedIndexChanged+=(o,e)=>ok.Enabled=options.SelectedIndex>=0;
 f.Controls.AddRange(new Control[]{label,options,ok});
 if(f.ShowDialog(this)==DialogResult.OK&&options.SelectedIndex>=0)run("restore",Path.GetFileName(files[options.SelectedIndex]));
 }
 }catch(Exception ex){fail(ex.Message);}
 }
}
