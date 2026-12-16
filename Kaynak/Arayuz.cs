using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

partial class Opus {
 static readonly Color panelColor=Color.FromArgb(22,32,48),activeColor=Color.FromArgb(29,70,73),muted=Color.FromArgb(137,158,184);
 static void glyph(Graphics g,string key,float x,float y,float side,Color color){
  var save=g.Save();
  try{
   g.TranslateTransform(x,y);g.ScaleTransform(side/24f,side/24f);
   g.SmoothingMode=SmoothingMode.AntiAlias;
   using(var pen=new Pen(color,1.85f){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round})
   using(var brush=new SolidBrush(color)){
    Action<int[]> line=xy=>g.DrawLines(pen,Enumerable.Range(0,xy.Length/2).Select(i=>new Point(xy[2*i],xy[2*i+1])).ToArray());
    Action<int,int,int,int> box=(a,b,w,h)=>{using(var p=round(new Rectangle(a,b,w,h),4))g.DrawPath(pen,p);};
    switch(key){
     case "add":g.DrawLine(pen,4,12,20,12);g.DrawLine(pen,12,4,12,20);break;
     case "play":g.FillPolygon(brush,new[]{new Point(6,3),new Point(21,12),new Point(6,21)});break;
     case "pause":g.FillRectangle(brush,5,4,5,16);g.FillRectangle(brush,14,4,5,16);break;
     case "simple":box(3,3,7,7);box(14,3,7,7);box(3,14,7,7);box(14,14,7,7);break;
     case "advanced":line(new[]{2,8,12,3,22,8,12,13,2,8});line(new[]{2,13,12,18,22,13});line(new[]{2,18,12,23,22,18});break;
     case "edit":line(new[]{4,20,5,15,17,3,21,7,9,19,4,20});g.DrawLine(pen,14,6,18,10);g.DrawLine(pen,13,20,21,20);break;
     case "scan":g.DrawEllipse(pen,3,3,13,13);g.DrawLine(pen,15,15,21,21);break;
     case "globe":g.DrawEllipse(pen,2,2,20,20);g.DrawEllipse(pen,8,2,8,20);g.DrawLine(pen,2,12,22,12);break;
     case "game":
      g.DrawBezier(pen,6,6,2,6,0,21,4,20);line(new[]{4,20,9,15,15,15,20,20});g.DrawBezier(pen,20,20,24,21,22,6,18,6);
      g.DrawLine(pen,6,6,18,6);g.DrawLine(pen,6,11,10,11);g.DrawLine(pen,8,9,8,13);g.FillEllipse(brush,15,11,2.4f,2.4f);g.FillEllipse(brush,17,8,2.4f,2.4f);break;
     case "book":line(new[]{12,6,8,4,2,4,2,18,8,18,12,20,16,18,22,18,22,4,16,4,12,6,12,20});break;
     case "tools":box(2,7,20,13);line(new[]{8,7,8,4,16,4,16,7});g.DrawLine(pen,3,12,21,12);g.DrawLine(pen,12,11,12,14);break;
     case "settings":foreach(int j in new[]{5,12,19}){int cx=j==12?16:8;g.DrawLine(pen,3,j,cx-3,j);g.DrawLine(pen,cx+3,j,21,j);g.DrawEllipse(pen,cx-2.5f,j-2.5f,5,5);}break;
     case "bell":g.DrawArc(pen,5,4,14,14,180,180);line(new[]{5,11,5,14,3,17,21,17,19,14,19,11});g.DrawArc(pen,9,17,6,5,15,150);g.DrawLine(pen,12,2,12,4);break;
     case "history":g.DrawArc(pen,3,3,18,18,200,306);line(new[]{2,4,2,10,8,10});line(new[]{12,7,12,12,16,14});break;
     case "working":g.DrawArc(pen,3,3,18,18,190,260);line(new[]{8,8,12,12,12,17});break;
     case "report":box(3,3,18,14);line(new[]{7,17,7,21,12,17});g.DrawLine(pen,7,8,17,8);g.DrawLine(pen,7,12,13,12);break;
     case "copy":box(3,3,13,13);box(8,8,13,13);break;
     case "save":line(new[]{4,3,16,3,21,8,21,21,4,21,4,3});line(new[]{8,21,8,14,17,14,17,21});line(new[]{8,3,8,9,15,9,15,3});break;
     case "import":case "export":
      g.DrawLine(pen,12,3,12,15);line(key=="import"?new[]{7,10,12,15,17,10}:new[]{7,8,12,3,17,8});
      line(new[]{3,15,3,20,21,20,21,15});break;
     case "window":box(2,4,20,16);g.DrawLine(pen,3,9,21,9);break;
     case "ai":line(new[]{10,3,13,10,20,13,13,16,10,23,7,16,1,13,7,10,10,3});g.DrawLine(pen,19,2,19,8);g.DrawLine(pen,16,5,22,5);break;
     case "check":line(new[]{4,12,10,18,21,6});break;
     case "quality":line(new[]{12,2,21,6,20,15,17,19,12,22,7,19,4,15,3,6,12,2});line(new[]{8,12,11,15,16,9});break;
     case "close":g.DrawLine(pen,6,6,18,18);g.DrawLine(pen,6,18,18,6);break;
     case "warning":line(new[]{12,2,23,21,1,21,12,2});g.DrawLine(pen,12,9,12,14);g.FillEllipse(brush,10.8f,16,2.4f,2.4f);break;
     case "error":g.DrawEllipse(pen,2,2,20,20);g.DrawLine(pen,8,8,16,16);g.DrawLine(pen,8,16,16,8);break;
     case "success":g.DrawEllipse(pen,2,2,20,20);line(new[]{7,12,11,16,17,9});break;
     case "translate":line(new[]{3,7,20,7,16,3});line(new[]{21,17,4,17,8,21});break;
     default:g.DrawEllipse(pen,2,2,20,20);g.DrawLine(pen,12,11,12,17);g.FillEllipse(brush,10.7f,6,2.6f,2.6f);break;
    }
   }
  }finally{g.Restore(save);}
 }
 static Bitmap iconBitmap(string key,Color color,int size=18){
  var b=new Bitmap(size,size);using(var g=Graphics.FromImage(b))glyph(g,key,0,0,size,color);return b;
 }
 class ActionButton:Button {
  internal string symbol;
  internal bool selected;
  bool hover;
  internal ActionButton(){UseMnemonic=false;DoubleBuffered=true;}
  protected override void OnMouseEnter(EventArgs e){base.OnMouseEnter(e);hover=true;Invalidate();}
  protected override void OnMouseLeave(EventArgs e){base.OnMouseLeave(e);hover=false;Invalidate();}
  protected override void OnPaint(PaintEventArgs e){
   var g=e.Graphics;var c=Enabled?ForeColor:(symbol=="check"?mint:muted);
   var back=Enabled&&hover?FlatAppearance.MouseOverBackColor:BackColor;
   g.Clear(back);
   float scale=Font.Size/10f;
   int icon=String.IsNullOrEmpty(symbol)?0:(int)(scale*17),gap=icon==0||Text==""?0:(int)(7*scale);
   int width=Math.Max(1,Width-icon-gap-(int)(10*scale));
   var flags=TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine|TextFormatFlags.NoPadding|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis;
   int len=Math.Min(width,TextRenderer.MeasureText(g,Text,Font,new Size(2000,Height),flags).Width);
   int x=(Width-len-icon-gap)/2;
   if(icon>0)glyph(g,symbol,x,(Height-icon)/2,icon,c);
   if(Text.Length>0)TextRenderer.DrawText(g,Text,Font,new Rectangle(x+icon+gap,0,width,Height),c,flags);
   if(selected)using(var brush=new SolidBrush(mint))g.FillRectangle(brush,Width/4,Height-Math.Max(2,(int)(2*scale)),Width/2,Math.Max(2,(int)(2*scale)));
   if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(ClientRectangle,-5,-5),c,back);
  }
 }
 static void setIcon(Button b,string icon){var item=(ActionButton)b;item.symbol=icon;item.Invalidate();}
 static void decorate(Button b,string key){
  b.Image=iconBitmap(key,b.ForeColor,16);b.TextImageRelation=TextImageRelation.ImageBeforeText;
  b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=0;b.UseMnemonic=false;b.Cursor=Cursors.Hand;
  b.Disposed+=(s,e)=>{if(b.Image!=null)b.Image.Dispose();};
 }
 class WorkspaceTabs:TabControl {
  public WorkspaceTabs(){SetStyle(ControlStyles.UserPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.AllPaintingInWmPaint,true);}
  protected override void OnSelectedIndexChanged(EventArgs e){base.OnSelectedIndexChanged(e);Invalidate();}
  protected override void OnPaint(PaintEventArgs e){
   e.Graphics.Clear(ink);
   for(int i=0;i<TabCount;i++){
    var r=GetTabRect(i);
    OnDrawItem(new DrawItemEventArgs(e.Graphics,Font,r,i,i==SelectedIndex?DrawItemState.Selected:DrawItemState.None));
    if(i==SelectedIndex&&Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(e.Graphics,Rectangle.Inflate(r,-3,-3),mint,activeColor);
   }
  }
 }
 static void tabStyle(TabControl tabs){
  tabs.DrawMode=TabDrawMode.OwnerDrawFixed;tabs.SizeMode=TabSizeMode.Fixed;tabs.ItemSize=new Size(197,36);
  tabs.DrawItem+=(s,e)=>{
   var r=e.Bounds;bool active=e.Index==tabs.SelectedIndex;
   using(var b=new SolidBrush(active?activeColor:slate))e.Graphics.FillRectangle(b,r);
   glyph(e.Graphics,e.Index==0?"translate":"book",r.X+14,r.Y+9,17,active?mint:dim);
   TextRenderer.DrawText(e.Graphics,tabs.TabPages[e.Index].Text,tabs.Font,new Rectangle(r.X+39,r.Y,r.Width-43,r.Height),active?mint:Color.White,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix|TextFormatFlags.EndEllipsis);
  };
 }
 bool advanced;
 Button simpleView,advancedView,settingsButton,historyButton,quickLang,quickAI,quickBackup;
 Label viewCaption;
 readonly ToolTip tip=new ToolTip{AutoPopDelay=12000};
 void switchView(bool value){
  advanced=value;viewState();
  try{Directory.CreateDirectory(H("Veri"));writeAtomic(H("Veri/view.txt"),advanced?"advanced":"simple");}
  catch(Exception){warn(F("Görünüm tercihi kaydedilemedi.","View preference not saved.","Ansicht nicht gespeichert.","Vue non enregistrée.","Вид не сохранён."));}
 }
 void viewState(){
  if(simpleView==null)return;
  simpleView.Text=F("Sade","Simple","Einfach","Simple","Простой");
  advancedView.Text=F("Gelişmiş","Advanced","Erweitert","Avancé","Расширенный");
  foreach(var b in new[]{simpleView,advancedView}){
   bool current=advanced==(b==advancedView);
   ((ActionButton)b).selected=current;b.BackColor=current?activeColor:panelColor;b.ForeColor=current?mint:dim;
   b.FlatAppearance.MouseOverBackColor=current?activeColor:slate;b.Invalidate();
  }
  more.Text=F("Araçlar","Tools","Werkzeuge","Outils","Инструменты");
  settingsButton.Text=F("Ayarlar","Settings","Einstellungen","Réglages","Настройки");
  var historyName=F("Bildirimler","Notifications","Mitteilungen","Notifications","Уведомления");
  historyButton.AccessibleName=historyName;tip.SetToolTip(historyButton,historyName);
  viewCaption.Text=F("Arayüz dili","Display language","Anzeigesprache","Langue de l’interface","Язык интерфейса");
  bool can=availableForTranslation();
  quickLang.Visible=quickAI.Visible=quickBackup.Visible=advanced;
  quickLang.Enabled=quickAI.Enabled=quickBackup.Enabled=can&&!busy;
  if(!can&&meta!=null)quickLang.Visible=quickAI.Visible=quickBackup.Visible=false;
  quickLang.Text=isDemo?F("Karakterler","Characters","Figuren","Personnages","Персонажи"):F("Çok dilli çeviri","Multi-language","Mehrere Sprachen","Multilingue","Несколько языков");
  quickAI.Text=F("Yapay zekâ","AI tools","KI-Werkzeuge","Outils IA","Инструменты ИИ");
  quickBackup.Text=T("Yedekler");
  setIcon(quickLang,isDemo?"report":"globe");
  positionActions();
 }
 void positionActions(){
  if(historyButton==null)return;
  int y=advanced&&quickLang.Visible?550:527;
  foreach(var b in new[]{simpleView,advancedView,more,settingsButton,historyButton})b.Top=offsetY+(int)Math.Round(y*zoom);
  bool single=target=="en"||meta!=null&&!String.IsNullOrEmpty(meta.lang);
  play.SetBounds(offsetX+(int)Math.Round((single?289:738)*zoom),play.Top,(int)Math.Round((single?657:208)*zoom),play.Height);
  using(var p=round(play.ClientRectangle,(int)(12*zoom)))play.Region=new Region(p);
 }
 void createViews(){
  try{advanced=File.ReadAllText(H("Veri/view.txt")).Trim()=="advanced";}catch(IOException){}catch(UnauthorizedAccessException){}
  simpleView=B("",289,550,121,()=>switchView(false),false,"simple");
  advancedView=B("",416,550,153,()=>switchView(true),false,"advanced");
  more=B("",590,550,141,menu,false,"tools");
  settingsButton=B("",738,550,154,()=>menuAt(settingsButton,true),false,"settings");
  historyButton=B("",899,550,47,showHistory,false,"bell");
  quickLang=B("",289,492,222,()=>{if(isDemo)voiceSettings();else batchOptions();},false,"globe");
  quickAI=B("",519,492,211,()=>aiMenu(quickAI),false,"ai");
  quickBackup=B("",738,492,208,()=>run("backup",null),false,"history");
  foreach(var b in new[]{quickLang,quickAI,quickBackup}){
   b.Height=40;b.BackColor=panelColor;b.ForeColor=Color.FromArgb(173,210,248);
  }
  FormClosed+=(s,e)=>tip.Dispose();
 }
 class MenuColors:ProfessionalColorTable{
  public override Color ToolStripDropDownBackground{get{return panelColor;}}
  public override Color ImageMarginGradientBegin{get{return panelColor;}}
  public override Color ImageMarginGradientMiddle{get{return panelColor;}}
  public override Color ImageMarginGradientEnd{get{return panelColor;}}
  public override Color MenuItemSelected{get{return activeColor;}}
  public override Color MenuItemBorder{get{return activeColor;}}
  public override Color MenuBorder{get{return slate;}}
  public override Color SeparatorDark{get{return slate;}}
  public override Color SeparatorLight{get{return slate;}}
 }
 static ContextMenuStrip createMenu(){
  var m=new ContextMenuStrip{BackColor=panelColor,ForeColor=Color.White,Font=SystemFonts.MessageBoxFont,ImageScalingSize=new Size(19,19)};
  m.Renderer=new ToolStripProfessionalRenderer(new MenuColors()){RoundedEdges=false};
  return m;
 }
 static void displayMenu(ContextMenuStrip m,Button button){
  if(m.Items.Count==0){m.Dispose();return;}
  foreach(ToolStripItem i in m.Items){
   if(i is ToolStripSeparator)continue;
   i.Padding=new Padding(5,7,10,7);i.ForeColor=Color.White;
   var sub=i as ToolStripMenuItem;
   if(sub!=null&&sub.HasDropDownItems){
    sub.DropDown.Renderer=m.Renderer;sub.DropDown.ForeColor=Color.White;
    foreach(ToolStripItem j in sub.DropDownItems){j.ForeColor=Color.White;j.Padding=new Padding(5,6,9,6);}
   }
   if(i.Image!=null){var image=i.Image;m.Disposed+=(s,e)=>image.Dispose();}
  }
  m.Closed+=(o,e)=>{if(!button.IsDisposed&&button.IsHandleCreated)button.BeginInvoke(new Action(m.Dispose));else m.Dispose();};
  m.Show(button,new Point(0,button.Height),ToolStripDropDownDirection.BelowRight);
 }
 void command(ContextMenuStrip m,string key,string title,Action action){
  m.Items.Add(title,iconBitmap(key,mint),(s,e)=>{if(!busy)try{action();}catch(Exception ex){fail(ex.Message);}});
 }
 void aiMenu(Button anchor){
  var m=createMenu();
  command(m,"report",voiceTitle(),voiceSettings);
  command(m,"quality",F("Hitap ve anlam taraması","Scan tone and meaning","Anrede und Sinn prüfen","Vérifier le registre et le sens","Проверить обращение и смысл"),()=>assist(true,true));
  m.Items.Add(new ToolStripSeparator());
  command(m,"ai",F("Hızlı öneriler • modelsiz","Quick suggestions • no model","Schnellvorschläge ohne Modell","Suggestions sans modèle","Подсказки без модели"),()=>assist(true,false,true));
  command(m,"ai",F("Yerel yapay zekâ önerileri (10)","Local AI suggestions (10)","Lokale KI-Vorschläge (10)","Suggestions IA locales (10)","Локальные подсказки ИИ (10)"),()=>assist(true));
  displayMenu(m,anchor);
 }
 void menu(){menuAt(more,false);}
 void menuAt(Button anchor,bool settingsOnly){
  var m=createMenu();
  if(settingsOnly){
   var sizes=new ToolStripMenuItem(F("Pencere boyutu","Window size","Fenstergröße","Taille de fenêtre","Размер окна"),iconBitmap("window",mint));
   m.Items.Add(sizes);
   command(m,"ai",motionLabel(),toggleMotion);
   foreach(var pair in new[]{new Size(1024,700),new Size(1280,800),new Size(1440,900),new Size(1600,1000),new Size(1920,1080),Size.Empty}){
    var choice=pair;
    sizes.DropDownItems.Add(choice.IsEmpty?F("Ekranı kapla","Maximize","Maximieren","Agrandir","Развернуть"):choice.Width+" × "+choice.Height,null,(o,e)=>{
     fitWindow(this,choice,Screen.FromControl(this).WorkingArea);rememberWindow(this,"main");rememberWindow(this,"editor");
    });
   }
   if(!isDemo){
    command(m,"settings",T("Google ayarları"),settings);
    if(availableForTranslation())command(m,"globe",T("Bağlantıyı test et"),()=>run("test",null));
   }
   command(m,"import",F("Güncellemeleri denetle","Check for updates","Updates prüfen","Rechercher les mises à jour","Проверить обновления"),async()=>await checkUpdate());
   if(updateReady)command(m,"window",T("Güncelleme hazır"),()=>System.Diagnostics.Process.Start(H("Guncelleme")));
  }else{
   command(m,"copy",F("Kayıtlı raporu kopyala","Copy saved report","Bericht kopieren","Copier un rapport","Скопировать сохранённый отчёт"),copySavedReport);
   if(availableForTranslation()){
    m.Items.Add(new ToolStripSeparator());
    if(!isDemo)command(m,"translate",T("10 satır dene"),()=>run("sample",null));
    if(meta.done>0)command(m,"export",F("Test paketi oluştur","Create test pack","Testpaket erstellen","Créer un pack de test","Создать тестовый пакет"),exportPack);
    command(m,"import",T("Çeviri içe aktar"),()=>{using(var d=new OpenFileDialog{Filter=T("Çeviri dosyası")+"|*.puffypack;*.opustr;*.json"})if(d.ShowDialog(this)==DialogResult.OK)run("import",d.FileName);});
    if(File.Exists(H("Veri/arsiv.json")))command(m,"import",F("İmzalı arşivden al","Get signed pack","Signiertes Paket laden","Télécharger le pack signé","Получить подписанный пакет"),()=>assist(false));
    m.Items.Add(new ToolStripSeparator());
    command(m,"history",T("Yedekler"),()=>run("backup",null));
    command(m,"history",T("Yedeği geri yükle"),restore);
    if(meta.done>0||meta.disabled)command(m,meta.disabled?"check":"close",meta.disabled?F("Çeviriyi yeniden uygula","Reapply translation","Übersetzung aktivieren","Réactiver la traduction","Включить перевод"):F("Çeviriyi kaldır","Remove translation","Übersetzung entfernen","Retirer la traduction","Удалить перевод"),togglePatch);
   }
   if(!advanced){
    m.Items.Add(new ToolStripSeparator());
    command(m,"advanced",F("Gelişmiş görünüme geç","Show advanced view","Erweiterte Ansicht","Mode avancé","Расширенный вид"),()=>switchView(true));
   }
  }
  displayMenu(m,anchor);
 }
}
