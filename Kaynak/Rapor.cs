using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Web.Script.Serialization;

partial class Opus {
 async void exportPack(){
 if(busy||meta==null||target=="en")return;
 using(var dlg=new SaveFileDialog{Filter="Puffy (*.puffypack)|*.puffypack",DefaultExt="puffypack",AddExtension=true,FileName="Puffy-"+Path.GetFileNameWithoutExtension(exe)+"-"+target+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")}){
 if(dlg.ShowDialog(this)!=DialogResult.OK)return;
 if(File.Exists(dlg.FileName)){status.Text=F("Yeni bir dosya adı seç.","Choose a new file name.","Neuen Namen wählen.","Choisis un nouveau nom.","Выбери новое имя.");return;}
 busy=true;enabled();
 try{
 var pi=new System.Diagnostics.ProcessStartInfo(H("Motor\\node.exe"),"\""+H("Kaynak/paylas.cjs")+"\" \""+dlg.FileName+"\""){WorkingDirectory=folder,CreateNoWindow=true,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
 pi.EnvironmentVariables["PUFFY_TARGET"]=target;
 using(var process=System.Diagnostics.Process.Start(pi)){
 var err=process.StandardError.ReadToEndAsync();
 var result=await process.StandardOutput.ReadToEndAsync();await err;
 await System.Threading.Tasks.Task.Run(()=>process.WaitForExit());
 int n;if(process.ExitCode!=0||!int.TryParse(result.Trim(),out n))throw new InvalidDataException();
 status.Text=n+" · "+F("çeviri kaydedildi. Yalnızca paylaşma iznin olan içerikleri gönder.","translations saved. Share only authorized content.","Übersetzungen gespeichert. Nur mit Erlaubnis teilen.","traductions enregistrées. Partage uniquement les contenus autorisés.","переводов сохранено. Делись только с разрешения.");
 }
 }catch(Exception){status.Text=F("Paket oluşturulamadı. Klasörü ve çevirileri kontrol et.","Could not create pack.","Paket konnte nicht erstellt werden.","Création impossible.","Не удалось создать пакет.");}
 finally{busy=false;enabled();}
 }}
 class Feedback {
 public string format{get;set;}
 public string version{get;set;}
 public string game{get;set;}
 public string language{get;set;}
 public string id{get;set;}
 public string source{get;set;}
 public string translation{get;set;}
 public string suggestion{get;set;}
 public string note{get;set;}
 public string category{get;set;}
 public string scene{get;set;}
 }
 static string F(string tr,string en,string de,string fr,string ru){return new[]{tr,en,de,fr,ru}[lang];}
 static string packFeedback(Feedback f){
 return new JavaScriptSerializer().Serialize(f);
 }
 static Feedback parseFeedback(string data,string game,string language){
 if(data.Length>131072)throw new InvalidDataException();
 var f=new JavaScriptSerializer{MaxJsonLength=131072,RecursionLimit=6}.Deserialize<Feedback>(data);
 if(f==null||f.format!="puffy-feedback-1"||f.game!=game||f.language!=language||f.id==null||
 !System.Text.RegularExpressions.Regex.IsMatch(f.id,@"\A[a-f0-9]{16}\z")||f.source==null||f.translation==null||
 f.scene==null||f.scene.Length>500||f.note==null||f.suggestion==null||f.note.Length>1500||f.suggestion.Length>12000||
 !new[]{"meaning","tone","missing","format","other"}.Contains(f.category))throw new InvalidDataException();
 return f;
 }
 static bool canSuggest(Feedback f,string actual,string existing){
 return f.id!="0000000000000000"&&!String.IsNullOrWhiteSpace(f.suggestion)&&actual==f.translation&&String.IsNullOrWhiteSpace(existing);
 }
 static int feedbackTest(){
 var f=new Feedback{format="puffy-feedback-1",version="2.3",game="Example",id="1234567890abcdef",source="Hello [player]",translation="Merhaba [player]",category="tone",language="tr",scene="intro.rpy 12",note="Öneri • Привет",suggestion="Selam [player]"};
 var raw=packFeedback(f);
 var next=parseFeedback(raw,"Example","tr");
 if(next.note!=f.note||next.source!=f.source||!canSuggest(next,f.translation,"")||canSuggest(next,"Farklı","")||canSuggest(next,f.translation,"Korunacak"))return 1;
 int rejected=0;
 foreach(var input in new[]{raw.Replace("Example","Other"),raw.Replace("\"tr\"","\"de\""),raw.Replace(f.id,"../test"),raw.Replace("tone","bad"),new string('x',135000)}){
 try{parseFeedback(input,"Example","tr");}catch(InvalidDataException){rejected++;}
 }
 f.id="0000000000000000";
 if(canSuggest(f,f.translation,"")||rejected!=5)return 2;
 using(var ui=new Opus()){ui.CreateControl();if(ui.target!="tr")return 3;}
 return 0;
 }
 static string categoryLabel(string code){
 switch(code){
 case "meaning":return F("Anlam hatası","Meaning","Bedeutung","Sens","Смысл");
 case "tone":return F("Hitap ve üslup","Tone","Anrede und Ton","Registre","Стиль");
 case "missing":return F("Çevrilmemiş","Untranslated","Nicht übersetzt","Non traduit","Нет перевода");
 case "format":return F("Taşma veya biçim","Layout","Layout","Mise en page","Оформление");
 default:return F("Diğer","Other","Sonstiges","Autre","Другое");
 }}
 void feedback(Form owner,Row[] occurrences,string draft){
 using(var box=new Form{Text=F("Test raporu","Test report","Testbericht","Rapport de test","Отчёт")+"   ·   "+target.ToUpperInvariant(),ClientSize=new Size(640,560),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,Font=Font,BackColor=ink,ForeColor=Color.White,StartPosition=FormStartPosition.CenterParent}){
 var codes=new[]{"meaning","tone","missing","format","other"};
 var kind=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
 kind.Items.AddRange(codes.Select(categoryLabel).ToArray());kind.SelectedIndex=String.IsNullOrEmpty(occurrences[0].tr)?2:0;
 kind.SetBounds(20,18,226,34);box.Controls.Add(kind);
 var location=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
 foreach(var x in occurrences)location.Items.Add(Path.GetFileName(x.file)+"  ·  "+x.line+"  ·  "+x.who);
 location.SelectedIndex=0;location.SetBounds(258,18,362,34);box.Controls.Add(location);
 Func<int,int,string,TextBox> field=(y,h,caption)=>{
 var l=new Label{Text=caption,ForeColor=mint};l.SetBounds(20,y,600,24);box.Controls.Add(l);
 var t=new TextBox{Multiline=true,ScrollBars=ScrollBars.Vertical,BackColor=slate,ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle};
 t.SetBounds(20,y+25,600,h);box.Controls.Add(t);return t;};
 var preview=field(60,110,F("Kaynak ve mevcut çeviri","Source and translation","Original und Übersetzung","Source et traduction","Оригинал и перевод"));
 bool manual=occurrences[0].id=="0000000000000000";
 preview.ReadOnly=!manual;preview.MaxLength=5000;
 if(!manual)preview.Text=occurrences[0].src+Environment.NewLine+"→ "+occurrences[0].tr;
 else {preview.BackColor=Color.FromArgb(43,61,77);preview.Focus();}
 var suggestion=field(211,71,F("Öneri (isteğe bağlı)","Suggestion (optional)","Vorschlag (optional)","Suggestion (facultatif)","Предложение (необязательно)"));
 suggestion.MaxLength=12000;suggestion.Text=draft;
 var note=field(318,65,F("Sahne veya hata notu","Scene or issue","Szene oder Fehler","Scène ou erreur","Сцена или ошибка"));note.MaxLength=1500;
 var hint=new Label{Text=F("Dosyaya yalnızca seçilen satır, sahne bilgisi, oyun, sürüm, dil ve yazdıkların eklenir. Otomatik gönderilmez.","Only this line, scene reference, game, version, language and your input are saved. Nothing is sent.","Nur diese Zeile, Szene, Spiel, Version, Sprache und Eingaben werden gespeichert. Kein Versand.","Seuls cette ligne, la scène, le jeu, la version, la langue et tes notes sont enregistrés. Aucun envoi.","Сохраняются только строка, сцена, игра, версия, язык и твои записи. Отправки нет."),ForeColor=dim};
 hint.SetBounds(20,417,600,56);box.Controls.Add(hint);
 var save=new Button{Text=F("Raporu kaydet","Save report","Bericht speichern","Enregistrer","Сохранить"),BackColor=mint,ForeColor=ink,FlatStyle=FlatStyle.Flat};
 save.SetBounds(397,494,223,42);box.Controls.Add(save);
 save.Click+=(s,e)=>{
 try{
 var r=occurrences[location.SelectedIndex];
 if(manual&&String.IsNullOrWhiteSpace(preview.Text)){preview.Focus();return;}
 var data=packFeedback(new Feedback{format="puffy-feedback-1",version=Application.ProductVersion,game=Path.GetFileNameWithoutExtension(exe),language=target,id=r.id,source=manual?preview.Text.Trim():r.src,translation=r.tr,category=codes[kind.SelectedIndex],scene=location.Text,note=note.Text.Trim(),suggestion=suggestion.Text.Trim().Replace("\r\n","\n")});
 if(data.Length>131072)throw new InvalidDataException();
 using(var dlg=new SaveFileDialog{Filter="Puffy (*.puffyreport)|*.puffyreport",FileName="Puffy-"+target+"-"+r.id+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"),DefaultExt="puffyreport",AddExtension=true}){
 if(dlg.ShowDialog(box)!=DialogResult.OK)return;
 File.WriteAllText(dlg.FileName,data,new UTF8Encoding(false));box.DialogResult=DialogResult.OK;
 }
 }catch(Exception ex){MessageBox.Show(box,ex.Message);}
 };
 box.ShowDialog(owner);
 }}
}