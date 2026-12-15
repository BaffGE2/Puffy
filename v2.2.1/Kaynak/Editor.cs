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
 class Row {public string who{get;set;} public string file{get;set;} public int line{get;set;} public string flag{get;set;} public string src{get;set;}public string tr{get;set;}public string id{get;set;}}
 class Prefs {public Dictionary<string,string> edits=new Dictionary<string,string>();public Dictionary<string,string> terms=new Dictionary<string,string>();}
 void editor(){openEditor(false);}
 async void openEditor(bool flagged){
 busy=true;enabled();status.Text=T("Kaynaklar taranıyor…");
 Row[] all=null; Dictionary<string,int[]> places=null;
 DataTable t=null,dict=null;
 try{await System.Threading.Tasks.Task.Run(()=>{
 
 var prefs=File.Exists(P("duzen.json"))?js.Deserialize<Prefs>(File.ReadAllText(P("duzen.json"))):new Prefs();
 var skipped=File.Exists(P("inceleme.json"))?js.Deserialize<Dictionary<string,object>>(File.ReadAllText(P("inceleme.json"))):new Dictionary<string,object>();
 t=new DataTable();foreach(var k in new[]{"ID","İngilizce","Mevcut çeviri","Düzeltmem","Durum"})t.Columns.Add(k);
 all=js.Deserialize<Row[]>(File.ReadAllText(P("katalog.json")));
 places=Enumerable.Range(0,all.Length).GroupBy(i=>all[i].id).ToDictionary(g=>g.Key,g=>g.ToArray());
 foreach(var group in places.Values){
 var item=all[group[0]];
 string v;prefs.edits.TryGetValue(item.id,out v);
 t.Rows.Add(item.id,item.src,item.tr,v,item.flag=="language"?T("Dil kontrolü"):item.flag=="context"||item.flag=="format"?T("İncele"):item.flag=="number"?T("Sayı farkı"):item.flag=="length"?T("Uzun metin"):item.tr!=""?T("Hazır"):skipped.ContainsKey(item.id)?T("İncele"):T("Eksik"));
 }
 dict=new DataTable();dict.Columns.Add(target=="tr"?T("İngilizce tam metin veya Türkçe terim"):"English / "+targetBox.Text);dict.Columns.Add(target=="tr"?T("Tercih edilen Türkçe"):targetBox.Text);
 foreach(var p in prefs.terms)dict.Rows.Add(p.Key,p.Value);
 });status.Text=summary();
 }catch(Exception ex){status.Text=ex.Message;return;}finally{busy=false;enabled();}
 try{
 using(var win=new Form{Text="Puffy    /    "+title.Text,BackColor=ink,Font=Font,StartPosition=FormStartPosition.CenterParent,ClientSize=new Size(960,580),MinimumSize=new Size(800,480)}){
 var tabs=new TabControl{Dock=DockStyle.Fill};
 var find=new TextBox{Width=245};var filter=new ComboBox{Width=155,DropDownStyle=ComboBoxStyle.DropDownList};
 filter.Items.AddRange(new[]{T("Tümü"),T("İncele"),T("Eksik"),T("Hazır"),T("Sayı farkı"),T("Uzun metin"),T("Dil kontrolü"),T("Kalite kontrolü")});filter.SelectedIndex=flagged?7:0;
 var top=new FlowLayoutPanel{Dock=DockStyle.Top,Height=44,Padding=new Padding(6)};
 top.Controls.AddRange(new Control[]{new Label{Text=T("Ara"),Width=95,ForeColor=mint},find,filter});
 var bottom=new FlowLayoutPanel{Dock=DockStyle.Bottom,Height=56,Padding=new Padding(6)};
 var save=new Button{Text=T("Kaydet ve uygula"),Width=180,Height=36,BackColor=mint,FlatStyle=FlatStyle.Flat};
 var help=new Label{Width=570,Height=44,ForeColor=dim};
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
 for(int j=Math.Max(0,i-1);j<=Math.Min(i+1,all.Length-1);j++){
 var x=all[j];if(x.file!=r.file||Math.Abs(x.line-r.line)>80||x.line==0&&j!=i)continue;
 lines.Add((j==i?"▶  ":"    ")+x.who+"   "+x.src+"   →   "+x.tr);
 }}
 context.Lines=lines.ToArray();
 };
 var back=new Button{Text="‹",Width=44,Height=29,ForeColor=Color.Black,BackColor=mint};
 var forward=new Button{Text="›",Width=44,Height=29,ForeColor=Color.Black,BackColor=mint};
 var counter=new Label{ForeColor=dim,Width=118,TextAlign=ContentAlignment.MiddleCenter};
 top.Controls.AddRange(new Control[]{back,counter,forward});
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
 var q=Regex.Replace(find.Text,@"[\[\]*%']",m=>m.Value=="'"?"''":"["+m.Value+"]");
 t.DefaultView.RowFilter="([İngilizce] LIKE '%"+q+"%' OR [Mevcut çeviri] LIKE '%"+q+"%' OR [Düzeltmem] LIKE '%"+q+"%')"+(filter.SelectedIndex==7?" AND Durum<>'"+T("Hazır")+"'":filter.SelectedIndex>0?" AND Durum='"+filter.Text+"'":"");pos=0;if(main)showPage();};
 var delay=new Timer{Interval=320};delay.Tick+=(s,e)=>{delay.Stop();apply();};win.FormClosed+=(s,e)=>delay.Dispose();
 find.TextChanged+=(s,e)=>{delay.Stop();delay.Start();};filter.SelectedIndexChanged+=(s,e)=>apply();tabs.SelectedIndexChanged+=(s,e)=>apply();
 win.Shown+=(s,e)=>{foreach(DataGridViewColumn c in a.Columns)c.HeaderText=T(c.Name);a.Columns[0].Visible=false;foreach(DataGridViewColumn col in a.Columns)col.ReadOnly=col.Index!=3;a.Columns[4].FillWeight=54;a.Columns[3].DefaultCellStyle.BackColor=Color.Lavender;apply();};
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