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
 var path=Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string;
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
 async void rescan(){
 if(busy)return;string prev=exe;busy=true;enabled();status.Text=T("Taranıyor…");
 try{var paths=await System.Threading.Tasks.Task.Run(()=>library());
 loading=true;games.Clear();list.Items.Clear();foreach(var path in paths)add(path);
 }catch(Exception ex){status.Text=ex.Message;return;}finally{loading=busy=false;enabled();}
 if(games.Count>0)list.SelectedIndex=Math.Max(0,games.IndexOf(prev));else{exe=null;meta=null;enabled();status.Text=T("Ren’Py oyunu bulunamadı. Oyun ekle ile seçebilirsin.");}}
 class SmoothGrid:DataGridView{public SmoothGrid(){DoubleBuffered=true;}}
 class Row {public int scene{get;set;} public int branch{get;set;} public string who{get;set;} public string file{get;set;} public int line{get;set;} public string flag{get;set;} public string src{get;set;}public string tr{get;set;}public string id{get;set;}}
 class Prefs {public Dictionary<string,string> edits=new Dictionary<string,string>();public Dictionary<string,string> terms=new Dictionary<string,string>();}
 void editor(){openEditor(false);}
 async void openEditor(bool flagged,bool aiOnly=false,bool voiceOnly=false){
 busy=true;enabled();status.Text=T("Kaynaklar taranıyor…");
 VoiceAnalysis analysis=new VoiceAnalysis();VoiceStatus aiState=null;
 Dictionary<string,string> suggestions=null;
 Row[] all=null; Dictionary<string,int[]> places=null;
 DataTable t=null,dict=null;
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
 t.Rows.Add(item.id,item.src,item.tr,v,item.flag=="language"?T("Dil kontrolü"):item.flag=="context"||item.flag=="format"?T("İncele"):item.flag=="number"?T("Sayı farkı"):item.flag=="length"?T("Uzun metin"):item.tr!=""?T("Hazır"):skipped.ContainsKey(item.id)?T("İncele"):T("Eksik"),ai??"",analysis.reasons.ContainsKey(item.id)?reasonName(analysis.reasons[item.id]):"");
 }
 dict=new DataTable();dict.Columns.Add(target=="tr"?T("İngilizce tam metin veya Türkçe terim"):"English / "+targetBox.Text);dict.Columns.Add(target=="tr"?T("Tercih edilen Türkçe"):targetBox.Text);
 foreach(var p in prefs.terms)dict.Rows.Add(p.Key,p.Value);
 });status.Text=summary();
 }catch(Exception ex){status.Text=ex.Message;return;}finally{busy=false;enabled();}
 try{
 using(var win=new Form{Text="Puffy    /    "+title.Text,BackColor=ink,Font=Font,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(960,580),MinimumSize=new Size(920,510)}){
 var tabs=new TabControl{Dock=DockStyle.Fill};
 var find=new TextBox{Width=167};var filter=new ComboBox{Width=155,DropDownStyle=ComboBoxStyle.DropDownList};
 filter.Items.AddRange(new[]{T("Tümü"),T("İncele"),T("Eksik"),T("Hazır"),T("Sayı farkı"),T("Uzun metin"),T("Dil kontrolü"),T("Kalite kontrolü")});filter.Items.Add("Puffy AI");filter.Items.Add(voiceTitle());filter.SelectedIndex=voiceOnly?9:aiOnly?8:flagged?7:0;
 var top=new FlowLayoutPanel{Dock=DockStyle.Top,AutoScroll=true,WrapContents=false,Height=53,Padding=new Padding(6)};
 top.Controls.AddRange(new Control[]{new Label{Text=T("Ara"),Width=56,ForeColor=mint},find,filter});
 var bottom=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=56,Padding=new Padding(6)};
 var save=new Button{Text=T("Kaydet ve uygula"),Width=180,Height=36,BackColor=mint,FlatStyle=FlatStyle.Flat};
 var help=new Label{Width=660,Height=44,ForeColor=dim};
 bottom.Controls.AddRange(new Control[]{save,help});
 win.Controls.Add(tabs);win.Controls.Add(top);win.Controls.Add(bottom);
 Func<DataTable,string,DataGridView> grid=(data,name)=>{
 var page=new TabPage(name);tabs.TabPages.Add(page);
 var g=new SmoothGrid{Dock=DockStyle.Fill,DataSource=data,BackgroundColor=slate,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,AllowUserToAddRows=data==dict,AllowUserToDeleteRows=data==dict,RowHeadersWidth=34};
 g.DefaultCellStyle.WrapMode=DataGridViewTriState.True;g.RowTemplate.Height=68;g.DefaultCellStyle.SelectionBackColor=Color.FromArgb(79,66,127);
 page.Controls.Add(g);return g;};
 var pageData=t.Clone();int pos=0;var lookup=t.Rows.Cast<DataRow>().ToDictionary(r=>(string)r[0]);
 pageData.ColumnChanged+=(sender,args)=>{if(args.Column.Ordinal==3&&args.Row.RowState!=DataRowState.Detached)lookup[(string)args.Row[0]][3]=args.ProposedValue;};
 var a=grid(pageData,T("Çeviriler"));var b=grid(dict,T("Oyun sözlüğü"));
 var context=new TextBox{Dock=DockStyle.Bottom,Height=118,Multiline=true,ReadOnly=true,ScrollBars=ScrollBars.Vertical,BackColor=slate,ForeColor=Color.White};
 a.Parent.Controls.Add(context);
 a.SelectionChanged+=(s,e)=>{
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
 lines.Add((j==i?"▶  ":"    ")+x.who+"   "+x.src+"   →   "+x.tr);
 }}
 context.Lines=lines.ToArray();
 };
 var back=new Button{Text="‹",Width=44,Height=29,ForeColor=Color.Black,BackColor=mint};
 var forward=new Button{Text="›",Width=44,Height=29,ForeColor=Color.Black,BackColor=mint};
 var counter=new Label{ForeColor=dim,Width=85,TextAlign=ContentAlignment.MiddleCenter};
 top.Controls.AddRange(new Control[]{back,counter,forward});
 var missed=new Button{Text=F("Listede yok","Unlisted","Fehlt","Absent","Вне списка"),BackColor=slate,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Width=105,Height=30};
 missed.Click+=(s,e)=>feedback(win,new[]{new Row{src="",tr="",id="0000000000000000",file="UI",who="?"}},"");
 var reports=new Button{Text=F("Rapor yaz","Report","Melden","Signaler","Отчёт"),BackColor=slate,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Width=104,Height=30};
 var readReport=new Button{Text=F("Rapor aç","Open report","Öffnen","Ouvrir","Открыть"),BackColor=slate,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Width=114,Height=30};
 top.Controls.AddRange(new Control[]{reports,readReport,missed});
 reports.Click+=(s,e)=>{
 if(a.CurrentRow==null){MessageBox.Show(win,F("Önce bir satır seç.","Select a line first.","Zeile auswählen.","Sélectionne une ligne.","Выбери строку."));return;}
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
 readReport.Click+=(s,e)=>{
 using(var dialog=new OpenFileDialog{Filter="Puffy (*.puffyreport)|*.puffyreport"}){
 if(dialog.ShowDialog(win)!=DialogResult.OK)return;
 try{
 if(new FileInfo(dialog.FileName).Length>524288)throw new InvalidDataException();
 var f=parseFeedback(File.ReadAllText(dialog.FileName),Path.GetFileNameWithoutExtension(exe),target);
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
 MessageBox.Show(win,summary+"\n\n"+F("Düzeltme değişmedi.","No edit applied.","Unverändert.","Aucune modification.","Без изменений."),"Puffy");return;}
 var ask=F("Öneri tüm eşleşmeler için taslağa alınsın mı?","Add suggestion to draft for all matches?","Vorschlag für alle Treffer übernehmen?","Appliquer au brouillon pour toutes les occurrences ?","Добавить предложение в черновик для всех совпадений?");
 if(MessageBox.Show(win,summary+"\n\n"+ask,"Puffy",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes){
 pageData.Rows[0][3]=f.suggestion;lookup[f.id][3]=f.suggestion;
 }
 }catch(Exception){MessageBox.Show(win,F("Rapor geçersiz veya seçili oyun, dil ya da metinle eşleşmiyor.","Invalid report or game, language or source mismatch.","Ungültiger Bericht oder falsches Spiel, Sprache oder Text.","Rapport non valide ou jeu, langue ou texte différents.","Неверный отчёт или другая игра, язык или текст."));}
 }};
 a.CellDoubleClick+=(sender,args)=>{if(args.ColumnIndex!=5||args.RowIndex<0)return;var row=a.Rows[args.RowIndex];string v=Convert.ToString(row.Cells[5].Value);if(v!=""&&String.IsNullOrEmpty(Convert.ToString(row.Cells[3].Value))){row.Cells[3].Value=v;a.EndEdit();}};
 win.Shown+=(s,e)=>{foreach(DataGridViewColumn c in a.Columns)c.HeaderText=T(c.Name);a.Columns[6].Visible=analysis.reasons.Count>0;a.Columns[6].HeaderText=T("İncele");a.Columns[5].Visible=suggestions.Count>0;a.Columns[5].ToolTipText=F("Çift tıkla ve boş düzeltmeye kopyala","Double-click to copy into empty edit","Doppelklick zum Kopieren","Double-cliquer pour copier","Двойной щелчок для копирования");a.Columns[0].Visible=false;foreach(DataGridViewColumn col in a.Columns)col.ReadOnly=col.Index!=3;a.Columns[4].FillWeight=54;a.Columns[3].DefaultCellStyle.BackColor=Color.Lavender;apply();};
 save.Click+=(s,e)=>{
 try{
 a.EndEdit();b.EndEdit();win.BindingContext[pageData].EndCurrentEdit();win.BindingContext[dict].EndCurrentEdit();
 var next=new Prefs();
 foreach(DataRow r in t.Rows){var v=r[3].ToString().Replace("\r\n","\n");if(!String.IsNullOrWhiteSpace(v))next.edits.Add((string)r[0],v);}
 foreach(DataRow r in dict.Rows){if(r.RowState==DataRowState.Deleted)continue;
 string k=r[0].ToString().Trim(),v=r[1].ToString().Trim();if(k==""&&v=="")continue;
 if(k==""||v==""||next.terms.ContainsKey(k)||k==v)throw new Exception("Eksik, aynı veya tekrarlanan terim var.");
 next.terms.Add(k,v);}
 var data=js.Serialize(next);
 File.WriteAllText(P("taslak.json"),data);win.DialogResult=DialogResult.OK;
 }catch(Exception ex){MessageBox.Show(win,ex.Message);}
 };
 if(win.ShowDialog(this)==DialogResult.OK)run("edit",null);
 }}catch(Exception ex){status.Text=ex.Message;}
 }
}