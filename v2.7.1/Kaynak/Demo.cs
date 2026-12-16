using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Text.RegularExpressions;
partial class Opus {
 static readonly string demoFile=H("Kaynak/Demo/LastFerry.demo");
 bool isDemo{get{return exe==demoFile;}}
 int priorTarget;
 string demoStatus(){
  return meta.done==meta.total
   ?F("Önizlemeyi aç. İki farklı sonu dene veya bir satırı düzenle.","Preview both endings or edit a line.","Beide Enden ansehen oder eine Zeile bearbeiten.","Essaie les deux fins ou modifie une ligne.","Проверь обе концовки или измени строку.")
   :F("Örnek hikâye • İngilizce → Türkçe. Hazır karşılıklarla dene. İnternet ve anahtar gerekmez.","English → Turkish sample. Preset translations, no network or key.","Englisch → Türkisch. Offline-Demo ohne Schlüssel.","Démo anglais → turc, sans Internet ni clé.","Английский → турецкий. Демо без сети и ключа.");
 }
 class Choice {public int line{get;set;} public string next{get;set;}}
 class Segment {public int[] lines{get;set;} public Choice[] options{get;set;} public string next{get;set;}}
 void previewDemo(){
  var rows=js.Deserialize<Row[]>(File.ReadAllText(P("katalog.json"))).ToDictionary(x=>x.line);
  var scenes=js.Deserialize<Dictionary<string,Segment>>(File.ReadAllText(P("demo-flow.json")));
  using(var win=new Form{Text="Puffy    /    Son Vapur   •   Last Ferry",Font=Font,BackColor=ink,ForeColor=Color.White,StartPosition=FormStartPosition.CenterParent,Size=new Size(880,550),MinimumSize=new Size(680,455),Padding=new Padding(24)}){
   var bar=new FlowLayoutPanel{Dock=DockStyle.Top,Height=55,WrapContents=false};
   var name=new TextBox{Text="Deniz",MaxLength=24,Width=140,BackColor=slate,ForeColor=Color.White};
   var language=new CheckBox{Text="Türkçe",AutoSize=true,Enabled=!meta.disabled,Checked=meta.done>0&&!meta.disabled,Margin=new Padding(18,5,8,0)};
   var heading=new Label{Text="SON VAPUR     /     LAST FERRY",Width=245,Height=36,ForeColor=mint,Font=new Font("Segoe UI",11,FontStyle.Bold)};
   bar.Controls.AddRange(new Control[]{heading,new Label{Text=F("Adın","Name","Name","Nom","Имя"),ForeColor=dim,Width=65,Height=30},name,language});
   var buttons=new TableLayoutPanel{Dock=DockStyle.Bottom,ColumnCount=2,RowCount=1,Height=76};
   buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
   var who=new Label{Dock=DockStyle.Top,Height=42,Font=new Font("Segoe UI",13,FontStyle.Bold),ForeColor=mint};
   var text=new TextBox{ReadOnly=true,BackColor=slate,ForeColor=Color.White,BorderStyle=BorderStyle.None,ScrollBars=ScrollBars.Vertical,Multiline=true,Dock=DockStyle.Fill,Font=new Font("Segoe UI",18)};
   var panel=new Panel{Dock=DockStyle.Fill,Padding=new Padding(22),BackColor=slate};
   var caption=new Label{Dock=DockStyle.Bottom,Height=45,ForeColor=dim,TextAlign=ContentAlignment.MiddleLeft};
   panel.Controls.Add(text);panel.Controls.Add(who);win.Controls.Add(panel);win.Controls.Add(buttons);win.Controls.Add(caption);win.Controls.Add(bar);
   var first=new Button{Dock=DockStyle.Fill,BackColor=mint,ForeColor=ink,FlatStyle=FlatStyle.Flat,Margin=new Padding(0,6,6,6),UseMnemonic=false};
   var second=new Button{Dock=DockStyle.Fill,BackColor=slate,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Margin=new Padding(6,6,0,6),UseMnemonic=false};
   buttons.Controls.Add(first,0,0);buttons.Controls.Add(second,1,0);
   string key="start";int index=0;
   var history=new Stack<Tuple<string,int>>();
   Func<Row,string> show=row=>readable(language.Checked&&row.tr!=""?row.tr:row.src).Replace("[player_name]",name.Text.Trim()==""?"Deniz":name.Text.Trim()).Replace("\r\n","\n").Replace("\n",Environment.NewLine);
   Action draw=()=>{
    var scene=scenes[key];var line=rows[scene.lines[index]];
    bool end=index==scene.lines.Length-1;
    bool choose=end&&scene.options.Length>0;
    who.Text=line.who=="narrator"?(language.Checked?"Anlatıcı":"Narrator"):System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(line.who);
    text.Text=show(line);
    caption.Text="script.rpy   ·   "+line.line+"     /     "+(language.Checked&&line.tr!=""?"TR":"EN")+"     ·     "+(index+1)+" / "+scene.lines.Length;
    first.Text=choose?show(rows[scene.options[0].line]):end&&scene.next==""?(language.Checked?"Baştan oyna":"Start over"):(language.Checked?"Devam   ›":"Next   ›");
    second.Text=choose?show(rows[scene.options[1].line]):(language.Checked?"‹   Geri":"‹   Back");
    second.Enabled=choose||history.Count>0;
   };
   Action<int> move=button=>{
    var scene=scenes[key];bool last=index==scene.lines.Length-1;
    if(button==1&&(!last||scene.options.Length==0)){
     if(history.Count==0)return;var prev=history.Pop();key=prev.Item1;index=prev.Item2;
    }else{
     history.Push(Tuple.Create(key,index));
     if(!last)index++;
     else{
      key=scene.options.Length>0?scene.options[button].next:scene.next;
      if(key==""){key="start";history.Clear();}index=0;
     }
    }
    draw();
   };
   first.Click+=(s,e)=>move(0);second.Click+=(s,e)=>move(1);
   language.CheckedChanged+=(s,e)=>draw();name.TextChanged+=(s,e)=>draw();
   win.AcceptButton=first;draw();win.ShowDialog(this);
  }
 }
}
