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
 Button translate,pause,play,review,more,updateLink;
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
 if(meta!=null){title.Text=pretty(list.Text);renderMeta();status.Text=summary();}
 else {title.Text=T("Oyun ekleyerek başla");status.Text=T("Steam oyunlarını otomatik bulurum. Diğer oyunlar için Oyun ekle’ye tıkla.");}
 }
 async Task checkUpdate(){
 try{
 var name=await Task.Run(()=>{
 var pi=new ProcessStartInfo(H("Motor\\node.exe"),"\""+H("Kaynak/surum.cjs")+"\" "+Surum.No){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true};
 using(var proc=Process.Start(pi)){return proc.StandardOutput.ReadToEnd().Trim();}
 });
 if(IsDisposed||!System.Text.RegularExpressions.Regex.IsMatch(name,@"^Puffy-Kurulum-\d+\.\d+\.\d+\.exe$"))return;
 updateLink.Visible=true;updateLink.Enabled=!busy;
 }catch(Exception ex){Debug.WriteLine(ex.Message);}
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
 busy=true;enabled();status.Text=ai?"Puffy AI …":"Puffy Archive …";
 string result="";
 try{
 var pi=new ProcessStartInfo(H("Motor/node.exe"),"\""+H(scan?"Kaynak/karakter.cjs":ai?"Kaynak/hibrit.cjs":"Kaynak/arsiv.cjs")+"\""){WorkingDirectory=folder,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,StandardOutputEncoding=Encoding.UTF8};
 pi.EnvironmentVariables["PUFFY_TARGET"]=target;
 if(lite)pi.EnvironmentVariables["PUFFY_LITE"]="1";
 result=await Task.Run(()=>{using(var proc=Process.Start(pi)){var msg=proc.StandardOutput.ReadToEnd().Trim();proc.WaitForExit();if(proc.ExitCode!=0)throw new Exception(msg);return msg;}});
 }catch(Exception ex){status.Text=ex.Message;return;}finally{busy=false;enabled();}
 if(scan){openEditor(false,false,true);return;}
 if(ai){status.Text="Puffy AI  +"+result;if(result!="0")openEditor(false,true);else status.Text=F("Bu turda yeni öneri yok. Hitap ve anlam taramasına bakabilirsin.","No new suggestions. Try the tone scan.","Keine neuen Vorschläge. Anrede prüfen.","Aucune nouvelle suggestion. Vérifier le registre.","Новых предложений нет. Проверьте формы обращения.");}
 else if(Path.GetFileName(result)==result&&result.EndsWith(".puffypack")&&File.Exists(P(result)))run("import",P(result));
 }
 void togglePatch(){
 if(busy||meta==null)return;
 if(!meta.disabled&&MessageBox.Show(this,F("Önce oyunu kapat. Bu dilin çevirisi kaldırılsın mı? Metinler ve düzeltmeler saklanır.","Close the game first. Remove the translation and keep saved edits?","Spiel schließen. Übersetzung entfernen und Änderungen behalten?","Ferme le jeu. Retirer la traduction en gardant les corrections ?","Закройте игру. Удалить перевод, сохранив правки?"),"Puffy",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
 run(meta.disabled?"enable":"disable",null);
 }
 string disabledText(){return F("Çeviri kaldırıldı. Yeniden uygulamak için Diğer işlemler menüsünü kullan.","Translation removed. Reapply it under More.","Übersetzung entfernt. Unter Mehr wieder aktivieren.","Traduction retirée. Réactive-la dans le menu Plus.","Перевод удалён. Включите его в меню действий.");}
 void menu(){
 var m=new ContextMenuStrip();
 m.Items.Add(F("Kayıtlı raporu kopyala","Copy saved report","Bericht kopieren","Copier un rapport","Скопировать сохранённый отчёт"),null,(o,e)=>copySavedReport());
 if(!isDemo&&exe!=null&&meta!=null&&meta.lines>0&&String.IsNullOrEmpty(meta.lang))m.Items.Add(F("Çok dilli çeviri","Multi-language translation","Mehrsprachige Übersetzung","Traduction multilingue","Перевод на несколько языков"),null,(o,e)=>batchOptions());

 var sizes=new ToolStripMenuItem(F("Pencere boyutu","Window size","Fenstergröße","Taille de fenêtre","Размер окна"));
 m.Items.Add(sizes);
 foreach(var pair in new[]{new Size(1024,700),new Size(1280,800),new Size(1440,900),new Size(1600,1000),new Size(1920,1080),Size.Empty}){
 var choice=pair;
 sizes.DropDownItems.Add(choice.IsEmpty?F("Ekranı kapla","Maximize","Maximieren","Agrandir","Развернуть"):choice.Width+" × "+choice.Height,null,(o,e)=>{
 fitWindow(this,choice,Screen.FromControl(this).WorkingArea);
 rememberWindow(this,"main");
 rememberWindow(this,"editor");
 });
 }
 m.Items.Add(F("Güncellemeleri denetle","Check for updates","Updates prüfen","Rechercher les mises à jour","Проверить обновления"),null,async(o,e)=>await checkUpdate());
 if(!isDemo)m.Items.Add(T("Google ayarları"),null,(o,e)=>settings());
 if(meta!=null&&meta.lines>0)m.Items.Add(T("Yedekler"),null,(o,e)=>run("backup",null));
 if(target!="en"&&meta!=null&&meta.lines>0&&String.IsNullOrEmpty(meta.lang)){
 if(meta.done>0||meta.disabled)m.Items.Add(meta.disabled?F("Çeviriyi yeniden uygula","Reapply translation","Übersetzung aktivieren","Réactiver la traduction","Включить перевод"):F("Çeviriyi kaldır","Remove translation","Übersetzung entfernen","Retirer la traduction","Удалить перевод"),null,(o,e)=>togglePatch());
 m.Items.Add(T("Yedeği geri yükle"),null,(o,e)=>restore());
 m.Items.Add(voiceTitle(),null,(o,e)=>voiceSettings());
 m.Items.Add(F("Hitap ve anlam taraması","Scan tone and meaning","Anrede und Sinn prüfen","Vérifier le registre et le sens","Проверить обращение и смысл"),null,(o,e)=>assist(true,true));
 m.Items.Add(F("Hızlı öneriler • modelsiz","Quick suggestions • no model","Schnellvorschläge ohne Modell","Suggestions sans modèle","Подсказки без модели"),null,(o,e)=>assist(true,false,true));
 m.Items.Add(F("Yerel yapay zekâ önerileri (10)","Local AI suggestions (10)","Lokale KI-Vorschläge (10)","Suggestions IA locales (10)","Локальные подсказки ИИ (10)"),null,(o,e)=>assist(true));
 if(File.Exists(H("Veri/arsiv.json")))m.Items.Add(F("İmzalı arşivden al","Get signed pack","Signiertes Paket laden","Télécharger le pack signé","Получить подписанный пакет"),null,(o,e)=>assist(false));
 if(!isDemo&&availableForTranslation())m.Items.Add(T("10 satır dene"),null,(o,e)=>run("sample",null));
 if(meta.done>0)m.Items.Add(F("Test paketi oluştur","Create test pack","Testpaket erstellen","Créer un pack de test","Создать тестовый пакет"),null,(o,e)=>exportPack());
 m.Items.Add(T("Çeviri içe aktar"),null,(o,e)=>{using(var d=new OpenFileDialog{Filter=T("Çeviri dosyası")+"|*.puffypack;*.opustr;*.json"})if(d.ShowDialog()==DialogResult.OK)run("import",d.FileName);});
 }
 if(!isDemo&&availableForTranslation())m.Items.Add(T("Bağlantıyı test et"),null,(o,e)=>run("test",null));
 m.Closed+=(o,e)=>BeginInvoke(new Action(m.Dispose));m.Show(more,0,more.Height);
 }
 Label L(string t,int x,int y,int w,int h,float size,Color color,bool bold=false){
 var l=new Label{Text=T(t),Tag=t,ForeColor=color,Font=new Font("Segoe UI",size,bold?FontStyle.Bold:FontStyle.Regular),AutoEllipsis=true};
 l.BackColor=Color.Transparent;l.SetBounds(x,y,w,h);Controls.Add(l);return l;}
 Button B(string t,int x,int y,int w,Action fn,bool primary=false){
 var b=new Button{Text=T(t),Tag=t,BackColor=primary?mint:slate,ForeColor=primary?ink:Color.White,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand};
 b.SetBounds(x,y,w,44);b.FlatAppearance.BorderSize=0;b.FlatAppearance.MouseOverBackColor=primary?Color.FromArgb(140,244,220):Color.FromArgb(53,70,94);b.Region=new Region(round(b.ClientRectangle,12));Controls.Add(b);
 b.Click+=(o,e)=>{try{fn();}catch(Exception ex){status.Text=ex.Message;}};return b;}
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
 if(!valid(dlg.FileName)){status.Text=T("Ren’Py oyun klasörü doğrulanamadı. Ana .exe dosyasını seç.");return;}
 add(dlg.FileName);File.WriteAllLines(H("Veri/oyunlar.txt"),games.Where(x=>x!=demoFile).ToArray());
 list.SelectedIndex=games.FindIndex(p=>p.Equals(dlg.FileName,StringComparison.OrdinalIgnoreCase));
 }}
 void select(){
 if(loading||busy||list.SelectedIndex<0)return;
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
 if(available&&meta.disabled&&!isDemo){play.Text="English   ›";play.Enabled=!busy;}
 play.Left=offsetX+(int)Math.Round((local?291:737)*zoom);bool ready=target=="en"||local||available&&meta.total==meta.done;
 play.FlatAppearance.MouseOverBackColor=ready?Color.FromArgb(140,244,220):Color.FromArgb(53,70,94);
 play.BackColor=ready?mint:slate;play.ForeColor=ready?ink:Color.White;
 }
 void meter(int done,int total){progress=total>0?Math.Min(1f,(float)done/total):0;Invalidate();fill.Width=total>0?(int)Math.Round(track.Width*Math.Min(1,done/(double)total)):0;}
 string summary(){if(meta!=null&&meta.disabled)return disabledText();if(isDemo)return demoStatus();if(target=="en")return "English • "+new[]{"Orijinal oyun dili","Original game language","Originalsprache","Langue originale","Язык оригинала"}[lang];
 if(target!="tr"&&meta.lines>0&&meta.done==meta.total)return targetBox.Text+" • "+T("Tamamlandı");if(meta.lines>0&&meta.done==meta.total)return T("Çeviri hazır. Oyunu Türkçe başlatabilirsin.");
  if(meta.lines>0&&!connected())return T("Önce Google ayarlarını tamamla.");
 return meta.nativeCount>0?targetBox.Text+" • "+F("Oyunun kendi dil paketini kullanabilirsin.","Use the game's built-in translation.","Du kannst das Sprachpaket des Spiels verwenden.","Le jeu fournit cette traduction.","В игре уже есть перевод на этом языке."):meta.lines==0?F("Bu dil için yerleşik paket veya okunabilir .rpy metni bulunamadı.","No matching language pack or readable .rpy text was found.","Kein passendes Sprachpaket und kein lesbarer .rpy-Text gefunden.","Aucun pack correspondant ni texte .rpy lisible.","Нет подходящего языкового пакета или доступного текста .rpy."):T("Başlatınca eksik metinler Google’a gider. Oyun dosyaları değişmez.");}
 void refresh(){
 meta=js.Deserialize<Meta>(File.ReadAllText(P("oyun.json")));renderMeta();}
 void renderMeta(){
 if(!String.IsNullOrEmpty(meta.lang)){
 sub.Text="REN’PY     /     "+targetBox.Text;stats.Text=target.ToUpperInvariant();count.Text=T("Yerleşik dil paketi");remaining.Text=T("Çevrimdışı");
 detail.Text="";meter(1,1);
 }else{
 if(target=="en"){sub.Text="REN’PY     /     EN";stats.Text="EN";count.Text="English";remaining.Text="";detail.Text=summary();meter(1,1);return;}
 sub.Text=target=="en"?"REN’PY     /     EN":target=="tr"?T("REN’PY     /     İNGİLİZCE → TÜRKÇE"):"REN’PY     /     EN → "+target.ToUpperInvariant();
 numbers(meta.done,meta.total,meta.review);
  meter(meta.done,meta.total);
 }}
 bool polling;
 async Task update(){
 if(polling&&working)return;
 polling=true;var file=P("ilerleme.json");bool active=working;
 try{await poll(file,active);}finally{polling=false;}
 }
 async Task poll(string file,bool active){
 if(!File.Exists(file))return;
 try{
 var r=await Task.Run(()=>new JavaScriptSerializer().Deserialize<State>(File.ReadAllText(file)));if(active!=working||!busy)return;
 if(!String.IsNullOrEmpty(r.batch)){
 var prefix=r.position+"/"+r.size+"  ·  "+r.batch;
 if(r.state=="running"){
 session.Text=prefix+"    "+r.done+" / "+r.total;
 if(r.total>0){meter(r.done,r.total);stats.Text=String.Format("{0:0}%",100.0*r.done/r.total);count.Text=r.batch+"    "+r.done+" / "+r.total;remaining.Text=r.position+" / "+r.size;detail.Text=T("Çeviri devam ediyor");}
 status.Text=message(r.message);
 }else{
 session.Text=String.Join("   ",(r.results??new ResultRow[0]).Select(x=>x.lang.ToUpperInvariant()+" "+(x.native?T("Çevrimdışı"):x.done+"/"+x.total)));
 status.Text=r.state=="finished"?F("Sıra tamamlandı. Sonuçlar yukarıda, her dilin profili ayrı.","Queue finished. See totals above.","Warteschlange fertig. Ergebnisse oben.","File terminée. Résultats ci-dessus.","Очередь завершена. Итоги выше."):prefix+" · "+(r.state=="paused"?message("Duraklatıldı."):r.state=="quota"?message("Google kotası"):T("Bağlantı hatası"));
 }
 return;
 }
 if(r.message!=null&&r.message.Contains("Bridge.gs")){status.Text=F("Çeviri kaydedilmedi. Bu dil için Google Bridge.gs güncellemesi gerekiyor.","No translation saved. Update Google Bridge.gs for this language.","Keine Übersetzung gespeichert. Google Bridge.gs aktualisieren.","Aucune traduction enregistrée. Mets à jour Google Bridge.gs.","Перевод не сохранён. Обнови Google Bridge.gs.");return;}
 status.Text=r.eta>0&&r.message.StartsWith("Google kotası")?T("Kota sınırı. Yeniden deneme bekleniyor."):message(r.message);
 session.Text=working?r.done+" / "+r.total+(r.eta>0?"    ·    "+String.Format(T("Yaklaşık {0} dk"),Math.Ceiling(r.eta/60.0)):""):"";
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
 activeLaunch++;
 bool batch=mode=="batch"||mode=="batchSample";
 bool mock=isDemo&&mode=="all";
 bool online=!mock&&(batch||mode=="all"||mode=="sample"||mode=="test");
 if(isDemo&&online)return;
 busy=true;working=mock||online&&mode!="test";enabled();
 status.Text=online?T("Google bağlantısı kuruluyor…"):T("Kaynaklar taranıyor…");session.Text="";
 try{
 if(online&&!connected()){status.Text=T("Önce Google ayarlarını tamamla.");return;}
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
 if(mode=="disable"||mode=="enable"){status.Text=F("Çeviri dosyası doğrulanamadı. Profilini kontrol et.","Check the translation file in the profile.","Übersetzungsdatei prüfen.","Vérifie le fichier de traduction.","Проверьте файл перевода.");return;}
 if(mode=="edit"){status.Text=T("Kaydedilemedi. Etiketleri, satır sonlarını ve sözlüğü kontrol et.");return;}
 if(mode=="import"&&Path.GetExtension(file).Equals(".puffypack",StringComparison.OrdinalIgnoreCase)){status.Text=F("Paketi, oyun sürümünü ve hedef dili kontrol et.","Check pack, game version and target language.","Paket, Version und Zielsprache prüfen.","Vérifie le pack, la version et la langue.","Проверьте пакет, версию игры и язык перевода.");return;}
 if(mode=="restore"){status.Text=T("Yedek doğrulanamadı.");return;}
 if(!online&&mode!="backup")meta=null;
 status.Text=T("İşlem durdu. Oyun dosyalarını veya içe aktarılan çevirileri kontrol et.");
 if(online){working=false;if(batch&&meta!=null)renderMeta();await update();}return;
 }}
 if(mode=="edit")File.Delete(P(DraftName));
 if(mode=="backup"){Process.Start(P("Yedekler"));status.Text=T("Yedekler");return;}
 refresh();
 if(meta.disabled){status.Text=disabledText();return;}
 if(mock){working=false;session.Text="";status.Text=demoStatus();return;}
 if(mode=="import"&&Path.GetExtension(file).Equals(".puffypack",StringComparison.OrdinalIgnoreCase)){status.Text=meta.imported+" · "+F("yeni çeviri eklendi. Mevcut satırlar korundu.","new translations. Existing lines preserved.","neue Übersetzungen. Bestehende Zeilen bleiben erhalten.","nouvelles traductions. Lignes existantes conservées.","новых переводов. Прежние строки сохранены.");return;}
 if(mode=="edit"||mode=="restore"){status.Text=T("Düzenlemeler kaydedildi. Açık oyunu yeniden başlat.");return;}
 if(online){working=false;await update();if(!batch&&meta.lines>0&&meta.done==meta.total&&mode!="test")status.Text=summary();}
 else status.Text=summary();
 }catch(Exception ex){status.Text=ex.Message;}
 finally{busy=working=false;timer.Stop();enabled();}
 }
 void stop(){if(!working)return;File.WriteAllText(P("opus.stop"),"pause");pause.Enabled=false;status.Text=T("Mevcut paket tamamlanıyor…");}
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
   if(result==2){status.Text=F("Ren’Py bir metni çeviriyle eşleştirdi. Oyundaki görünümü kontrol et.","Ren’Py matched a translation. Check it in the game.","Übersetzung zugeordnet. Im Spiel prüfen.","Traduction trouvée. Vérifie-la dans le jeu.","Ren’Py нашёл перевод. Проверьте, как он выглядит в игре.");return;}
   if(result==1&&last==0){
    last=1;status.Text=F("Çeviri yüklendi. İlk metin eşleşmesi bekleniyor.","Translation loaded. Waiting for a matching line.","Übersetzung geladen. Warte auf eine passende Zeile.","Traduction chargée. En attente d’une réplique.","Перевод загружен. Ожидание первой подходящей реплики.");
   }
  }
  status.Text=last==0?F("Çevirinin yüklendiği doğrulanamadı.","Could not confirm loading.","Laden nicht bestätigt.","Chargement non confirmé.","Не удалось подтвердить загрузку перевода."):F("Çeviri yüklendi. Henüz eşleşen satır görülmedi.","Loaded, no line matched yet.","Geladen, keine Zeile erkannt.","Traduction chargée, aucune correspondance.","Перевод загружен. Совпадений пока нет.");
 }
 ProcessStartInfo gameStart(out string token){
 var pi=new ProcessStartInfo(exe){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(exe)};
 token=null;
 foreach(var key in new[]{"PUFFY_SESSION","OPUS_TEST_DIR","RENPY_LANGUAGE","RENPY_SEARCHPATH"})pi.EnvironmentVariables.Remove(key);
 if(target=="en"||meta.disabled)return pi;
 if(!String.IsNullOrEmpty(meta.lang))pi.EnvironmentVariables["RENPY_LANGUAGE"]=meta.lang;
 else{
  if(!File.Exists(P("OpusV2/opus_episode_tr.rpy")))throw new IOException(F("Çeviri dosyası eksik. Oyunu tekrar tara.","Rescan the game to rebuild the translation.","Übersetzungsdatei fehlt. Bitte erneut scannen.","Relance l’analyse du jeu.","Повторите сканирование игры."));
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
 using(var started=Process.Start(pi)){status.Text=T("Başlatma isteği gönderildi.");}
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
 card(g,Color.FromArgb(23,33,49),289,137,657,219);
 card(g,Color.FromArgb(20,28,42),289,442,657,65);
 using(var pen=new Pen(Color.FromArgb(46,61,81),1)){g.DrawLine(pen,34,95,238,95);g.DrawLine(pen,500,218,500,257);g.DrawLine(pen,754,218,754,257);}
 using(var trackPen=new Pen(Color.FromArgb(48,66,88),6))g.DrawEllipse(trackPen,316,211,48,48);
 if(progress==1)using(var tick=new Pen(mint,3)){g.DrawLines(tick,new[]{new Point(330,235),new Point(338,243),new Point(351,227)});}
 if(progress>0)using(var arc=new Pen(mint,6)){arc.StartCap=arc.EndCap=System.Drawing.Drawing2D.LineCap.Round;g.DrawArc(arc,316,211,48,48,-90,360*progress);}
 using(var dot=new SolidBrush(mint))g.FillEllipse(dot,309,469,9,9);
 using(var b=new SolidBrush(mint)){g.FillEllipse(b,36,50,23,23);g.FillEllipse(b,47,40,31,32);g.FillEllipse(b,65,52,20,21);g.FillRectangle(b,47,57,29,16);}
 using(var pen=new Pen(ink,2)){g.DrawLine(pen,55,56,55,60);g.DrawLine(pen,66,56,66,60);g.DrawArc(pen,57,60,7,5,0,180);}
 }
 Opus(){
 Icon=System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 ClientSize=new Size(976,620);BackColor=ink;ForeColor=Color.White;DoubleBuffered=true;
 Font=new Font("Segoe UI",10);StartPosition=FormStartPosition.CenterScreen;FormBorderStyle=FormBorderStyle.Sizable;ResizeRedraw=true;
 L("Puffy",93,34,106,48,20,Color.White,true);
 L(Surum.No,184,49,64,26,9,mint,true);
 L("OYUNLARIM",35,107,205,25,9,dim,true);
 list.SetBounds(27,142,220,299);list.BorderStyle=BorderStyle.None;list.Font=new Font("Segoe UI",10);list.BackColor=Color.FromArgb(20,28,42);list.ForeColor=Color.White;list.DrawMode=DrawMode.OwnerDrawFixed;list.ItemHeight=53;
 list.DrawItem+=(o,e)=>{if(e.Index<0)return;var g=e.Graphics;g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;bool selected=list.SelectedIndex==e.Index;
 using(var brush=new SolidBrush(list.BackColor))g.FillRectangle(brush,e.Bounds);
 if(selected)card(g,Color.FromArgb(29,70,73),0,e.Bounds.Y+1,list.ClientSize.Width-2,list.ItemHeight-3);
 using(var brush=new SolidBrush(selected?mint:dim))g.FillEllipse(brush,12*zoom,e.Bounds.Y+23*zoom,8*zoom,8*zoom);
 TextRenderer.DrawText(g,pretty(list.Items[e.Index].ToString()),list.Font,new Rectangle((int)(31*zoom),e.Bounds.Y,list.ClientSize.Width-(int)(34*zoom),list.ItemHeight),Color.White,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix);};
 list.SelectedIndexChanged+=(o,e)=>select();Controls.Add(list);
 B("+   Oyun ekle",30,470,214,choose);B("Steam’i tara",30,527,214,rescan);
 sub=L("REN’PY",293,33,295,24,10,mint,true);title=L("Oyun ekleyerek başla",289,65,650,63,24,Color.White,true);
 L("Arayüz",614,34,135,25,10,dim);
 L("ÇEVİRİ DURUMU",315,163,305,25,10,dim,true);
 quality=B("Kalite kontrolü",710,151,210,()=>openEditor(true));
 quality.Height=39;quality.Region=new Region(round(quality.ClientRectangle,12));quality.ForeColor=mint;
 stats=L("",376,216,121,44,18,mint,true);count=L("",512,221,235,36,12,Color.White,true);remaining=L("",765,221,155,34,12,dim);remaining.TextAlign=ContentAlignment.TopRight;
 track=new Panel{BackColor=Color.FromArgb(48,66,88)};track.SetBounds(316,277,602,6);Controls.Add(track);
 fill=new Panel{BackColor=mint};fill.SetBounds(0,0,0,11);track.Controls.Add(fill);fill.Height=6;
 detail=L("",314,297,604,25,10,dim);session=L("",314,322,604,27,10,mint);
 translate=B("Çeviriyi başlat",291,380,222,()=>run("all",null),true);
 pause=B("Duraklat",291,380,222,stop,true);
 review=B("Düzenle ve sözlük",525,380,200,editor);
 play=B("Türkçe oyna   ›",737,380,208,launch);
  status=L("Steam oyunlarını otomatik bulurum. Diğer oyunlar için Oyun ekle’ye tıkla.",332,448,600,53,10,Color.White);status.TextAlign=ContentAlignment.MiddleLeft;
 more=B("Diğer işlemler",291,527,222,menu);
 var destLabel=L("",550,535,175,32,10,dim,true);
 styleSelector(targetBox);styleSelector(languages);
 targetBox.DropDownStyle=ComboBoxStyle.DropDownList;targetBox.SetBounds(737,530,208,36);
 targetBox.Items.AddRange(targetNames);
 targetBox.SelectedIndex=readTarget("Veri/game-target.txt",targets);Controls.Add(targetBox);
 targetBox.SelectedIndexChanged+=(o,e)=>chooseTarget();
 Action labelTarget=()=>destLabel.Text=new[]{"Oyun dili","Game language","Spielsprache","Langue du jeu","Язык игры"}[lang];
 Shown+=(o,e)=>labelTarget();destLabel.Tag=null;labelTarget();
 languages.DropDownStyle=ComboBoxStyle.DropDownList;languages.SetBounds(753,30,190,36);
 languages.Items.AddRange(new[]{"Türkçe","English","Deutsch","Français","Русский"});
 languages.SelectedIndex=lang;Controls.Add(languages);
 languages.SelectedIndexChanged+=(o,e)=>{lang=languages.SelectedIndex;try{File.WriteAllText(H("Veri/ui.txt"),lang.ToString());}catch(IOException){}language();labelTarget();};
  timer.Tick+=async(o,e)=>await update();FormClosing+=(o,e)=>{if(busy){e.Cancel=true;stop();}};
 updateLink=B("Güncelleme hazır",308,576,270,()=>Process.Start(H("Guncelleme")));updateLink.Height=34;updateLink.Visible=false;
 initDisplay();language();Shown+=(o,e)=>rescan();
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