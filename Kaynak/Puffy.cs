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

[assembly:System.Reflection.AssemblyTitle("Puffy")]
[assembly:System.Reflection.AssemblyProduct("Puffy")]
[assembly:System.Reflection.AssemblyDescription("Ren'Py translation editor")]
[assembly:System.Reflection.AssemblyVersion(Surum.Assembly)]
partial class Opus : Form {
 static readonly string home=AppDomain.CurrentDomain.BaseDirectory;
 static string H(string f){return Path.Combine(home,f);}
 static Color ink=Color.FromArgb(13,18,28), slate=Color.FromArgb(37,49,67), mint=Color.FromArgb(95,232,201), dim=Color.FromArgb(170,188,211);
 static string steam=@"C:\Program Files (x86)\Steam\steamapps\common";
 static string original=Path.Combine(steam,"No More Money","NoMoreMoney.exe");
 string exe,folder;
 string P(string f){return Path.Combine(folder,f);}
 class Meta {public bool disabled{get;set;} public int imported{get;set;} public int warnings{get;set;}  public int review{get;set;} public string lang{get;set;} public int nativeCount{get;set;} public int sources{get;set;} public int unsupported{get;set;} public int lines{get;set;} public int total{get;set;} public int done{get;set;} }
 class ResultRow {public bool native{get;set;} public string lang{get;set;}public int done{get;set;}public int total{get;set;}public int review{get;set;}public int translated{get;set;}}
 class State {public string batch{get;set;}public string state{get;set;}public int position{get;set;}public int size{get;set;}public ResultRow[] results{get;set;} public int translated{get;set;} public int review{get;set;}public string message{get;set;} public int done{get;set;} public int total{get;set;} public int eta{get;set;}}
 Meta meta;
 JavaScriptSerializer js=new JavaScriptSerializer{MaxJsonLength=134217728};
 Timer timer=new Timer{Interval=600};
 bool busy,working,loading;
 ListBox list=new ListBox();
 List<string> games=new List<string>();
 Label title,sub,stats,detail,status,session;
 Panel fill,track;
 Button translate,pause,play,review,more;
 ComboBox targetBox=new ComboBox();
 string[] targets={"tr","de","fr","ru","en"};
 string target{get{
  var available=isDemo?demoCodes:targets;
  int index=targetBox.SelectedIndex;
  return index>=0&&index<available.Length?available[index]:"tr";
 }}
 static int readTarget(string file,string[] codes){
  int choice=-1;
  try{if(File.Exists(H(file)))choice=Array.IndexOf(codes,File.ReadAllText(H(file)).Trim());}
  catch(IOException){}catch(UnauthorizedAccessException){}
  if(choice<0)choice=Array.IndexOf(codes,lang==2?"de":lang==4?"ru":lang==3?"fr":"tr");
  return Math.Max(0,choice);
 }
 void chooseTarget(){
  if(busy||loading)return;
  try{writeAtomic(H(isDemo?"Veri/demo-target.txt":"Veri/game-target.txt"),target);}
  catch(IOException){}catch(UnauthorizedAccessException){}
  select();
 }
 static readonly string[] targetNames={"Türkçe","Deutsch","Français","Русский","English"};
 ComboBox languages=new ComboBox();
 void language(){
 Text="Puffy "+Surum.Title+"   •   "+T("Oyun çevirisi");
 foreach(Control c in Controls)if(c.Tag is string)c.Text=T((string)c.Tag);
 enabled();
 session.Text="";
 if(meta!=null){title.Text=pretty(list.Text);renderMeta();}
 else title.Text=T("Oyun ekleyerek başla");
 resetNotice();
 }
 bool updateReady;
 async Task checkUpdate(){
 if(busy)return;
 busy=true;enabled();workingNow(F("Güncellemeler denetleniyor…","Checking for updates…","Suche nach Updates…","Recherche de mises à jour…","Поиск обновлений…"));
 var unavailable=F("Güncellemeler denetlenemedi. GitHub CLI ve bağlantıyı kontrol et.","Cannot check updates. Check GitHub CLI and the connection.","GitHub CLI und Internetverbindung prüfen.","Vérifiez GitHub CLI et la connexion.","Проверьте GitHub CLI и сеть.");
 try{
 var name=await Task.Run(()=>{
 var pi=new ProcessStartInfo(H("Motor\\node.exe"),"\""+H("Kaynak/surum.cjs")+"\" "+Surum.No){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true};
 using(var proc=Process.Start(pi)){var result=proc.StandardOutput.ReadToEnd().Trim();proc.WaitForExit();return proc.ExitCode==0?result:"";}
 });
 if(name=="current"){ok(F("En son sürümü kullanıyorsun.","You’re up to date.","Puffy ist aktuell.","Puffy est à jour.","Обновлений нет."));return;}
 if(!System.Text.RegularExpressions.Regex.IsMatch(name,@"^Puffy-Kurulum-\d+\.\d+\.\d+\.exe$")){fail(unavailable);return;}
 updateReady=true;ok(T("Güncelleme hazır")+"  ·  "+settingsButton.Text+" → "+T("Güncelleme hazır"));
 }catch(Exception){fail(unavailable);}
 finally{busy=false;enabled();}
 }
 void batchOptions(){
 using(var w=new Form{Text=F("Çok dilli çeviri","Multi-language translation","Mehrsprachige Übersetzung","Traduction multilingue","Перевод на несколько языков"),StartPosition=FormStartPosition.CenterParent,FormBorderStyle=FormBorderStyle.FixedDialog,MinimizeBox=false,MaximizeBox=false,BackColor=ink,ForeColor=Color.White,ClientSize=new Size(520,345),Font=Font}){
 var label=new Label{Text=F("Dilleri seç. Eksik metinler sırayla Google’a gönderilir. Kota dolarsa işlem durur. Aynı dilleri seçerek devam edebilirsin.","Select languages. Missing lines go to Google in order. Select again to resume after quota limits.","Sprachen wählen. Fehlende Texte gehen an Google. Nach einem Limit erneut auswählen.","Choisis les langues. Les lignes manquantes sont envoyées à Google. Resélectionne pour reprendre.","Выберите языки. Строки без перевода будут отправлены в Google. Чтобы продолжить, выберите те же языки.")};
 label.SetBounds(22,17,470,75);w.Controls.Add(label);
 var choices=new CheckedListBox{BackColor=slate,ForeColor=Color.White,CheckOnClick=true,BorderStyle=BorderStyle.None,Font=new Font("Segoe UI",12)};
 for(int i=0;i<4;i++)choices.Items.Add(targetBox.Items[i],targets[i]==target);
 choices.SetBounds(22,97,475,125);w.Controls.Add(choices);
 var sample=new CheckBox{Text=F("Dil başına en fazla 10 yeni satır","Up to 10 new lines per language","Bis zu 10 neue Zeilen pro Sprache","10 nouvelles lignes maximum par langue","До 10 новых строк на язык"),Checked=true};sample.SetBounds(22,224,475,30);w.Controls.Add(sample);
 var start=new Button{Text=T("Çeviriyi başlat"),ForeColor=ink,BackColor=mint,FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.OK};
 start.SetBounds(254,276,242,43);w.Controls.Add(start);
 start.Enabled=choices.CheckedItems.Count>0;choices.ItemCheck+=(s,e)=>start.Enabled=choices.CheckedItems.Count+(e.NewValue==CheckState.Checked?1:-1)>0;
 if(w.ShowDialog(this)==DialogResult.OK){
 var codes=String.Join(",",choices.CheckedIndices.Cast<int>().Select(i=>targets[i]));
 run(sample.Checked?"batchSample":"batch",codes);
 }
 }}
 async void assist(bool ai,bool scan=false,bool lite=false){
 if(busy)return;
 busy=true;enabled();workingNow(ai?"Puffy AI …":"Puffy Archive …");
 string result="";
 try{
 var pi=new ProcessStartInfo(H("Motor/node.exe"),"\""+H(scan?"Kaynak/karakter.cjs":ai?"Kaynak/hibrit.cjs":"Kaynak/arsiv.cjs")+"\""){WorkingDirectory=folder,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,StandardOutputEncoding=Encoding.UTF8};
 pi.EnvironmentVariables["PUFFY_TARGET"]=target;
 if(lite)pi.EnvironmentVariables["PUFFY_LITE"]="1";
 result=await Task.Run(()=>{using(var proc=Process.Start(pi)){var msg=proc.StandardOutput.ReadToEnd().Trim();proc.WaitForExit();if(proc.ExitCode!=0)throw new Exception(msg);return msg;}});
 }catch(Exception ex){fail(ex.Message);return;}finally{busy=false;enabled();}
 if(scan){ok(F("Hitap ve anlam taraması tamamlandı.","Tone scan complete.","Prüfung abgeschlossen.","Analyse terminée.","Проверка завершена."));openEditor(false,false,true);return;}
 if(ai){if(result!="0"){ok("Puffy AI  +"+result);openEditor(false,true);}else ok(F("Bu turda yeni öneri yok. Hitap ve anlam taramasına bakabilirsin.","No new suggestions. Try the tone scan.","Keine neuen Vorschläge. Anrede prüfen.","Aucune nouvelle suggestion. Vérifier le registre.","Новых предложений нет. Проверьте формы обращения."));}
 else if(Path.GetFileName(result)==result&&result.EndsWith(".puffypack")&&File.Exists(P(result)))run("import",P(result));
 else fail(unknownResult());
 }
 void togglePatch(){
 if(busy||meta==null)return;
 if(!meta.disabled&&MessageBox.Show(this,F("Önce oyunu kapat. Bu dilin çevirisi kaldırılsın mı? Metinler ve düzeltmeler saklanır.","Close the game first. Remove the translation and keep saved edits?","Spiel schließen. Übersetzung entfernen und Änderungen behalten?","Ferme le jeu. Retirer la traduction en gardant les corrections ?","Закройте игру. Удалить перевод, сохранив правки?"),"Puffy",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 run(meta.disabled?"enable":"disable",null);
 }
 string disabledText(){return F("Çeviri kaldırıldı. Yeniden uygulamak için Araçlar menüsünü kullan.","Translation removed. Reapply it under Tools.","Übersetzung entfernt. Unter Werkzeuge wieder aktivieren.","Traduction retirée. Réactive-la dans le menu Outils.","Перевод удалён. Включите его в меню инструментов.");}
 Label L(string t,int x,int y,int w,int h,float size,Color color,bool bold=false){
 var l=new Label{Text=T(t),Tag=t,ForeColor=color,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),AutoEllipsis=true};
 l.BackColor=Color.Transparent;l.SetBounds(x,y,w,h);Controls.Add(l);return l;}
 Button B(string t,int x,int y,int w,Action fn,bool primary=false,string icon=""){
 var b=new ActionButton{symbol=icon,Text=T(t),Tag=t,BackColor=primary?mint:slate,ForeColor=primary?ink:Color.White,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};
 b.SetBounds(x,y,w,44);b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=primary?Color.FromArgb(140,244,220):Color.FromArgb(53,70,94);b.Region=new Region(round(b.ClientRectangle,12));Controls.Add(b);
 b.Click+=(o,e)=>{try{fn();}catch(Exception ex){fail(ex.Message);}};return b;}
 static bool valid(string path){
 if(!File.Exists(path)||!path.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))return false;
 string root=Path.GetDirectoryName(path);
 return Directory.Exists(Path.Combine(root,"game"))&&Directory.Exists(Path.Combine(root,"renpy"))&&File.Exists(Path.ChangeExtension(path,".py"));
 }
 void add(string path){
 if(games.Contains(path,StringComparer.OrdinalIgnoreCase))return;
 games.Add(path);list.Items.Add(path==demoFile?"Demo · Son Vapur":Path.GetFileName(Path.GetDirectoryName(path)));
 }
 static List<string> library(){
 var found=new List<string>();
 foreach(string root in steamGames()){
 if(!Directory.Exists(Path.Combine(root,"renpy")))continue;
 try{found.AddRange(Directory.GetFiles(root,"*.exe"));}catch(IOException){}catch(UnauthorizedAccessException){}
 }
 if(File.Exists(H("Veri/oyunlar.txt")))found.AddRange(File.ReadAllLines(H("Veri/oyunlar.txt")));
 return found.Distinct(StringComparer.OrdinalIgnoreCase).Where(valid).ToList();
 }
 void choose(){
 using(var dlg=new OpenFileDialog{Filter=T("Oyun dosyası")+"|*.exe",InitialDirectory=steam}){
 if(dlg.ShowDialog()!=DialogResult.OK)return;
 if(!valid(dlg.FileName)){fail(T("Ren’Py oyun klasörü doğrulanamadı. Ana .exe dosyasını seç."));return;}
 add(dlg.FileName);File.WriteAllLines(H("Veri/oyunlar.txt"),games.Where(x=>x!=demoFile).ToArray());
 int index=games.FindIndex(p=>p.Equals(dlg.FileName,StringComparison.OrdinalIgnoreCase));
 scanNotice=F("Oyun listeye eklendi.","Game added.","Spiel hinzugefügt.","Jeu ajouté.","Игра добавлена.");
 if(index==list.SelectedIndex)select();else list.SelectedIndex=index;
 }}
 void select(){
 if(loading||busy||list.SelectedIndex<0)return;
 try{
 activeLaunch++;
 bool wasDemo=isDemo;
 exe=games[list.SelectedIndex];
 loading=true;
 try{
 if(isDemo&&!wasDemo){
 priorTarget=targetBox.SelectedIndex;targetBox.Items.Clear();targetBox.Items.AddRange(demoCodes.Select(code=>targetNames[Array.IndexOf(targets,code)]).ToArray());
 targetBox.SelectedIndex=demoTarget;
 }
 if(wasDemo&&!isDemo){targetBox.Items.Clear();targetBox.Items.AddRange(targetNames);targetBox.SelectedIndex=priorTarget;}
 if(isDemo)demoTarget=targetBox.SelectedIndex;
 }finally{loading=false;}
 string hash=BitConverter.ToString(SHA256.Create().ComputeHash(Encoding.UTF8.GetBytes(exe.ToUpperInvariant()))).Replace("-","").Substring(0,20);
 folder=isDemo?H("Veri/Demo/LastFerry"):exe.Equals(original,StringComparison.OrdinalIgnoreCase)?H("Veri/NoMoreMoney"):H("Veri/Profiller\\"+hash);
 if(target!="tr")folder=Path.Combine(folder,"Diller",target);
 Directory.CreateDirectory(folder);title.Text=pretty(list.Text);meta=null;stats.Text="…";detail.Text=sub.Text=session.Text=count.Text=remaining.Text="";meter(0,0);
 run("scan",null);
 }catch(Exception ex){meta=null;enabled();fail(ex.Message);}
 finally{scanNotice=scanError=null;}
 }
 bool availableForTranslation(){return target!="en"&&meta!=null&&meta.lines>0&&String.IsNullOrEmpty(meta.lang);}
 void enabled(){
 foreach(Control c in Controls)if(c is Button)c.Enabled=!busy;
 list.Enabled=!busy;pause.Enabled=working;
 bool available=availableForTranslation();
 translate.Text=available&&meta.done==meta.total?T("Tamamlandı"):meta!=null&&meta.done>0?T("Çeviriye devam et"):T("Çeviriyi başlat");translate.Enabled=!busy&&available&&meta.done<meta.total;
 quality.Enabled=!busy&&available;quality.Visible=target!="en"&&available;
 translate.BackColor=available&&meta.done==meta.total?slate:mint;
 targetBox.Enabled=!busy;
 play.Text=target=="tr"?T("Türkçe oyna   ›"):targetBox.Text+"   ›";
 languages.Enabled=!busy;more.Enabled=!busy;review.Enabled=!busy&&available;
 play.Enabled=!busy&&meta!=null&&(target=="en"||!String.IsNullOrEmpty(meta.lang)||(meta.done>0&&available));
 bool local=meta!=null&&!String.IsNullOrEmpty(meta.lang);
 translate.Visible=target!="en"&&!local&&!working;pause.Visible=working;review.Visible=target!="en"&&!local;
 if(isDemo){
 play.Text=F("Önizleme   ›","Preview   ›","Vorschau   ›","Aperçu   ›","Просмотр   ›");
 play.Enabled=!busy&&available;
 if(available&&meta.done<meta.total)translate.Text=F("Demo çevirisi","Translate demo","Demo übersetzen","Traduire la démo","Перевести демо");
 }
 if(available&&meta.disabled&&!isDemo){play.Text="English";play.Enabled=!busy;}
 play.Text=play.Text.TrimEnd('›',' ');
 setIcon(translate,available&&meta.done==meta.total?"check":"translate");
 viewState();
 bool ready=target=="en"||local||available&&(meta.total==meta.done||meta.disabled);
 play.FlatAppearance.MouseOverBackColor=ready?Color.FromArgb(140,244,220):Color.FromArgb(53,70,94);
 play.BackColor=ready?mint:slate;play.ForeColor=ready?ink:Color.White;
 translate.FlatAppearance.MouseOverBackColor=Color.FromArgb(140,244,220);
 }
 void meter(int done,int total){moveMeter(total>0?Math.Max(0,Math.Min(1f,(float)done/total)):0);}
 string summary(){if(meta!=null&&meta.disabled)return disabledText();if(isDemo)return demoStatus();if(target=="en")return "English • "+new[]{"Orijinal oyun dili","Original game language","Originalsprache","Langue originale","Язык оригинала"}[lang];
 if(target!="tr"&&meta.lines>0&&meta.done==meta.total)return targetBox.Text+" • "+T("Tamamlandı");if(meta.lines>0&&meta.done==meta.total)return T("Çeviri hazır. Oyunu Türkçe başlatabilirsin.");
  if(meta.lines>0&&!connected())return settingsButton.Text+" → "+T("Google ayarları");
 return meta.nativeCount>0?targetBox.Text+" • "+F("Oyunun kendi dil paketini kullanabilirsin.","Use the game's built-in translation.","Du kannst das Sprachpaket des Spiels verwenden.","Le jeu fournit cette traduction.","В игре уже есть перевод на этом языке."):meta.lines==0?F("Bu dil için yerleşik paket veya okunabilir .rpy metni bulunamadı.","No matching language pack or readable .rpy text was found.","Kein passendes Sprachpaket und kein lesbarer .rpy-Text gefunden.","Aucun pack correspondant ni texte .rpy lisible.","Нет подходящего языкового пакета или доступного текста .rpy."):T("Başlatınca eksik metinler Google’a gider. Oyun dosyaları değişmez.");}
 void refresh(){
 meta=js.Deserialize<Meta>(File.ReadAllText(P("oyun.json")));renderMeta();}
 void renderMeta(){
 if(!String.IsNullOrEmpty(meta.lang)){
 sub.Text="REN’PY     /     "+targetBox.Text;stats.Text=target.ToUpperInvariant();count.Text=T("Yerleşik dil paketi");remaining.Text=T("Çevrimdışı");
 detail.Text="";meter(1,1);
 }else{
 if(target=="en"){sub.Text="REN’PY     /     EN";stats.Text="EN";count.Text="English";remaining.Text="";detail.Text=summary();meter(1,1);return;}
 sub.Text="REN’PY     /     EN → "+target.ToUpperInvariant();
 numbers(meta.done,meta.total,meta.review);
  meter(meta.done,meta.total);
 }}
 bool polling;
 async Task update(){
  if(polling||!busy||!working)return;
  polling=true;var file=P("ilerleme.json");int operation=activeLaunch;
  try{
   var r=await Task.Run(()=>new JavaScriptSerializer().Deserialize<State>(File.ReadAllText(file)));
   if(operation!=activeLaunch||!working||!busy||r==null||r.state!="running"||String.IsNullOrEmpty(r.message))return;
   if(!String.IsNullOrEmpty(r.batch)){
    session.Text=r.batch+"    "+r.position+"/"+r.size;
    if(r.total>0){meter(r.done,r.total);stats.Text=String.Format("{0:0}%",100.0*r.done/r.total);count.Text=r.batch+"    "+r.done+" / "+r.total;remaining.Text=r.position+" / "+r.size;detail.Text=T("Çeviri devam ediyor");}
   }else{
    session.Text=r.total>0?r.done+" / "+r.total+(r.eta>0?"    ·    "+String.Format(T("Yaklaşık {0} dk"),Math.Ceiling(r.eta/60.0)):""):"";
    if(r.total>0&&r.done<r.total&&meta!=null)numbers(Math.Min(meta.total,meta.done+r.translated),meta.total,r.review);
   }
   if(!pause.Enabled||level==Result.Error)return;
   if(r.eta>0&&r.message.StartsWith("Google kotası"))notify(Result.Warning,T("Kota sınırı. Yeniden deneme bekleniyor."),false);
   else workingNow(message(r.message));
  }catch(IOException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}catch(InvalidOperationException){}
  finally{polling=false;}
 }
 string secret(){
 var h=File.ReadAllText(H("Veri/opus.key")).Trim();byte[] bytes=new byte[h.Length/2];
 for(int i=0;i<bytes.Length;i++)bytes[i]=Convert.ToByte(h.Substring(i*2,2),16);
 return Encoding.Unicode.GetString(ProtectedData.Unprotect(bytes,null,DataProtectionScope.CurrentUser));
 }
 string scanNotice,scanError;
 async void run(string mode,string file){
 string scanMessage=scanNotice,scanFailure=scanError;
 if(busy||exe==null)return;
 activeLaunch++;
 bool batch=mode=="batch"||mode=="batchSample";
 bool mock=isDemo&&mode=="all";
 bool online=!mock&&(batch||mode=="all"||mode=="sample"||mode=="test");
 if(isDemo&&online)return;
 busy=true;working=mock||online&&mode!="test";enabled();
 workingNow(online?T("Google bağlantısı kuruluyor…"):mock?T("Çeviri devam ediyor"):mode=="scan"?T("Kaynaklar taranıyor…"):F("Lütfen bekle…","Please wait…","Bitte warten…","Patientez…","Подождите…"));session.Text="";
 try{
 if(online&&!connected()){warn(settingsButton.Text+" → "+T("Google ayarları"));return;}
 string token=online?secret():null;
 if(online||mock){File.Delete(P("opus.stop"));File.Delete(P("ilerleme.json"));timer.Start();}
 var args="\""+H(batch?"Kaynak/sira.cjs":online?"Kaynak/otomatik.cjs":"Kaynak/game.cjs")+"\" \""+Path.Combine(Path.GetDirectoryName(exe),"game")+"\"";
 if(isDemo&&(mode=="scan"||mock))args="\""+H("Kaynak/demo.cjs")+"\" "+(mock?"translate":"scan");
 if(mode=="disable"||mode=="enable")args+=" --"+mode;
 if(mode=="backup")args+=" --backup";
 if(mode=="edit")args+=" --edit";
 if(batch)args+=" "+file+(mode=="batchSample"?" sample":" all");
 else if(online)args+=" "+mode;
 if(mode=="restore")args+=" --restore "+file;
 else if(!batch&&file!=null)args+=" --google \""+file+"\"";
 var pi=new ProcessStartInfo(H("Motor\\node.exe"),args){WorkingDirectory=folder,CreateNoWindow=true,UseShellExecute=false,RedirectStandardInput=online,RedirectStandardError=true,StandardErrorEncoding=Encoding.UTF8};
 pi.EnvironmentVariables["PUFFY_TARGET"]=target;
 pi.EnvironmentVariables["PUFFY_NMM"]=exe.Equals(original,StringComparison.OrdinalIgnoreCase)?"1":"0";
 using(var p=Process.Start(pi)){
 if(online){p.StandardInput.WriteLine(token);p.StandardInput.Close();}
 var err=await p.StandardError.ReadToEndAsync();await Task.Run(()=>p.WaitForExit());
 if(p.ExitCode!=0){
 File.WriteAllText(P("son-hata.txt"),err);
 if(online){working=false;if(meta!=null)renderMeta();finishTranslation(mode,finalState(),false);return;}
 if(mode=="disable"||mode=="enable"){fail(F("Çeviri dosyası doğrulanamadı. Profilini kontrol et.","Check the translation file in the profile.","Übersetzungsdatei prüfen.","Vérifie le fichier de traduction.","Проверьте файл перевода."));return;}
 if(mode=="edit"){fail(T("Kaydedilemedi. Etiketleri, satır sonlarını ve sözlüğü kontrol et."));return;}
 if(mode=="import"&&Path.GetExtension(file).Equals(".puffypack",StringComparison.OrdinalIgnoreCase)){fail(F("Paketi, oyun sürümünü ve hedef dili kontrol et.","Check pack, game version and target language.","Paket, Version und Zielsprache prüfen.","Vérifie le pack, la version et la langue.","Проверьте пакет, версию игры и язык перевода."));return;}
 if(mode=="restore"){fail(T("Yedek doğrulanamadı."));return;}
 if(mode=="scan")meta=null;
 fail(T("İşlem durdu. Oyun dosyalarını veya içe aktarılan çevirileri kontrol et."));
 return;
 }}

 if(mode=="backup"){
  if(!Directory.Exists(P("Yedekler"))||!Directory.EnumerateFiles(P("Yedekler"),"*.json").Any()){fail(T("Yedek bulunamadı."));return;}
  ok(F("Yedek kaydedildi.","Backup saved.","Sicherung gespeichert.","Sauvegarde créée.","Резервная копия создана."));
  try{Process.Start(P("Yedekler"));}catch(Exception){warn(F("Yedek kaydedildi. Klasör açılamadı.","Backup saved. Unable to open folder.","Sicherung gespeichert. Ordner nicht geöffnet.","Sauvegarde créée. Dossier inaccessible.","Копия создана. Не удалось открыть папку."));}return;
 }
 working=false;session.Text="";
 refresh();
 if(mode=="edit"){
  if(meta.lines==0||!File.Exists(P("duzen.json"))||!File.Exists(P("taslak.json")))throw new InvalidDataException(unknownResult());
  if(File.Exists(P(DraftName)))File.Delete(P(DraftName));
  File.Delete(P("taslak.json"));
 }
 if(online||mock){finishTranslation(mode,finalState(),true);return;}
 if(mode=="disable"){if(meta.disabled)ok(disabledText());else fail(unknownResult());return;}
 if(mode=="enable"){if(!meta.disabled)ok(F("Çeviri yeniden uygulandı.","Translation reapplied.","Übersetzung aktiviert.","Traduction réactivée.","Перевод включён."));else fail(unknownResult());return;}
 if(mode=="import"){
  if(Path.GetExtension(file).Equals(".puffypack",StringComparison.OrdinalIgnoreCase)){
   if(meta.imported==0)warn(F("Yeni metin eklenmedi. Mevcut çeviriler korundu.","No new lines. Existing translations kept.","Keine neuen Zeilen. Übersetzungen beibehalten.","Aucun ajout. Traductions conservées.","Новых строк нет. Переводы сохранены."));
   else ok(meta.imported+" · "+F("yeni çeviri eklendi.","new translations added.","neue Übersetzungen.","traductions ajoutées.","добавлено новых переводов."));
  }else ok(F("İçe aktarma tamamlandı.","Import finished.","Import beendet.","Import terminé.","Импорт завершён."));
  return;
 }
 if(mode=="edit"){ok(isDemo?F("Düzenlemeler kaydedildi. Önizlemede görebilirsin.","Changes saved. Open Preview.","Gespeichert. Vorschau öffnen.","Modifications enregistrées. Ouvrez l’aperçu.","Изменения сохранены. Откройте просмотр."):T("Düzenlemeler kaydedildi. Açık oyunu yeniden başlat."));return;}
 if(mode=="restore"){ok(F("Yedek geri yüklendi.","Backup restored.","Sicherung wiederhergestellt.","Sauvegarde restaurée.","Копия восстановлена."));return;}
 if(mode=="scan"&&scanFailure!=null)fail(scanFailure);
 else if(target!="en"&&meta.lines==0&&String.IsNullOrEmpty(meta.lang))warn(summary());
 else if(mode=="scan"&&scanMessage!=null)ok(scanMessage);
 else resetNotice();
 }catch(Exception ex){fail(ex.Message);}
 finally{busy=working=false;timer.Stop();session.Text="";enabled();}
 }
 void stop(){
 if(!working)return;
 try{File.WriteAllText(P("opus.stop"),"pause");pause.Enabled=false;workingNow(T("Mevcut paket tamamlanıyor…"));}
 catch(Exception ex){fail(ex.Message);}
 }
 int activeLaunch;
 static int markerState(string content,string token,string languageCode){
  if(content=="PUFFY2 "+token+" "+languageCode+" matched")return 2;
  if(content=="PUFFY2 "+token+" "+languageCode+" loaded")return 1;
  return 0;
 }
 async void trackLaunch(int launchNumber,string token,string profile,string code){
  var path=Path.Combine(profile,"durum.txt");
  int last=0;
  for(int n=0;n<120;n++){
   await Task.Delay(1000);
   if(IsDisposed||Disposing||activeLaunch!=launchNumber||busy||folder!=profile||target!=code)return;
   int result=0;
   try{var info=new FileInfo(path);if(info.Exists&&info.Length<256)result=markerState(File.ReadAllText(path),token,code);}
   catch(IOException){}catch(UnauthorizedAccessException){}
   if(result==2){ok(F("Ren’Py bir metni çeviriyle eşleştirdi. Oyundaki görünümü kontrol et.","Ren’Py matched a translation. Check it in the game.","Übersetzung zugeordnet. Im Spiel prüfen.","Traduction trouvée. Vérifie-la dans le jeu.","Ren’Py нашёл перевод. Проверьте, как он выглядит в игре."));return;}
   if(result==1&&last==0){
    last=1;workingNow(F("Çeviri yüklendi. İlk metin eşleşmesi bekleniyor.","Translation loaded. Waiting for a matching line.","Übersetzung geladen. Warte auf eine passende Zeile.","Traduction chargée. En attente d’une réplique.","Перевод загружен. Ожидание первой подходящей реплики."));
   }
  }
  warn(last==0?F("Çevirinin yüklendiği doğrulanamadı.","Could not confirm loading.","Laden nicht bestätigt.","Chargement non confirmé.","Не удалось подтвердить загрузку перевода."):F("Çeviri yüklendi. Henüz eşleşen satır görülmedi.","Loaded, no line matched yet.","Geladen, keine Zeile erkannt.","Traduction chargée, aucune correspondance.","Перевод загружен. Совпадений пока нет."));
 }
 class PatchState{public string path{get;set;}public string sha256{get;set;}public int version{get;set;}public bool disabled{get;set;}}
 void verifyPatch(){
  const string rel="OpusV2/opus_episode_tr.rpy";
  string manifest=P("puffy-manifest.json");
  try{
   foreach(var file in new[]{manifest,P("OpusV2"),P(rel)})if((File.GetAttributes(file)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException();
   if(new FileInfo(manifest).Length>4096)throw new InvalidDataException();
   var state=js.Deserialize<PatchState>(File.ReadAllText(manifest));
   if(state==null||state.version!=1||state.path!=rel||state.disabled)throw new InvalidDataException();
   using(var file=File.OpenRead(P(rel)))using(var sha=SHA256.Create()){
    string actual=BitConverter.ToString(sha.ComputeHash(file)).Replace("-","").ToLowerInvariant();
    if(actual!=state.sha256)throw new InvalidDataException();
   }
  }catch(Exception){throw new InvalidDataException(F("Çeviri dosyası doğrulanamadı. Oyunu tekrar tara.","Could not verify the translation. Rescan the game.","Übersetzung nicht bestätigt. Erneut scannen.","Traduction non vérifiée. Relancez l’analyse.","Не удалось проверить перевод. Повторите поиск."));}
 }
 ProcessStartInfo gameStart(out string token){
 var pi=new ProcessStartInfo(exe){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(exe)};
 token=null;
 foreach(var key in new[]{"PUFFY_SESSION","OPUS_TEST_DIR","RENPY_LANGUAGE","RENPY_SEARCHPATH"})pi.EnvironmentVariables.Remove(key);
 if(target=="en"||meta.disabled)return pi;
 if(!String.IsNullOrEmpty(meta.lang))pi.EnvironmentVariables["RENPY_LANGUAGE"]=meta.lang;
 else{
  if(!File.Exists(P("OpusV2/opus_episode_tr.rpy")))throw new IOException(F("Çeviri dosyası eksik. Oyunu tekrar tara.","Rescan the game to rebuild the translation.","Übersetzungsdatei fehlt. Bitte erneut scannen.","Relance l’analyse du jeu.","Повторите сканирование игры."));
  verifyPatch();
  pi.EnvironmentVariables["RENPY_SEARCHPATH"]=P("OpusV2");pi.EnvironmentVariables["OPUS_TEST_DIR"]=folder;
  token=Guid.NewGuid().ToString("N");pi.EnvironmentVariables["PUFFY_SESSION"]=token;
 }
 return pi;
 }
 void launch(){
 if(isDemo){previewDemo();return;}
 int launchNumber=++activeLaunch;
 string token;
 var pi=gameStart(out token);
 using(var started=Process.Start(pi)){notify(Result.Info,T("Başlatma isteği gönderildi."));}
 if(token!=null)trackLaunch(launchNumber,token,folder,target);
 }
 Label count,remaining;
 static string pretty(string s){return s=="StepsOfDebauchery"?"Steps of Debauchery":s;}
 void numbers(int n,int total,int inspect){
 stats.Text=total>0&&n==total?(lang==0?"%100":"100%"):total>0?String.Format(lang==0?"%{0:0.0}":"{0:0.0}%",100.0*n/total):"—";
 count.Text=String.Format(T("{0:N0} / {1:N0} metin"),n,total);
 remaining.Text=String.Format(T("{0:N0} kaldı"),Math.Max(0,total-n));
 detail.Text=total==0?T("Okunabilir diyalog bulunamadı"):String.Format(T("{0:N0} inceleme bekliyor"),inspect)+"    ·    "+String.Format(T("{0} kalite uyarısı"),meta.warnings);
 meter(n,total);
 }
 static System.Drawing.Drawing2D.GraphicsPath round(Rectangle r,int radius){
 var p=new System.Drawing.Drawing2D.GraphicsPath();int d=radius*2;
 p.AddArc(r.Left,r.Top,d,d,180,90);p.AddArc(r.Right-d,r.Top,d,d,270,90);p.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);p.AddArc(r.Left,r.Bottom-d,d,d,90,90);p.CloseFigure();return p;
 }
 static void card(Graphics g,Color c,int x,int y,int w,int h){
 using(var b=new SolidBrush(c))using(var p=round(new Rectangle(x,y,w,h),16))g.FillPath(b,p);
 }
 Button quality;
 float progress;
 static void styleSelector(ComboBox c){
 c.FlatStyle=FlatStyle.Flat;c.BackColor=slate;c.ForeColor=Color.White;
 c.DrawMode=DrawMode.OwnerDrawFixed;c.ItemHeight=26;
 c.DrawItem+=(s,e)=>{if(e.Index<0||e.Index>=c.Items.Count)return;
 using(var br=new SolidBrush((e.State&DrawItemState.Selected)!=0?Color.FromArgb(35,80,82):slate))e.Graphics.FillRectangle(br,e.Bounds);
 TextRenderer.DrawText(e.Graphics,c.Items[e.Index].ToString(),c.Font,new Rectangle(e.Bounds.X+7,e.Bounds.Y,e.Bounds.Width-8,e.Bounds.Height),Color.White,TextFormatFlags.VerticalCenter|TextFormatFlags.Left);};
 }
 protected override void OnPaint(PaintEventArgs e){
 base.OnPaint(e);var g=e.Graphics;g.TranslateTransform(offsetX,offsetY);g.ScaleTransform(zoom,zoom);g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 card(g,Color.FromArgb(20,28,42),14,14,246,587);
 card(g,panelColor,289,117,657,194);
 card(g,noticeBack(),289,388,657,88);
 using(var pen=new Pen(Color.FromArgb(46,61,81),1)){
  g.DrawLine(pen,34,89,238,89);g.DrawLine(pen,34,482,238,482);
  g.DrawLine(pen,501,183,501,224);g.DrawLine(pen,759,183,759,224);
 }
 using(var trackPen=new Pen(Color.FromArgb(48,66,88),5))g.DrawEllipse(trackPen,316,181,44,44);
 if(shownProgress==1)glyph(g,"check",326,191,24,mint);
 if(shownProgress>0)using(var arc=new Pen(mint,5)){arc.StartCap=arc.EndCap=System.Drawing.Drawing2D.LineCap.Round;g.DrawArc(arc,316,181,44,44,-90,360*shownProgress);}
 glyph(g,symbol(level),306,418,26,accent(level));
 glyph(g,"globe",34,499,17,dim);
 glyph(g,"translate",738,24,17,dim);
 paintPuffy(g);
 }
 Opus(){
 Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 ClientSize=new Size(976,620);BackColor=ink;ForeColor=Color.White;DoubleBuffered=true;
 Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.Sizable;ResizeRedraw=true;
 L("Puffy",93,31,102,48,20,Color.White,true);
 L(Surum.No,184,46,66,26,9,mint,true);
 L("OYUNLARIM",35,104,210,25,9,dim,true);
 list.SetBounds(27,137,220,207);list.BorderStyle=BorderStyle.None;list.Font=new Font("Segoe UI",10);list.BackColor=Color.FromArgb(20,28,42);list.ForeColor=Color.White;list.DrawMode=DrawMode.OwnerDrawFixed;list.ItemHeight=49;
 list.DrawItem+=(o,e)=>{if(e.Index<0||e.Index>=list.Items.Count)return;var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;bool selected=list.SelectedIndex==e.Index;
 using(var brush=new SolidBrush(list.BackColor))g.FillRectangle(brush,e.Bounds);
 if(selected)card(g,activeColor,0,e.Bounds.Y+1,list.ClientSize.Width-2,list.ItemHeight-3);
 glyph(g,e.Index==0?"book":"game",10*zoom,e.Bounds.Y+15*zoom,18*zoom,selected?mint:dim);
 TextRenderer.DrawText(g,pretty(list.Items[e.Index].ToString()),list.Font,new Rectangle((int)(36*zoom),e.Bounds.Y,list.ClientSize.Width-(int)(38*zoom),list.ItemHeight),selected?mint:Color.White,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);
 if((e.State&DrawItemState.Focus)!=0&&list.Focused)e.DrawFocusRectangle();};
 list.SelectedIndexChanged+=(o,e)=>select();Controls.Add(list);
 B("Oyun ekle",30,361,214,choose,false,"add");
 B("Steam’i tara",30,417,214,()=>rescan(true),false,"scan");
 viewCaption=L("",57,497,188,25,10,dim,true);viewCaption.Tag=null;
 sub=L("REN’PY",292,24,430,24,10,mint,true);sub.Tag=null;
 title=L("Oyun ekleyerek başla",288,49,437,59,22,Color.White,true);title.Tag=null;title.UseMnemonic=false;
 L("ÇEVİRİ DURUMU",312,135,341,25,10,dim,true);
 quality=B("Kalite kontrolü",710,128,210,()=>openEditor(true),false,"quality");
 quality.Height=37;quality.ForeColor=mint;
 stats=L("",375,184,121,44,18,mint,true);count=L("",510,188,237,35,12,Color.White,true);count.TextAlign=ContentAlignment.MiddleCenter;
 remaining=L("",770,188,155,35,12,dim);remaining.TextAlign=ContentAlignment.MiddleRight;
 track=new Panel{BackColor=Color.FromArgb(48,66,88)};track.SetBounds(314,245,607,6);Controls.Add(track);
 fill=new Panel{BackColor=mint};fill.SetBounds(0,0,0,6);track.Controls.Add(fill);
 detail=L("",311,267,607,28,10,dim);session=L("",682,267,240,28,10,mint);session.TextAlign=ContentAlignment.TopRight;
 session.TextChanged+=(o,e)=>{session.Visible=session.Text.Length>0;detail.Width=(int)((session.Visible?366:607)*zoom);};
 session.Visible=false;
 translate=B("Çeviriyi başlat",289,329,222,()=>run("all",null),true,"translate");
 pause=B("Duraklat",289,329,222,stop,true,"pause");
 review=B("Düzenle ve sözlük",519,329,211,editor,false,"edit");
 play=B("Türkçe oyna   ›",738,329,208,launch,false,"play");
 noticeSetup();createViews();
 var destLabel=L("",761,22,182,27,10,dim,true);
 styleSelector(targetBox);styleSelector(languages);
 targetBox.DropDownStyle=ComboBoxStyle.DropDownList;targetBox.SetBounds(738,54,208,36);
 targetBox.Items.AddRange(targetNames);
 targetBox.SelectedIndex=readTarget("Veri/game-target.txt",targets);Controls.Add(targetBox);
 targetBox.SelectedIndexChanged+=(o,e)=>chooseTarget();
 Action labelTarget=()=>{destLabel.Text=new[]{"Oyun dili","Game language","Spielsprache","Langue du jeu","Язык игры"}[lang];targetBox.AccessibleName=destLabel.Text;languages.AccessibleName=viewCaption.Text;};
 Shown+=(o,e)=>labelTarget();destLabel.Tag=null;labelTarget();
 languages.DropDownStyle=ComboBoxStyle.DropDownList;languages.SetBounds(30,535,214,36);
 languages.Items.AddRange(new[]{"Türkçe","English","Deutsch","Français","Русский"});
 languages.SelectedIndex=lang;Controls.Add(languages);
 languages.SelectedIndexChanged+=(o,e)=>{
  if(loading||languages.SelectedIndex<0||languages.SelectedIndex==lang)return;
  lang=languages.SelectedIndex;language();labelTarget();
  try{Directory.CreateDirectory(H("Veri"));writeAtomic(H("Veri/ui.txt"),lang.ToString());}
  catch(Exception){warn(F("Dil tercihi kaydedilemedi.","Language preference not saved.","Sprachauswahl nicht gespeichert.","Langue non enregistrée.","Язык не сохранён."));}
 };
 timer.Tick+=async(o,e)=>await update();FormClosing+=(o,e)=>{if(busy){e.Cancel=true;stop();}};
 FormClosed+=(o,e)=>timer.Dispose();
 initEffects();initDisplay();language();Shown+=(o,e)=>rescan();
 }
 [STAThread]static void Main(string[] args){
 Directory.SetCurrentDirectory(home);Application.EnableVisualStyles();bool first;lang=readLanguage();
 if(args.Length==1&&args[0]=="--test-report"){Environment.ExitCode=feedbackTest();return;}
 using(var m=new System.Threading.Mutex(true,"Local\\PuffyTranslate1",out first)){
 if(!first){MessageBox.Show(T("Puffy zaten açık."));return;}
 using(var f=new Opus()){
 if(args.Length>0&&args[0]=="check"){f.CreateControl();Environment.ExitCode=f.secret().Length==44?0:1;return;}
 Application.Run(f);}}}
}