using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
partial class Opus {
 enum Result {Info,Working,Success,Warning,Error}
 Result level;
 Label noticeTitle;
 Button dismiss;
 readonly Timer hideNotice=new Timer{Interval=6500};
 class Entry{public Result type;public string heading,body,context;}
 readonly List<Entry> events=new List<Entry>();
 static string caption(Result kind){
  switch(kind){
   case Result.Success:return F("Başarılı","Success","Erfolgreich","Terminé","Успешно");
   case Result.Warning:return F("Dikkat","Attention","Hinweis","Attention","Внимание");
   case Result.Error:return F("İşlem başarısız","Operation failed","Fehler","Échec","Ошибка");
   case Result.Working:return F("İşlem sürüyor","In progress","In Bearbeitung","En cours","Выполняется");
   default:return F("Bilgi","Information","Information","Information","Информация");
  }
 }
 static Color accent(Result kind){
  switch(kind){
   case Result.Success:return mint;
   case Result.Warning:return Color.FromArgb(255,202,117);
   case Result.Error:return Color.FromArgb(255,145,156);
   default:return Color.FromArgb(143,201,255);
  }
 }
 static string symbol(Result kind){return kind.ToString().ToLowerInvariant();}
 Color noticeBack(){
  switch(level){
   case Result.Success:return Color.FromArgb(17,52,50);
   case Result.Warning:return Color.FromArgb(57,43,27);
   case Result.Error:return Color.FromArgb(63,32,44);
   default:return Color.FromArgb(22,35,54);
  }
 }
 void noticeSetup(){
  noticeTitle=L("",348,400,508,23,10,dim,true);noticeTitle.Tag=null;
  status=L("",348,423,553,46,10,Color.White);status.Tag=null;status.UseMnemonic=false;
  status.AccessibleRole=AccessibleRole.Alert;
  dismiss=B("",906,397,30,resetNotice,false,"close");dismiss.Height=30;
  hideNotice.Tick+=(s,e)=>resetNotice();
  Disposed+=(s,e)=>hideNotice.Dispose();
 }
 void resetNotice(){
  notify(Result.Info,meta==null?T("Steam oyunlarını otomatik bulurum. Diğer oyunlar için Oyun ekle’ye tıkla."):summary());
 }
 void notify(Result kind,string text,bool record=true){
  if(IsDisposed||Disposing)return;
  hideNotice.Stop();level=kind;
  if(String.IsNullOrWhiteSpace(text))text=caption(kind);
  var shade=noticeBack();
  noticeTitle.BackColor=status.BackColor=dismiss.BackColor=shade;
  var c=accent(level);
  noticeTitle.ForeColor=dismiss.ForeColor=c;
  noticeTitle.Text=caption(kind);status.Text=text;
  dismiss.Visible=kind==Result.Error||kind==Result.Warning||kind==Result.Success;
  dismiss.AccessibleName=F("Bildirimi kapat","Dismiss","Schließen","Fermer","Закрыть");
  tip.SetToolTip(dismiss,dismiss.AccessibleName);
  tip.SetToolTip(status,text);
  if(dismiss.Visible&&record){
   events.Insert(0,new Entry{type=kind,heading=noticeTitle.Text,body=text,context=DateTime.Now.ToString("HH:mm")+"    "+target.ToUpperInvariant()+"    "+pretty(list.Text)});
   if(events.Count>20)events.RemoveAt(20);
   historyButton.ForeColor=c;historyButton.Invalidate();
  }
  if(kind==Result.Success){hideNotice.Start();celebrate();}else hop.Reset();
  Invalidate();
 }
 void ok(string text){notify(Result.Success,text);}
 void warn(string text){notify(Result.Warning,text);}
 void fail(string text){notify(Result.Error,text);}
 void workingNow(string text){notify(Result.Working,text,false);}
 static void alert(Form owner,string text){
  MessageBox.Show(owner,text,"Puffy   /   "+caption(Result.Error),MessageBoxButtons.OK,MessageBoxIcon.Warning);
 }
 void showHistory(){
  historyButton.ForeColor=Color.White;historyButton.Invalidate();
  using(var win=new Form{Text=historyButton.AccessibleName+"  /  Puffy",Font=Font,ClientSize=new Size(645,426),MinimumSize=new Size(510,390),BackColor=ink,ForeColor=Color.White,StartPosition=FormStartPosition.CenterParent,Padding=new Padding(16)}){
   var head=new Label{Dock=DockStyle.Top,Height=39,Text=F("Bu oturumdaki son 20 bildirim","Last 20 notifications this session","Letzte 20 Meldungen dieser Sitzung","20 dernières notifications de la session","Последние 20 уведомлений за сеанс"),ForeColor=dim};
   var details=new TextBox{Multiline=true,ReadOnly=true,Dock=DockStyle.Bottom,Height=90,BorderStyle=BorderStyle.None,BackColor=slate,ForeColor=Color.White,ScrollBars=ScrollBars.Vertical};
   var rows=new ListBox{Dock=DockStyle.Fill,IntegralHeight=false,DrawMode=DrawMode.OwnerDrawFixed,BackColor=panelColor,ItemHeight=49,BorderStyle=BorderStyle.None};
   var history=events.ToArray();
   rows.DrawItem+=(s,e)=>{
    if(e.Index<0)return;
    var item=history[e.Index];int y=e.Bounds.Y;var color=accent(item.type);
    using(var bg=new SolidBrush((e.State&DrawItemState.Selected)!=0?slate:panelColor))e.Graphics.FillRectangle(bg,e.Bounds);
    glyph(e.Graphics,symbol(item.type),12,y+14,20,color);
    var flags=TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine;
    TextRenderer.DrawText(e.Graphics,item.heading+"    ·    "+item.context,Font,new Rectangle(44,y+3,e.Bounds.Width-55,21),color,flags);
    TextRenderer.DrawText(e.Graphics,item.body,Font,new Rectangle(44,y+24,e.Bounds.Width-55,23),Color.White,flags);
   };
   rows.SelectedIndexChanged+=(s,e)=>{if(rows.SelectedIndex>=0)details.Text=history[rows.SelectedIndex].body;};
   win.Controls.Add(rows);win.Controls.Add(head);win.Controls.Add(details);
   foreach(var item in history)rows.Items.Add(item.heading+" "+item.context+" "+item.body);
   if(history.Length>0)rows.SelectedIndex=0;
   else details.Text=F("Henüz bildirim yok.","No notifications yet.","Noch keine Meldungen.","Aucune notification.","Уведомлений пока нет.");
   win.KeyPreview=true;win.KeyDown+=(s,e)=>{if(e.KeyCode==Keys.Escape)win.Close();};
   win.ShowDialog(this);
  }
 }
 static string bridgeError(){return F("Bu hedef dil için Google bağlantısındaki Bridge.gs dosyasını güncelle.","Update Google Bridge.gs for this language.","Google Bridge.gs für diese Sprache aktualisieren.","Actualisez Bridge.gs pour cette langue.","Обновите Google Bridge.gs для этого языка.");}
 static string unknownResult(){return F("İşlem sonucu doğrulanamadı. Tekrar tara.","Result unavailable. Rescan the game.","Ergebnis unbekannt. Erneut scannen.","Résultat inconnu. Relancez l’analyse.","Не удалось проверить результат. Повторите поиск.");}
 void finishTranslation(string mode,State r,bool exitOK){
  if(r!=null&&r.message!=null&&r.message.Contains("Bridge.gs")){fail(bridgeError());return;}
  if(!exitOK||r!=null&&r.state=="error"){fail(T("Bağlantı hatası")+" · "+F("Ayarlar’dan bağlantıyı test et.","Test your connection in Settings.","Verbindung in den Einstellungen testen.","Testez la connexion dans les réglages.","Проверьте подключение в настройках."));return;}
  if(r==null){fail(unknownResult());return;}
  if(r.state=="paused"){warn(T("Duraklatıldı"));return;}
  if(r.state=="quota"){warn(T("Google kotası veya hizmet sınırı"));return;}
  if(mode=="test"){if(r.state=="connected")ok(T("Bağlantı başarılı"));else fail(unknownResult());return;}
  if(r.state!="finished"){fail(unknownResult());return;}
  if(mode=="batch"||mode=="batchSample"){
   if(r.results==null||r.results.Length==0||r.results.Length!=r.size){fail(unknownResult());return;}
   var result=String.Join("   ·   ",r.results.Select(x=>x.lang.ToUpperInvariant()+" "+(x.native?T("Çevrimdışı"):x.done+"/"+x.total)));
   if(r.results.Any(x=>x.review>0||mode=="batch"&&x.done<x.total))warn(result);
   else ok(result);
   return;
  }
  if(meta==null||meta.total==0||mode=="all"&&meta.done<meta.total||r.review>0){warn(F("Bazı metinler eksik. Kalite kontrolünü aç.","Some lines are missing. Open quality review.","Fehlende Texte. Qualitätsprüfung öffnen.","Des textes manquent. Ouvrez le contrôle qualité.","Есть пропуски. Проверьте качество."));return;}
  if(mode=="sample"){ok(F("Deneme tamamlandı.","Sample complete.","Test abgeschlossen.","Essai terminé.","Проба завершена.")+"  +"+r.translated);return;}
  ok(isDemo?F("Demo çevirisi tamamlandı. Önizlemeyi açabilirsin.","Demo translated. Open Preview to play.","Demo übersetzt. Öffne die Vorschau.","Démo traduite. Ouvrez l’aperçu.","Демо переведено. Откройте просмотр."):summary());
 }
 State finalState(){
  try{return js.Deserialize<State>(File.ReadAllText(P("ilerleme.json")));}
  catch(IOException){return null;}catch(ArgumentException){return null;}catch(InvalidOperationException){return null;}
 }
}
