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
 if(File.Exists(dlg.FileName)){warn(F("Yeni bir dosya adı seç.","Choose a new file name.","Neuen Namen wählen.","Choisis un nouveau nom.","Выберите другое имя файла."));return;}
 busy=true;enabled();workingNow(F("Test paketi oluşturuluyor…","Creating test pack…","Testpaket wird erstellt…","Création du paquet…","Создаётся пакет…"));
 try{
 var pi=new System.Diagnostics.ProcessStartInfo(H("Motor\\node.exe"),"\""+H("Kaynak/paylas.cjs")+"\" \""+dlg.FileName+"\""){WorkingDirectory=folder,CreateNoWindow=true,UseShellExecute=false,RedirectStandardOutput=true,RedirectStandardError=true};
 pi.EnvironmentVariables["PUFFY_TARGET"]=target;
 using(var process=System.Diagnostics.Process.Start(pi)){
 var err=process.StandardError.ReadToEndAsync();
 var result=await process.StandardOutput.ReadToEndAsync();await err;
 await System.Threading.Tasks.Task.Run(()=>process.WaitForExit());
 int n;if(process.ExitCode!=0||!int.TryParse(result.Trim(),out n))throw new InvalidDataException();
 ok(n+" · "+F("çeviri kaydedildi. Yalnızca paylaşma iznin olan içerikleri gönder.","translations saved. Share only authorized content.","Übersetzungen gespeichert. Nur mit Erlaubnis teilen.","traductions enregistrées. Partage uniquement les contenus autorisés.","переводов сохранено. Делись только с разрешения."));
 }
 }catch(Exception){fail(F("Paket oluşturulamadı. Klasörü ve çevirileri kontrol et.","Could not create pack.","Paket konnte nicht erstellt werden.","Création impossible.","Не удалось создать пакет."));}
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
 const int MaxReportChars=131072;
 static string reportFilter(){return F("Puffy raporu","Puffy report","Puffy-Bericht","Rapport Puffy","Отчёт Puffy")+" (*.txt, *.puffyreport)|*.txt;*.puffyreport";}
 static string readFeedbackFile(string filename){
  if(new FileInfo(filename).Length>524288)throw new InvalidDataException();
  return File.ReadAllText(filename,new UTF8Encoding(false,true));
 }
 static string cleanReport(string raw){
  if(String.IsNullOrWhiteSpace(raw)||raw.Length>MaxReportChars+128)throw new InvalidDataException();
  var data=raw.Trim().TrimStart('\uFEFF').Trim();
  if(data.StartsWith("~~~")||data.StartsWith(new String((char)96,3))){
   int at=data.IndexOf('\n');
   string fence=data.Substring(0,3);
   if(at<3||!data.EndsWith(fence)||at+4>data.Length)throw new InvalidDataException();
   data=data.Substring(at+1,data.Length-at-4).Trim();
  }
  if(data.Length>MaxReportChars||!data.StartsWith("{")||!data.EndsWith("}"))throw new InvalidDataException();
  return data;
 }
 static string invalidReport(){return F("Rapor okunamadı. Metnin tamamını, seçili oyunu ve hedef dili kontrol et.","Check the full report, game and target language.","Vollständigen Bericht, Spiel und Zielsprache prüfen.","Vérifie le rapport complet, le jeu et la langue.","Проверьте текст отчёта, выбранную игру и язык перевода.");}
 static string copyLabel(){return F("Metni kopyala","Copy text","Text kopieren","Copier le texte","Копировать текст");}
 static string copiedLabel(){return F("Rapor kopyalandı. Mesaja yapıştırabilirsin.","Report copied. Paste it into a message.","Bericht kopiert. In eine Nachricht einfügen.","Rapport copié. Colle-le dans un message.","Отчёт скопирован. Вставьте его в сообщение.");}
 static Action<string> putReport=(data)=>Clipboard.SetText(data,TextDataFormat.UnicodeText);
 static Func<string> getReport=()=>Clipboard.GetText(TextDataFormat.UnicodeText);
 void copySavedReport(){
  using(var dialog=new OpenFileDialog{Filter=reportFilter()}){
   if(dialog.ShowDialog(this)!=DialogResult.OK)return;
   try{
    var parsed=parseFeedback(readFeedbackFile(dialog.FileName),null,null);
    var text=packFeedback(parsed);
    if(MessageBox.Show(this,parsed.game+"  /  "+parsed.language.ToUpperInvariant()+"\n"+parsed.scene+"\n\n"+F("Rapor metni, çeviri, not ve öneri panoya kopyalansın mı?","Copy report text, translation, note and suggestion?","Bericht mit Übersetzung und Notizen kopieren?","Copier le rapport avec traduction et notes ?","Скопировать текст отчёта, перевод, комментарий и предложение?"),"Puffy",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;
    putReport(text);ok(copiedLabel());
   }catch(System.Runtime.InteropServices.ExternalException){fail(clipboardError());}
    catch(Exception){fail(invalidReport());}
  }
 }
 static string clipboardError(){return F("Panoya erişemedim. TXT dosyasını kullanabilirsin.","Clipboard unavailable. Use a TXT file.","Zwischenablage nicht verfügbar. TXT-Datei verwenden.","Presse-papiers indisponible. Utilise un fichier TXT.","Буфер обмена недоступен. Используйте файл TXT.");}
 static Feedback parseFeedback(string data,string game,string language){
 data=cleanReport(data);
 var f=new JavaScriptSerializer{MaxJsonLength=131072,RecursionLimit=6}.Deserialize<Feedback>(data);
 if(f==null||f.format!="puffy-feedback-1"||String.IsNullOrWhiteSpace(f.game)||f.game.Length>260||f.game.IndexOfAny(Path.GetInvalidFileNameChars())>=0||
 (game!=null&&!String.Equals(f.game,game,StringComparison.OrdinalIgnoreCase))||
 !new[]{"tr","de","fr","ru"}.Contains(f.language)||(language!=null&&f.language!=language)||f.id==null||
 !System.Text.RegularExpressions.Regex.IsMatch(f.id,@"\A[a-f0-9]{16}\z")||f.source==null||f.translation==null||
 f.scene==null||f.scene.Length>500||f.note==null||f.suggestion==null||f.note.Length>1500||f.suggestion.Length>12000||
 !new[]{"meaning","tone","missing","format","other","fluency"}.Contains(f.category))throw new InvalidDataException();
 return f;
 }
 static bool canSuggest(Feedback f,string actual,string existing){
 return f.id!="0000000000000000"&&!String.IsNullOrWhiteSpace(f.suggestion)&&actual==f.translation&&String.IsNullOrWhiteSpace(existing);
 }
 static Action<Form,string> displayReport=(owner,message)=>MessageBox.Show(owner,message,"Puffy");
 static int feedbackTest(){
 if(markerState("PUFFY2 id ru loaded","id","ru")!=1||markerState("PUFFY2 id ru matched","id","ru")!=2||markerState("PUFFY2 old ru matched","id","ru")!=0||markerState("PUFFY2 id de matched","id","ru")!=0)return 8;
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
 var file=Path.Combine(Path.GetTempPath(),"Puffy-"+Guid.NewGuid().ToString("N")+".txt");
 try{
 f.id="1234567890abcdef";f.language="ru";f.category="fluency";f.translation="Привет, [player]!";
 f.note="Неправильное обращение.\nТест ё, ş, ı и 🛳.";f.suggestion="Здравствуй, [player]!";
 string test=packFeedback(f);
 foreach(var bom in new[]{true,false}){
 File.WriteAllText(file,test,new UTF8Encoding(bom));
 var loaded=parseFeedback(readFeedbackFile(file),"example","ru");
 if(loaded.note!=f.note||loaded.suggestion!=f.suggestion||loaded.category!="fluency")return 4;
 }
 if(parseFeedback("~~~json\n"+test+"\n~~~","Example","ru").translation!=f.translation)return 5;
 foreach(string bad in new[]{test.Replace("fluency","invalid"),test.Substring(0,test.Length-2),"plain text",test.Replace("Example","../Example")}){
 try{parseFeedback(bad,null,null);return 6;}catch(Exception){}
 }
 }finally{if(File.Exists(file))File.Delete(file);}
 using(var ui=new Opus()){ui.CreateControl();if(!ui.targets.Contains(ui.target))return 3;}
 return 0;
 }
 static string categoryLabel(string code){
 switch(code){
 case "fluency":return F("Anlatım bozukluğu","Awkward wording","Unnatürliche Formulierung","Formulation maladroite","Неестественная фраза");
 case "meaning":return F("Anlam hatası","Meaning","Bedeutung","Sens","Смысл");
 case "tone":return F("Hitap ve üslup","Tone","Anrede und Ton","Registre","Стиль");
 case "missing":return F("Çevrilmemiş","Untranslated","Nicht übersetzt","Non traduit","Нет перевода");
 case "format":return F("Taşma veya biçim","Layout","Layout","Mise en page","Оформление");
 default:return F("Diğer","Other","Sonstiges","Autre","Другое");
 }}
 void feedback(Form owner,Row[] occurrences,string draft,bool fromPreview=false){
 using(var box=new Form{Text=F("Test raporu","Test report","Testbericht","Rapport de test","Отчёт")+"   ·   "+target.ToUpperInvariant(),ClientSize=new Size(640,560),FormBorderStyle=FormBorderStyle.FixedDialog,MaximizeBox=false,MinimizeBox=false,Font=Font,BackColor=ink,ForeColor=Color.White,StartPosition=FormStartPosition.CenterParent}){
 var codes=new[]{"meaning","tone","missing","format","other","fluency"};
 var kind=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
 kind.Items.AddRange(codes.Select(categoryLabel).ToArray());kind.SelectedIndex=String.IsNullOrEmpty(occurrences[0].tr)?2:fromPreview?5:0;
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
 if(!manual){
 Action display=()=>{var selected=occurrences[location.SelectedIndex];preview.Text=selected.src+Environment.NewLine+"→ "+selected.tr;};
 display();location.SelectedIndexChanged+=(sender,args)=>display();
 }
 else {preview.BackColor=Color.FromArgb(43,61,77);preview.Focus();}
 var suggestion=field(211,71,F("Öneri (isteğe bağlı)","Suggestion (optional)","Vorschlag (optional)","Suggestion (facultatif)","Предложение (необязательно)"));
 suggestion.MaxLength=12000;suggestion.Text=draft;
 if(fromPreview)location.SelectedIndexChanged+=(sender,args)=>{suggestion.Text="";};
 var note=field(318,65,F("Sahne veya hata notu","Scene or issue","Szene oder Fehler","Scène ou erreur","Описание проблемы"));note.MaxLength=1500;
 var hint=new Label{Text=F("Dosyaya yalnızca seçilen satır, sahne bilgisi, oyun, sürüm, dil ve yazdıkların eklenir. Otomatik gönderilmez.","Only this line, scene reference, game, version, language and your input are saved. Nothing is sent.","Nur diese Zeile, Szene, Spiel, Version, Sprache und Eingaben werden gespeichert. Kein Versand.","Seuls cette ligne, la scène, le jeu, la version, la langue et tes notes sont enregistrés. Aucun envoi.","Отчёт содержит реплику, перевод, сведения о сцене и игре, версию, язык и ваши замечания. Он не отправляется автоматически."),ForeColor=dim};
 hint.SetBounds(20,417,600,56);box.Controls.Add(hint);
 var save=new Button{Text=F("Raporu kaydet","Save report","Bericht speichern","Enregistrer","Сохранить отчёт"),BackColor=mint,ForeColor=ink,FlatStyle=FlatStyle.Flat};
 save.SetBounds(344,490,276,42);box.Controls.Add(save);
 var copy=new Button{Text=copyLabel(),BackColor=slate,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
 copy.SetBounds(20,490,280,42);box.Controls.Add(copy);
 decorate(copy,"copy");decorate(save,"save");
 var initialHint=hint.Text;Action reset=()=>{hint.ForeColor=dim;hint.Text=initialHint;};
 note.TextChanged+=(sender,args)=>reset();suggestion.TextChanged+=(sender,args)=>reset();kind.SelectedIndexChanged+=(sender,args)=>reset();location.SelectedIndexChanged+=(sender,args)=>reset();
 EventHandler export=(s,e)=>{
 try{
 var r=occurrences[location.SelectedIndex];
 if(manual&&String.IsNullOrWhiteSpace(preview.Text)){hint.Text=F("Görünmeyen metni yaz.","Enter the missing text.","Fehlenden Text eingeben.","Saisissez le texte.","Введите пропущенный текст.");hint.ForeColor=accent(Result.Warning);preview.Focus();return;}
 var data=packFeedback(new Feedback{format="puffy-feedback-1",version=Application.ProductVersion,game=Path.GetFileNameWithoutExtension(exe),language=target,id=r.id,source=manual?preview.Text.Trim():r.src,translation=r.tr,category=codes[kind.SelectedIndex],scene=location.Text,note=note.Text.Trim(),suggestion=suggestion.Text.Trim().Replace("\r\n","\n")});
 if(data.Length>MaxReportChars)throw new InvalidDataException();
 if(s==copy){try{putReport(data);hint.ForeColor=mint;hint.Text="✓ "+copiedLabel();}catch(System.Runtime.InteropServices.ExternalException){hint.ForeColor=accent(Result.Error);hint.Text="⚠ "+clipboardError();}return;}
 using(var dlg=new SaveFileDialog{Filter="UTF-8 (*.txt)|*.txt|Puffy (*.puffyreport)|*.puffyreport",FileName="Puffy-"+target+"-"+r.id+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss-fff"),AddExtension=true,OverwritePrompt=true}){
 if(dlg.ShowDialog(box)!=DialogResult.OK)return;
 var ext=Path.GetExtension(dlg.FileName).ToLowerInvariant();
 if(ext!=".txt"&&ext!=".puffyreport")throw new InvalidDataException();
 File.WriteAllText(dlg.FileName,data,new UTF8Encoding(ext==".txt"));
 hint.ForeColor=mint;hint.Text="✓ "+F("Rapor kaydedildi.","Report saved.","Bericht gespeichert.","Rapport enregistré.","Отчёт сохранён.");
 ok(hint.Text.Substring(2));
 }
 }catch(Exception ex){alert(box,ex.Message);}
 };
 save.Click+=export;copy.Click+=export;
 box.ShowDialog(owner);
 }}
}