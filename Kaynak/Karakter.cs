using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
partial class Opus {
 class VoiceRule {
 public string speaker{get;set;} public string listener{get;set;}
 public string tone{get;set;} public string style{get;set;}
 public string file{get;set;} public int from{get;set;} public int to{get;set;}
 }
 string voiceStamp(){
 using(var hash=System.Security.Cryptography.SHA256.Create()){
 foreach(var name in new[]{"katalog.json","duzen.json","karakterler.json"}){
 if(File.Exists(P(name))){var bytes=File.ReadAllBytes(P(name));hash.TransformBlock(bytes,0,bytes.Length,bytes,0);}
 var zero=new byte[]{0};hash.TransformBlock(zero,0,1,zero,0);
 }
 hash.TransformFinalBlock(new byte[0],0,0);
 return BitConverter.ToString(hash.Hash).Replace("-","").ToLowerInvariant();
 }
 }
 class VoiceStatus { public string stamp{get;set;} public bool hasModel{get;set;} public int processed{get;set;} public int added{get;set;} }
 class VoiceSummary {public int rows{get;set;} public int inferred{get;set;} public int review{get;set;} public int speakers{get;set;}}
 class VoiceAnalysis {
 public string stamp{get;set;}
 public VoiceSummary summary{get;set;}
 public Dictionary<string,string[]> details=new Dictionary<string,string[]>();
 public Dictionary<string,string> reasons=new Dictionary<string,string>();
 }
 string toneName(string tone){
 if(tone=="formal")return F("Resmî","Formal","Förmlich","Formel","Официально");
 if(tone=="informal")return F("Samimi","Informal","Vertraut","Familier","Неформально");
 return F("Otomatik","Automatic","Automatisch","Automatique","Авто");
 }
 string reasonName(string reason){
 switch(reason){
 case "address":return F("Hitap değişimi","Address shift","Anredewechsel","Changement de registre","Смена обращения");
 case "missing":return T("Eksik");
 case "english":return F("İngilizce kalmış olabilir","Possible English","Evtl. Englisch","Anglais possible","Возможно, английский");
 case "deOrder":return F("Sözcük sırası","Word order","Wortstellung","Ordre des mots","Порядок слов");
 case "dePerson":case "ruAddress":return F("Kişi uyumu","Person mismatch","Personenbezug","Accord du verbe","Согласование лица");
 case "deCount":return F("Tekil ve çoğul uyumu","Singular and plural","Singular und Plural","Singulier et pluriel","Единственное и множественное число");
 case "ruCount":return F("Sayı ve isim uyumu","Numeral agreement","Zahl und Substantiv","Accord du nombre","Числительное и существительное");
 case "deRepeat":case "ruRepeat":return F("Sözcük tekrarı","Repeated word","Wiederholung","Répétition","Повтор слова");
 case "direction":return F("Borçlu taraf","Debtor","Schuldner","Débiteur","Должник");
 case "affection":return F("Eklenen hitap","Added endearment","Zusätzlicher Kosename","Surnom ajouté","Добавлено обращение");
 case "meaning":return F("Anlam","Meaning","Bedeutung","Sens","Смысл");
 case "spelled":return F("Sayı yazıyla","Spelled number","Zahl als Wort","Nombre en lettres","Число прописью");
 case "language":return T("Dil kontrolü");
 case "format":return F("Sayı veya biçim","Number or format","Zahl oder Format","Nombre ou format","Число или формат");
 case "menu":return F("Seçim dili","Choice wording","Wortwahl","Formulation","Форма выбора");
 default:return "";
 }
 }
 string voiceTitle(){return F("Karakter ve hitap","Character and tone","Figur und Anrede","Personnage et registre","Персонаж и обращение");}
 async void voiceSettings(){
 if(busy)return;
 busy=true;enabled();
 Row[] rows=null;VoiceRule[] rules=null;
 try{await Task.Run(()=>{
 rows=js.Deserialize<Row[]>(File.ReadAllText(P("katalog.json")));
 rules=File.Exists(P("karakterler.json"))?js.Deserialize<VoiceRule[]>(File.ReadAllText(P("karakterler.json"))):new VoiceRule[0];
 });}catch(Exception ex){alert(this,ex.Message);return;}finally{busy=false;enabled();}
 var names=rows.Select(x=>x.who).Where(x=>!String.IsNullOrWhiteSpace(x)&&!new[]{"narrator","screen","sms","menu","notification","notify","input","unknown","system","none","centered"}.Contains(x.ToLowerInvariant())).Distinct().OrderBy(x=>x).ToArray();
 if(names.Length==0){MessageBox.Show(this,T("Eksik"));return;}
 using(var win=new Form{Text="Puffy   /   "+voiceTitle()+"   ·   "+target.ToUpperInvariant(),ClientSize=new Size(980,478),MinimumSize=new Size(880,410),StartPosition=FormStartPosition.CenterParent,Font=Font,BackColor=ink}){
 var desc=new Label{Dock=DockStyle.Top,Height=83,Padding=new Padding(14),ForeColor=Color.White,Text=F(
 "Konuşmacıyı seç. Boş muhatap herkesi kapsar. Dosya ve satır aralığı isteğe bağlıdır. 0 sınır koymaz. Daha özel kurallar önceliklidir. Satır başlığını seçip Delete ile silebilirsin.",
 "Choose a speaker. Blank listener means everyone. Optional file and line range, 0 means unlimited. Specific rules win. Select the row header and press Delete to remove.",
 "Sprecher wählen. Leerer Empfänger gilt für alle. Datei und Zeilen optional, 0 ohne Grenze. Spezifische Regeln haben Vorrang. Zeile markieren und Entf drücken.",
 "Choisis le personnage. Interlocuteur vide pour tous. Fichier et lignes facultatifs, 0 sans limite. Les règles précises priment. Sélectionne une ligne puis Suppr pour retirer.",
 "Выберите персонажа. Оставьте поле адресата пустым для всех собеседников. Файл и строки необязательны. 0 снимает ограничение. Для удаления нажмите Delete.")};
 var g=new SmoothGrid{Dock=DockStyle.Fill,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,BackgroundColor=slate,RowHeadersWidth=30,AllowUserToOrderColumns=false};
 g.RowTemplate.Height=38;
 var all=new[]{""}.Concat(names).ToArray();
 var files=new[]{""}.Concat(rows.Select(r=>r.file).Where(f=>!String.IsNullOrEmpty(f)).Distinct().OrderBy(f=>f)).ToArray();
 g.Columns.Add(new DataGridViewComboBoxColumn{HeaderText=F("Konuşan","Speaker","Sprecher","Personnage","Говорящий"),DataSource=names});
 g.Columns.Add(new DataGridViewComboBoxColumn{HeaderText=F("Muhatap","Listener","Empfänger","Destinataire","Адресат"),DataSource=all});
 g.Columns.Add(new DataGridViewComboBoxColumn{HeaderText=F("Hitap","Tone","Anrede","Registre","Стиль"),DataSource=new[]{toneName(""),toneName("formal"),toneName("informal")}});
 g.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=F("Üslup notu","Style note","Stil","Style","Особенности"),FillWeight=180,MaxInputLength=160});
 g.Columns.Add(new DataGridViewComboBoxColumn{HeaderText=F("Dosya","File","Datei","Fichier","Файл"),DataSource=files,FillWeight=150});
 g.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=F("İlk","From","Von","Début","От"),FillWeight=54});
 g.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=F("Son","To","Bis","Fin","До"),FillWeight=54});
 foreach(DataGridViewColumn c in g.Columns)c.SortMode=DataGridViewColumnSortMode.NotSortable;
 foreach(var x in rules)g.Rows.Add(x.speaker,x.listener??"",toneName(x.tone),x.style,x.file??"",x.from,x.to);
 var footer=new Panel{Dock=DockStyle.Bottom,Height=62};
 var save=new Button{Text=F("Kaydet ve tara","Save and scan","Speichern und prüfen","Enregistrer et analyser","Сохранить и проверить"),BackColor=mint,FlatStyle=FlatStyle.Flat,Width=210,Height=38,Left=14,Top=10};footer.Controls.Add(save);
 win.Controls.Add(g);win.Controls.Add(desc);win.Controls.Add(footer);
 save.Click+=(s,e)=>{
 try{
 if(!g.EndEdit())return;
 var list=new List<VoiceRule>();
 foreach(DataGridViewRow row in g.Rows){
 if(row.IsNewRow)continue;
 Func<int,string> v=i=>Convert.ToString(row.Cells[i].Value).Trim();
 string file=v(4);int start,end;
 if(!Int32.TryParse(v(5)==""?"0":v(5),out start)||!Int32.TryParse(v(6)==""?"0":v(6),out end)||start<0||end<0||end>0&&start>end||file==""&&(start>0||end>0)||!names.Contains(v(0))||v(0)==v(1)||list.Any(x=>x.speaker==v(0)&&x.listener==v(1)&&x.file==file&&x.from==start))
 throw new InvalidDataException(F("Satırı kontrol et","Check row","Zeile prüfen","Vérifier la ligne","Проверьте строку")+" "+(row.Index+1));
 list.Add(new VoiceRule{speaker=v(0),listener=v(1),tone=v(2)==toneName("formal")?"formal":v(2)==toneName("informal")?"informal":"auto",style=v(3),file=file,from=start,to=end});
 }
 var path=P("karakterler.json");var temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
 var backup=new System.Diagnostics.ProcessStartInfo(H("Motor/node.exe"),"\""+H("Kaynak/game.cjs")+"\" . --backup"){WorkingDirectory=folder,UseShellExecute=false,CreateNoWindow=true};
 using(var proc=System.Diagnostics.Process.Start(backup)){
 proc.WaitForExit();if(proc.ExitCode!=0)throw new IOException(T("Yedek doğrulanamadı."));
 }
 File.WriteAllText(temp,js.Serialize(list));
 if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);
 win.DialogResult=DialogResult.OK;
 }catch(Exception ex){alert(win,ex.Message);}
 };
 if(win.ShowDialog(this)==DialogResult.OK){ok(F("Karakter tercihleri kaydedildi.","Character preferences saved.","Figuren gespeichert.","Profils enregistrés.","Профили сохранены."));assist(true,true);}
 }
 }
}