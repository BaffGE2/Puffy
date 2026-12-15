using System;
using System.Text;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Windows.Forms;
using System.Text.RegularExpressions;
partial class Opus {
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
 if(!Regex.IsMatch(address,@"^https://script\.google\.com/macros/s/[a-zA-Z0-9_-]+/exec$")||!Regex.IsMatch(key,@"^[a-zA-Z0-9+/]{43}=$")){state.Text=T("Adres veya anahtar geçersiz.");return;}
 var cipher=ProtectedData.Protect(Encoding.Unicode.GetBytes(key),null,DataProtectionScope.CurrentUser);
 var a=H("Veri/opus.key");var b=H("Veri/google.txt");Directory.CreateDirectory(H("Veri"));
 var previous=File.Exists(a)?File.ReadAllBytes(a):null;
 File.WriteAllText(a+".new",BitConverter.ToString(cipher).Replace("-",""));
 File.WriteAllText(b+".new",address);
 if(File.Exists(a))File.Replace(a+".new",a,null);else File.Move(a+".new",a);
 try{if(File.Exists(b))File.Replace(b+".new",b,null);else File.Move(b+".new",b);}
 catch{if(previous!=null)File.WriteAllBytes(a,previous);else File.Delete(a);throw;}
 token.Clear();f.DialogResult=DialogResult.OK;
 }catch(Exception ex){state.Text=ex.Message;}
 };
 if(f.ShowDialog(this)==DialogResult.OK){if(exe!=null)run("test",null);else status.Text=T("Oyun ekleyerek başla");}
 }}
 void restore(){
 try{
 var dir=P("Yedekler");
 if(!Directory.Exists(dir)){status.Text=T("Yedek bulunamadı.");return;}
 var files=Directory.GetFiles(dir,"*.json").Where(x=>Regex.IsMatch(Path.GetFileName(x),@"^\d{13}-[0-9a-f]{64}\.json$")).OrderByDescending(x=>x).ToList();
 if(files.Count==0){status.Text=T("Yedek bulunamadı.");return;}
 using(var f=new Form{Text=T("Yedeği geri yükle")+"  /  "+title.Text,Font=Font,BackColor=ink,ForeColor=Color.White,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(510,380)}){
 var label=new Label{Text=T("Mevcut profil yedeklenir ve seçilen kayıt geri yüklenir.")};label.SetBounds(20,15,470,55);
 var options=new ListBox{BackColor=slate,ForeColor=Color.White};options.SetBounds(20,72,470,235);
 foreach(var file in files)options.Items.Add(File.GetLastWriteTime(file).ToString("dd.MM.yyyy   HH:mm:ss")+"     •     "+(new FileInfo(file).Length/1024)+" KB");
 var ok=new Button{Text=T("Yedeği geri yükle"),DialogResult=DialogResult.OK,Enabled=false,BackColor=mint,ForeColor=ink};ok.SetBounds(245,315,245,42);
 options.SelectedIndexChanged+=(o,e)=>ok.Enabled=options.SelectedIndex>=0;
 f.Controls.AddRange(new Control[]{label,options,ok});
 if(f.ShowDialog(this)==DialogResult.OK&&options.SelectedIndex>=0)run("restore",Path.GetFileName(files[options.SelectedIndex]));
 }
 }catch(Exception ex){status.Text=ex.Message;}
 }
}
