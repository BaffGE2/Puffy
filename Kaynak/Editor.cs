using System;
using System.IO;
using System.Drawing;
using System.Linq;
using System.Data;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Text.RegularExpressions;
partial class Opus {
 static IEnumerable<string> steamGames(){
 var roots=new HashSet<string>(StringComparer.OrdinalIgnoreCase){steam};
 string path=null;
 try{path=Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string;}catch(System.Security.SecurityException){}catch(UnauthorizedAccessException){}catch(IOException){}
 foreach(var dir in new[]{Path.GetDirectoryName(steam),path==null?null:Path.Combine(path,"steamapps")}){
 if(dir==null)continue;
 roots.Add(Path.Combine(dir,"common"));
 var vdf=Path.Combine(dir,"libraryfolders.vdf");
 try{if(File.Exists(vdf))foreach(string line in File.ReadLines(vdf)){
 var m=Regex.Match(line,"^\\s*\"(?:path|[0-9]+)\"\\s+\"([^\"]+)\"",RegexOptions.IgnoreCase);
 if(m.Success){var p=m.Groups[1].Value.Replace(@"\\",@"\");if(Regex.IsMatch(p,@"^[A-Za-z]:[\\/]"))roots.Add(Path.Combine(p,"steamapps","common"));}
 }}catch(IOException){}catch(UnauthorizedAccessException){}
 }
 var result=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
 foreach(var r in roots)try{if(Directory.Exists(r))foreach(var x in Directory.GetDirectories(Path.GetFullPath(r)))result.Add(x);}catch(IOException){}catch(UnauthorizedAccessException){}
 return result.OrderBy(x=>x.Equals(Path.GetDirectoryName(original),StringComparison.OrdinalIgnoreCase)?0:1);
 }
 async void rescan(bool manual=false){
 if(busy)return;string prev=exe;busy=true;enabled();workingNow(T("Taranıyor…"));
 try{var paths=await System.Threading.Tasks.Task.Run(()=>library());
 if(manual)scanNotice=string.Format(F("Tarama tamamlandı. {0} oyun bulundu.","Scan complete. Games found: {0}.","Suche beendet. {0} Spiele gefunden.","Analyse terminée. Jeux trouvés : {0}.","Найдено игр: {0}."),paths.Count);
 loading=true;games.Clear();list.Items.Clear();add(demoFile);foreach(var path in paths)add(path);
  }catch(Exception ex){scanError=ex.Message;if(games.Count==0){loading=true;add(demoFile);}else{fail(ex.Message);scanError=scanNotice=null;return;}}finally{loading=busy=false;enabled();}
 if(games.Count>0)list.SelectedIndex=Math.Max(0,games.IndexOf(prev));else{exe=null;meta=null;enabled();warn(T("Ren’Py oyunu bulunamadı. Oyun ekle ile seçebilirsin."));}}
 class SmoothGrid:DataGridView{public SmoothGrid(){DoubleBuffered=true;}}
 class Row {public int scene{get;set;} public int branch{get;set;} public string who{get;set;} public string file{get;set;} public int line{get;set;} public string flag{get;set;} public string src{get;set;}public string tr{get;set;}public string id{get;set;}}
 class Prefs {public Dictionary<string,string> edits=new Dictionary<string,string>();public Dictionary<string,string> terms=new Dictionary<string,string>();}

 static string readable(string value){
 return Regex.Replace(value??"",@"(?<!\{)\{/?(?:i|b|u|s|size|color|font|outlinecolor|alpha|cps|w|p|nw|fast|done|plain|k|a)(?:=[^{}]*)?\}","");
 }
 void editLine(Form owner,DataGridViewRow row,Font font,Action flush){
 using(var dialog=new Form{Text=T("Düzeltmem"),Font=font,BackColor=ink,ForeColor=Color.White,StartPosition=FormStartPosition.CenterParent,MinimumSize=new Size(600,420),Size=new Size(Math.Min(1100,owner.Width),Math.Min(850,owner.Height))}){
 var stack=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=7,Padding=new Padding(12)};
 dialog.Controls.Add(stack);
 TextBox edit=null;
 for(int i=1;i<=3;i++){
 stack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
 stack.RowStyles.Add(new RowStyle(SizeType.Percent,1));
 stack.Controls.Add(new Label{AutoSize=true,ForeColor=mint,Text=row.Cells[i].OwningColumn.HeaderText,Margin=new Padding(3,6,3,2)});
 edit=new TextBox{Dock=DockStyle.Fill,Multiline=true,ReadOnly=i!=3,ScrollBars=ScrollBars.Vertical,BackColor=i==3?Color.White:slate,ForeColor=i==3?ink:Color.White,MaxLength=0,Text=Regex.Replace(Convert.ToString(row.Cells[i].Value),@"\r?\n",Environment.NewLine)};
 stack.Controls.Add(edit);
 }
 stack.RowStyles.Add(new RowStyle(SizeType.AutoSize));
 var buttons=new FlowLayoutPanel{Dock=DockStyle.Fill,AutoSize=true,FlowDirection=FlowDirection.RightToLeft};
 var ok=new Button{Text=F("Taslağa al","Apply to draft","Übernehmen","Appliquer","Применить"),AutoSize=true,BackColor=mint,ForeColor=ink,DialogResult=DialogResult.OK};
 var cancel=new Button{Text=F("Vazgeç","Cancel","Abbrechen","Annuler","Отмена"),AutoSize=true,BackColor=slate,DialogResult=DialogResult.Cancel};
 var copy=new Button{Text=F("Çeviriyi kopyala","Copy translation","Übersetzung kopieren","Copier la traduction","Копировать перевод"),AutoSize=true,BackColor=slate,Enabled=edit.TextLength==0};
 edit.TextChanged+=(o,e)=>copy.Enabled=edit.TextLength==0;
 copy.Click+=(o,e)=>{edit.Text=Convert.ToString(row.Cells[2].Value).Replace("\r\n","\n").Replace("\n",Environment.NewLine);edit.Focus();};
 decorate(ok,"check");decorate(copy,"copy");buttons.Controls.AddRange(new Control[]{ok,cancel,copy});stack.Controls.Add(buttons);dialog.CancelButton=cancel;
 dialog.Shown+=(o,e)=>edit.Focus();
 string before=edit.Text;
 edit.TextChanged+=(o,e)=>{expandedId=Convert.ToString(row.Cells[0].Value);expandedValue=edit.Text.Replace("\r\n","\n");};
 dialog.FormClosing+=(o,e)=>{
 if(dialog.DialogResult!=DialogResult.OK&&before!=edit.Text)
 e.Cancel=askDraft(dialog,F("Bu satırdaki değişiklikler silinsin mi?","Discard changes to this line?","Änderungen verwerfen?","Annuler les modifications ?","Отменить изменения?"),MessageBoxButtons.YesNo)!=DialogResult.Yes;
 };
 try{if(dialog.ShowDialog(owner)==DialogResult.OK)row.Cells[3].Value=edit.Text.Replace("\r\n","\n");}
 finally{expandedId=expandedValue=null;try{flush();}catch(Exception ex){alert(owner,ex.Message);}}
 }}
 static string germanLabel(){return F("Almanca anlatım","German wording","Deutsche Grammatik","Formulation allemande","Немецкая речь");}
 static string russianLabel(){return F("Rusça anlatım","Russian wording","Russischer Ausdruck","Formulation russe","Русская речь");}
 void editor(){openEditor(false);}
 async void openEditor(bool flagged,bool aiOnly=false,bool voiceOnly=false){
 busy=true;enabled();workingNow(T("Kaynaklar taranıyor…"));
 VoiceAnalysis analysis=new VoiceAnalysis();VoiceStatus aiState=null;
 Dictionary<string,string> suggestions=null;
 Row[] all=null; Dictionary<string,int[]> places=null;
 DataTable t=null,dict=null;
 string languageCode=target,languageLabel=targetBox.Text;
 try{await System.Threading.Tasks.Task.Run(()=>{
 
 var prefs=File.Exists(P("duzen.json"))?js.Deserialize<Prefs>(File.ReadAllText(P("duzen.json"))):new Prefs();
 var fingerprint=voiceStamp();
 if(File.Exists(P("ai-status.json")))aiState=js.Deserialize<VoiceStatus>(File.ReadAllText(P("ai-status.json")));
 if(File.Exists(P("ai-analiz.json")))analysis=js.Deserialize<VoiceAnalysis>(File.ReadAllText(P("ai-analiz.json")));
 if(analysis.stamp!=fingerprint)analysis=new VoiceAnalysis();
 if(aiState!=null&&aiState.stamp!=fingerprint)aiState=null;
 suggestions=aiState!=null&&File.Exists(P("ai-oneri.json"))?js.Deserialize<Dictionary<string,string>>(File.ReadAllText(P("ai-oneri.json"))):new Dictionary<string,string>();
 var skipped=File.Exists(P("inceleme.json"))?js.Deserialize<Dictionary<string,object>>(File.ReadAllText(P("inceleme.json"))):new Dictionary<string,object>();
 t=new DataTable();foreach(var k in new[]{"ID","İngilizce","Mevcut çeviri","Düzeltmem","Durum","Puffy AI","QA"})t.Columns.Add(k);
 all=js.Deserialize<Row[]>(File.ReadAllText(P("katalog.json")));
 places=Enumerable.Range(0,all.Length).GroupBy(i=>all[i].id).ToDictionary(g=>g.Key,g=>g.ToArray());
 foreach(var group in places.Values){
 var item=all[group[0]];
 string v;prefs.edits.TryGetValue(item.id,out v);
 string ai;suggestions.TryGetValue(item.id,out ai);
 t.Rows.Add(item.id,item.src,item.tr,v,item.flag=="german"?germanLabel():item.flag=="russian"?russianLabel():item.flag=="language"?T("Dil kontrolü"):item.flag=="context"||item.flag=="format"?T("İncele"):item.flag=="number"?T("Sayı farkı"):item.flag=="length"?T("Uzun metin"):item.tr!=""?T("Hazır"):skipped.ContainsKey(item.id)?T("İncele"):T("Eksik"),ai??"",analysis.reasons.ContainsKey(item.id)?reasonName(analysis.reasons[item.id]):"");
 }
 dict=new DataTable();dict.Columns.Add(languageCode=="tr"?T("İngilizce tam metin veya Türkçe terim"):T("İngilizce")+" / "+languageLabel);dict.Columns.Add(languageCode=="tr"?T("Tercih edilen Türkçe"):languageLabel);
 foreach(var p in prefs.terms)dict.Rows.Add(p.Key,p.Value);
 });resetNotice();
 }catch(Exception ex){fail(ex.Message);return;}finally{busy=false;enabled();}
 try{
 string originalDraft=draftSnapshot(t,dict,null,null);
 if(!recoverDraft(t,dict))return;
 using(var win=new Form{Text="Puffy    /    "+title.Text,BackColor=ink,Font=Font,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(960,580),MinimumSize=new Size(920,510)}){
 setupWindow(win,"editor",WindowState==FormWindowState.Maximized?Size.Empty:new Size(Math.Max(1500,Width),Math.Max(940,Height)));
 var tabs=new WorkspaceTabs{Dock=DockStyle.Fill};tabStyle(tabs);
 var find=new TextBox{Width=advanced?142:201,BackColor=slate,ForeColor=Color.White,BorderStyle=BorderStyle.FixedSingle,AccessibleName=T("Ara"),Margin=new Padding(3,7,6,3)};
 var filter=new ComboBox{Width=advanced?161:185,DropDownStyle=ComboBoxStyle.DropDownList,AccessibleName=F("Filtre","Filter","Filter","Filtre","Фильтр")};styleSelector(filter);
 filter.Items.AddRange(new[]{T("Tümü"),T("İncele"),T("Eksik"),T("Hazır"),T("Sayı farkı"),T("Uzun metin"),T("Dil kontrolü"),T("Kalite kontrolü")});filter.Items.Add("Puffy AI");filter.Items.Add(voiceTitle());if(languageCode=="ru")filter.Items.Add(russianLabel());if(languageCode=="de")filter.Items.Add(germanLabel());filter.SelectedIndex=voiceOnly?9:aiOnly?8:flagged?7:0;
 var top=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,WrapContents=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Padding=new Padding(6)};
 top.Controls.AddRange(new Control[]{new Label{Text=T("Ara"),Width=60,Height=32,TextAlign=ContentAlignment.MiddleCenter,ForeColor=mint},find,filter});
 var bottom=new Panel{Dock=DockStyle.Bottom,Height=56,Padding=new Padding(6)};
 var save=new Button{Text=T("Kaydet ve uygula"),Dock=DockStyle.Left,Width=180,ForeColor=ink,Height=36,BackColor=mint,FlatStyle=FlatStyle.Flat};
 var help=new Label{Dock=DockStyle.Fill,Padding=new Padding(10,0,0,0),TextAlign=ContentAlignment.MiddleLeft,ForeColor=dim};
 var draftStatus=new Label{Dock=DockStyle.Right,Width=200,Visible=false,TextAlign=ContentAlignment.MiddleCenter,AutoEllipsis=true,ForeColor=mint};
 decorate(save,"save");bottom.Controls.AddRange(new Control[]{help,save,draftStatus});
 win.Controls.Add(tabs);win.Controls.Add(top);win.Controls.Add(bottom);
 Func<DataTable,string,DataGridView> grid=(data,name)=>{
 var page=new TabPage(name){BackColor=ink,UseVisualStyleBackColor=false};tabs.TabPages.Add(page);
 var g=new SmoothGrid{Dock=DockStyle.Fill,DataSource=data,BackgroundColor=slate,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,AllowUserToAddRows=data==dict,AllowUserToDeleteRows=data==dict,RowHeadersWidth=34};
 g.DefaultCellStyle.WrapMode=DataGridViewTriState.True;
 g.RowTemplate.MinimumHeight=44;g.RowTemplate.Height=44;
 g.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
 g.DefaultCellStyle.Padding=new Padding(7,6,7,6);
 g.DefaultCellStyle.Alignment=DataGridViewContentAlignment.TopLeft;
 g.DefaultCellStyle.BackColor=Color.FromArgb(22,31,46);g.DefaultCellStyle.ForeColor=Color.White;
 g.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(29,40,57);
 g.DefaultCellStyle.SelectionBackColor=Color.FromArgb(38,83,96);g.DefaultCellStyle.SelectionForeColor=Color.White;
 g.EnableHeadersVisualStyles=false;g.ColumnHeadersHeight=38;
 g.ColumnHeadersDefaultCellStyle.BackColor=slate;g.ColumnHeadersDefaultCellStyle.ForeColor=mint;
 g.ColumnHeadersDefaultCellStyle.SelectionBackColor=slate;g.ColumnHeadersDefaultCellStyle.SelectionForeColor=mint;
 g.RowHeadersDefaultCellStyle=g.ColumnHeadersDefaultCellStyle.Clone();
 g.GridColor=Color.FromArgb(54,70,90);g.BorderStyle=BorderStyle.None;
 if(data!=dict){g.RowHeadersVisible=false;g.SelectionMode=DataGridViewSelectionMode.FullRowSelect;g.MultiSelect=false;}
 
 page.Controls.Add(g);return g;};
 var pageData=t.Clone();int pos=0;var lookup=t.Rows.Cast<DataRow>().ToDictionary(r=>(string)r[0]);
 pageData.ColumnChanged+=(sender,args)=>{if(args.Column.Ordinal==3&&args.Row.RowState!=DataRowState.Detached)lookup[(string)args.Row[0]][3]=args.ProposedValue;};
 var a=grid(pageData,T("Çeviriler"));var b=grid(dict,T("Oyun sözlüğü"));
 var options=new FlowLayoutPanel{Dock=DockStyle.Top,AutoSize=true,BackColor=ink,Padding=new Padding(4)};
 var clean=new CheckBox{AutoSize=true,Checked=true,ForeColor=Color.White,Text=F("Biçim etiketlerini gizle","Hide formatting tags","Formatierung ausblenden","Masquer les balises","Скрыть теги")};
 var scene=new CheckBox{AutoSize=true,ForeColor=Color.White,Text=F("Sahne bağlamı","Scene context","Szenenkontext","Contexte","Контекст")};
 var sizes=new ComboBox{Width=80,DropDownStyle=ComboBoxStyle.DropDownList};
 sizes.Items.AddRange(new object[]{"10 pt","12 pt","14 pt","16 pt","18 pt"});
 var expand=new Button{AutoSize=true,FlatStyle=FlatStyle.Flat,ForeColor=mint,Text=F("Satırı düzenle","Edit line","Zeile bearbeiten","Modifier la ligne","Изменить строку")};
 decorate(expand,"edit");expand.BackColor=slate;expand.Padding=new Padding(8,3,8,3);styleSelector(sizes);
 options.Controls.AddRange(new Control[]{expand,sizes,clean,scene});
 foreach(Control c in options.Controls)if(c is CheckBox)c.Margin=new Padding(12,7,2,2);
 a.Parent.Controls.Add(options);
 a.CellFormatting+=(s,e)=>{
 if(clean.Checked&&(e.ColumnIndex==1||e.ColumnIndex==2||e.ColumnIndex==5)&&e.Value is string){
 e.Value=readable((string)e.Value);e.FormattingApplied=true;
 }};
 var context=new TextBox{Dock=DockStyle.Bottom,Height=118,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,BackColor=slate,ForeColor=Color.White};
 a.Parent.Controls.Add(context);
 context.Visible=false;Action refreshContext=()=>{if(!scene.Checked)return;
 context.Clear();if(a.CurrentRow==null)return;
 int[] matches;if(!places.TryGetValue(Convert.ToString(a.CurrentRow.Cells[0].Value),out matches))return;
 var lines=new List<string>();
 foreach(int i in matches){
 var r=all[i];lines.Add(r.file+"   ·   "+r.line+"   ·   "+r.who+"   ("+matches.Length+"×)");
 string[] note;
 if(analysis.details.TryGetValue(i.ToString(),out note)&&note.Length>=6&&note[0]==r.id)
 lines.Add("  "+r.who+(note[1]!=""?" → "+note[1]+" ?":"")+"  ·  "+toneName(note[2])+"  "+reasonName(note[4])+"  "+note[5]);
 for(int j=Math.Max(0,i-1);j<=Math.Min(i+1,all.Length-1);j++){
 var x=all[j];if(x.file!=r.file||x.scene!=r.scene||x.branch!=r.branch||Math.Abs(x.line-r.line)>80||x.line==0&&j!=i)continue;
 lines.Add((j==i?"▶  ":"    ")+x.who+"   "+(clean.Checked?readable(x.src):x.src)+"   →   "+(clean.Checked?readable(x.tr):x.tr));
 }}
 context.Lines=lines.ToArray();
 };
 a.SelectionChanged+=(s,e)=>refreshContext();
 scene.CheckedChanged+=(s,e)=>{context.Visible=scene.Checked;refreshContext();};
 clean.CheckedChanged+=(s,e)=>{a.AutoResizeRows();a.Invalidate();refreshContext();};
 var fonts=Enumerable.Range(0,5).Select(i=>new Font("Segoe UI",10+2*i)).ToArray();
 sizes.SelectedIndexChanged+=(s,e)=>{a.DefaultCellStyle.Font=b.DefaultCellStyle.Font=context.Font=fonts[sizes.SelectedIndex];a.AutoResizeRows();};
 int savedFont=1;
 try{
 int index;
 if(int.TryParse(File.ReadAllText(H("Veri/editor-font.txt")),out index)&&index>=0&&index<fonts.Length)savedFont=index;
 }catch(IOException){}catch(UnauthorizedAccessException){}
 sizes.SelectedIndex=savedFont;
 win.FormClosed+=(s,e)=>{
 try{File.WriteAllText(H("Veri/editor-font.txt"),sizes.SelectedIndex.ToString());}
 catch(IOException){}catch(UnauthorizedAccessException){}
 };
 win.Disposed+=(s,e)=>{foreach(var f in fonts)f.Dispose();};
 var persist=installDraft(win,t,dict,a,b,originalDraft,(draft,problem)=>{
  draftStatus.Visible=problem||draft;
  draftStatus.ForeColor=problem?accent(Result.Error):mint;
  draftStatus.Text=problem?F("⚠ Taslak kaydedilemedi","⚠ Draft not saved","⚠ Speichern fehlgeschlagen","⚠ Brouillon non enregistré","⚠ Черновик не сохранён"):F("✓ Taslak kaydedildi","✓ Draft saved","✓ Entwurf gespeichert","✓ Brouillon enregistré","✓ Черновик сохранён");
 });
 expand.Click+=(s,e)=>{if(a.CurrentRow==null)return;a.EndEdit();editLine(win,a.CurrentRow,fonts[sizes.SelectedIndex],persist);};
 var back=new Button{Text="‹",Width=44,Height=29,ForeColor=Color.Black,BackColor=mint};
 var forward=new Button{Text="›",Width=44,Height=29,ForeColor=Color.Black,BackColor=mint};
 var counter=new Label{ForeColor=dim,Width=72,TextAlign=ContentAlignment.MiddleCenter};
 foreach(var nav in new[]{back,forward}){nav.BackColor=slate;nav.ForeColor=mint;nav.FlatStyle=FlatStyle.Flat;nav.FlatAppearance.BorderSize=0;nav.Height=32;nav.Width=38;}
 counter.Height=32;
 top.Controls.AddRange(new Control[]{back,counter,forward});
 var missed=new Button{Text=F("Listede yok","Unlisted","Fehlt","Absent","Вне списка"),BackColor=slate,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Width=105,Height=30};
 Action reportMissing=()=>feedback(win,new[]{new Row{src="",tr="",id="0000000000000000",file="UI",who="?"}},"");
 var reports=new Button{Text=F("Rapor yaz","Report","Melden","Signaler","Отчёт"),BackColor=slate,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Width=104,Height=30};
 var readReport=new Button{Text=F("Rapor aç","Open report","Öffnen","Ouvrir","Открыть"),BackColor=slate,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Width=114,Height=30};
 var pasteReport=new Button{Text=F("Rapor yapıştır","Paste report","Bericht einfügen","Coller rapport","Вставить отчёт"),BackColor=slate,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Width=155,Height=30};
 decorate(reports,"report");reports.Width=125;reports.Height=32;
 top.Controls.Add(reports);
 reports.Click+=(s,e)=>{
 if(a.CurrentRow==null){MessageBox.Show(win,F("Önce bir satır seç.","Select a line first.","Zeile auswählen.","Sélectionne une ligne.","Сначала выберите строку."));return;}
 a.EndEdit();var row=a.CurrentRow;
 feedback(win,places[(string)row.Cells[0].Value].Select(i=>all[i]).ToArray(),Convert.ToString(row.Cells[3].Value));
 };
 Action showPage=()=>{
 a.EndEdit();win.BindingContext[pageData].EndCurrentEdit();
 int n=t.DefaultView.Count;pos=Math.Max(0,Math.Min(pos,Math.Max(0,(n-1)/100)));
 a.SuspendLayout();pageData.BeginLoadData();
 try{pageData.Clear();for(int i=pos*100;i<Math.Min(n,pos*100+100);i++)pageData.ImportRow(t.DefaultView[i].Row);}
 finally{pageData.EndLoadData();a.ResumeLayout();}
 counter.Text=n==0?"0 / 0":(pos+1)+" / "+((n+99)/100);back.Enabled=pos>0;forward.Enabled=(pos+1)*100<n;
 if(a.Rows.Count>0&&a.Visible)a.FirstDisplayedScrollingRowIndex=0;
 };
 back.Click+=(s,e)=>{pos--;showPage();};forward.Click+=(s,e)=>{pos++;showPage();};
 Action apply=()=>{
 bool main=tabs.SelectedIndex==0;top.Visible=main;
 help.Text=main?T("Düzeltmem sütununa yaz. Etiketleri koru. Düzeltmeyi silersen önceki çeviriye dönersin."):T("Büyük ve küçük harfler önemlidir. Türkçe terimler tam sözcük olarak değişir. Satırı seçip Delete ile silebilirsin.");
 if(main&&filter.SelectedIndex==9&&analysis.summary!=null){
 var stats=analysis.summary;
 help.Text=voiceTitle()+"   ·   "+stats.review+" "+T("İncele")+"   ·   "+stats.inferred+" / "+stats.rows+" "+F("satırda olası muhatap","lines with a possible listener","Zeilen mit vermutetem Empfänger","lignes avec destinataire probable","строк с вероятным адресатом");
 }
 if(main&&filter.SelectedIndex==8&&aiState!=null)help.Text=(aiState.hasModel?"Puffy AI":"Puffy Lite")+"   ·   +"+aiState.added+" / "+aiState.processed+"   ·   "+F("Öneriye çift tıklayarak boş düzeltmeye kopyala.","Double-click to copy into an empty edit.","Doppelklick zum Kopieren.","Double-cliquer pour copier.","Двойной щелчок для копирования.");
 var q=Regex.Replace(find.Text,@"[\[\]*%']",m=>m.Value=="'"?"''":"["+m.Value+"]");
 t.DefaultView.RowFilter="([ID] LIKE '%"+q+"%' OR [İngilizce] LIKE '%"+q+"%' OR [Mevcut çeviri] LIKE '%"+q+"%' OR [Düzeltmem] LIKE '%"+q+"%')"+(filter.SelectedIndex==9?" AND [QA]<>''":filter.SelectedIndex==8?" AND [Puffy AI]<>''":filter.SelectedIndex==7?" AND Durum<>'"+T("Hazır")+"'":filter.SelectedIndex>0?" AND Durum='"+filter.Text+"'":"");pos=0;if(main)showPage();};
 var delay=new Timer{Interval=320};delay.Tick+=(s,e)=>{delay.Stop();apply();};win.FormClosed+=(s,e)=>delay.Dispose();
 find.TextChanged+=(s,e)=>{delay.Stop();delay.Start();};filter.SelectedIndexChanged+=(s,e)=>apply();tabs.SelectedIndexChanged+=(s,e)=>apply();
 Action<string> openFeedback=raw=>{
 try{
 var f=parseFeedback(raw,Path.GetFileNameWithoutExtension(exe),target);
 if(f.id!="0000000000000000"&&isDemo&&f.source=="At midnight, the ticket machine printed a ticket."&&f.id=="cc1142bcaf013c35"){
   MessageBox.Show(win,categoryLabel(f.category)+"\n\n"+f.source+"\n→ "+f.translation+"\n\n"+f.note+"\n\n"+f.suggestion+"\n\n"+F("Bu satır yeni sürümde değişti. Öneri uygulanmadı.","The source changed. No edit applied.","Quelle geändert. Nicht übernommen.","Source modifiée. Aucune correction.","Исходная строка изменилась. Правка не применена."),"Puffy");return;
 }
 if(f.id=="0000000000000000"){MessageBox.Show(win,categoryLabel(f.category)+"\n\n"+f.source+"\n\n"+f.note+"\n\n"+f.suggestion,"Puffy");return;}
 if(!places.ContainsKey(f.id)||all[places[f.id][0]].src!=f.source)throw new InvalidDataException();
 a.EndEdit();win.BindingContext[pageData].EndCurrentEdit();
 delay.Stop();filter.SelectedIndex=0;find.Text="";delay.Stop();
 find.Text=f.id;delay.Stop();apply();
 t.DefaultView.RowFilter="ID = '"+f.id+"'";showPage();
 var actual=Convert.ToString(lookup[f.id][2]);
 var existing=Convert.ToString(lookup[f.id][3]);
 var summary=categoryLabel(f.category)+"   ·   "+f.scene+"\n\n"+f.source+"\n→ "+f.translation+"\n\n"+f.note+"\n\n→ "+f.suggestion;
 if(!canSuggest(f,actual,existing)){
 displayReport(win,summary+"\n\n"+F("Düzeltme değişmedi.","No edit applied.","Unverändert.","Aucune modification.","Без изменений."));return;}
 var ask=F("Öneri tüm eşleşmeler için taslağa alınsın mı?","Add suggestion to draft for all matches?","Vorschlag für alle Treffer übernehmen?","Appliquer au brouillon pour toutes les occurrences ?","Добавить предложение в черновик для всех совпадений?");
 if(MessageBox.Show(win,summary+"\n\n"+ask,"Puffy",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes){
 pageData.Rows[0][3]=f.suggestion;lookup[f.id][3]=f.suggestion;
 }
 }catch(Exception){alert(win,invalidReport());}
 };
 Action readAction=()=>{
 using(var dialog=new OpenFileDialog{Filter=reportFilter()}){
  if(dialog.ShowDialog(win)!=DialogResult.OK)return;
  try{openFeedback(readFeedbackFile(dialog.FileName));}catch(Exception){alert(win,invalidReport());}
 }};
 Action pasteAction=()=>{
  try{openFeedback(getReport());}catch(Exception){alert(win,clipboardError());}
 };
 a.CellDoubleClick+=(sender,args)=>{if(args.RowIndex>=0&&(args.ColumnIndex==1||args.ColumnIndex==2)){expand.PerformClick();return;}if(args.ColumnIndex!=5||args.RowIndex<0)return;var row=a.Rows[args.RowIndex];string v=Convert.ToString(row.Cells[5].Value);if(v!=""&&String.IsNullOrEmpty(Convert.ToString(row.Cells[3].Value))){row.Cells[3].Value=v;a.EndEdit();}};
 if(advanced){
  readReport.Click+=(s,e)=>readAction();pasteReport.Click+=(s,e)=>pasteAction();missed.Click+=(s,e)=>reportMissing();
  decorate(readReport,"import");decorate(pasteReport,"copy");
  readReport.Width=128;pasteReport.Width=166;readReport.Height=pasteReport.Height=missed.Height=32;
  top.Controls.AddRange(new Control[]{readReport,pasteReport,missed});
 }else{
  var reportMenu=new Button{Text=F("Raporlar","Reports","Berichte","Rapports","Отчёты")+"  ▾",BackColor=slate,ForeColor=Color.White,Width=138,Height=32};
  decorate(reportMenu,"tools");top.Controls.Add(reportMenu);
  reportMenu.Click+=(o,e)=>{
   var m=createMenu();
   command(m,"import",readReport.Text,readAction);
   command(m,"copy",pasteReport.Text,pasteAction);
   command(m,"report",missed.Text,reportMissing);
   displayMenu(m,reportMenu);
  };
  win.Disposed+=(s,e)=>{readReport.Dispose();pasteReport.Dispose();missed.Dispose();};
 }
 win.Shown+=(s,e)=>{foreach(DataGridViewColumn c in a.Columns)c.HeaderText=T(c.Name);a.Columns[6].Visible=analysis.reasons.Count>0;a.Columns[6].HeaderText=T("İncele");a.Columns[5].Visible=suggestions.Count>0;a.Columns[5].ToolTipText=F("Çift tıkla ve boş düzeltmeye kopyala","Double-click to copy into empty edit","Doppelklick zum Kopieren","Double-cliquer pour copier","Двойной щелчок для копирования");a.Columns[0].Visible=false;foreach(DataGridViewColumn col in a.Columns)col.ReadOnly=col.Index!=3;a.Columns[4].FillWeight=54;a.Columns[3].DefaultCellStyle.BackColor=Color.FromArgb(24,55,58);a.Columns[3].DefaultCellStyle.ForeColor=mint;
 a.Columns[4].DefaultCellStyle.ForeColor=dim;
 a.CellFormatting+=(sender,args)=>{if(args.ColumnIndex==4&&args.Value is string)args.CellStyle.ForeColor=args.Value.ToString()==T("Hazır")?mint:accent(Result.Warning);};
 a.Columns[6].FillWeight=60;apply();};

 save.Click+=(s,e)=>{
 try{
 if(!a.EndEdit()||!b.EndEdit())throw new Exception(T("Kaydedilemedi. Etiketleri, satır sonlarını ve sözlüğü kontrol et."));win.BindingContext[pageData].EndCurrentEdit();win.BindingContext[dict].EndCurrentEdit();
 persist();
 var next=new Prefs();
 foreach(DataRow r in t.Rows){var v=r[3].ToString().Replace("\r\n","\n");if(!String.IsNullOrWhiteSpace(v))next.edits.Add((string)r[0],v);}
 foreach(DataRow r in dict.Rows){if(r.RowState==DataRowState.Deleted)continue;
 string k=r[0].ToString().Trim(),v=r[1].ToString().Trim();if(k==""&&v=="")continue;
 if(k==""||v==""||next.terms.ContainsKey(k)||k==v)throw new Exception(T("Eksik, aynı veya tekrarlanan terim var."));
 next.terms.Add(k,v);}
 var data=js.Serialize(next);
 writeAtomic(P("taslak.json"),data);win.DialogResult=DialogResult.OK;
 }catch(Exception ex){alert(win,ex.Message);}
 };
 if(win.ShowDialog(this)==DialogResult.OK)run("edit",null);
 }}catch(Exception ex){fail(ex.Message);}
 }
}