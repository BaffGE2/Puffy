using System;
using System.Data;
using System.Windows.Forms;
using System.IO;
using System.Collections.Generic;

partial class Opus {
 string expandedId,expandedValue;
 Func<Form,string,MessageBoxButtons,DialogResult> askDraft=(owner,message,buttons)=>
  MessageBox.Show(owner,message,"Puffy",buttons,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button1);
 const string DraftName="editor-taslak.json";
 class EditorDraft {
  public Dictionary<string,string> edits=new Dictionary<string,string>();
  public List<string[]> terms=new List<string[]>();
 }
 static void writeAtomic(string path,string data){
  string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{
   File.WriteAllText(temp,data);
   if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);
  }finally{if(File.Exists(temp))File.Delete(temp);}
 }
 string draftSnapshot(DataTable data,DataTable dictionary,DataGridView lines,DataGridView words){
  var draft=new EditorDraft();
  foreach(DataRow r in data.Rows){
   var value=r[3].ToString();
   if(value.Length>0)draft.edits.Add((string)r[0],value);
  }
  if(lines!=null&&lines.IsCurrentCellInEditMode&&lines.CurrentCell.ColumnIndex==3){
   string id=(string)lines.CurrentRow.Cells[0].Value;
   var value=lines.EditingControl.Text;
   if(value.Length==0)draft.edits.Remove(id);else draft.edits[id]=value;
  }
  if(expandedId!=null){
   if(expandedValue.Length==0)draft.edits.Remove(expandedId);else draft.edits[expandedId]=expandedValue;
  }
  if(words==null||!words.Visible){
   foreach(DataRow r in dictionary.Rows)if(r.RowState!=DataRowState.Deleted)draft.terms.Add(new[]{r[0].ToString(),r[1].ToString()});
  }else foreach(DataGridViewRow r in words.Rows){
   var pair=new[]{Convert.ToString(r.Cells[0].Value),Convert.ToString(r.Cells[1].Value)};
   if(words.IsCurrentCellInEditMode&&words.CurrentRow==r)pair[words.CurrentCell.ColumnIndex]=words.EditingControl.Text;
   if(pair[0]!=""||pair[1]!="")draft.terms.Add(pair);
  }
  return js.Serialize(draft);
 }
 bool recoverDraft(DataTable data,DataTable dictionary){
  string file=P(DraftName);
  if(!File.Exists(file))return true;
  var saved=js.Deserialize<EditorDraft>(File.ReadAllText(file));
  var answer=askDraft(this,F("Uygulanmamış taslak bulundu. Geri yüklensin mi? Hayır seçersen taslak arşivlenir.","Restore the draft? No archives it.","Entwurf laden? Nein archiviert ihn.","Restaurer le brouillon ? Non pour l’archiver.","Восстановить черновик? Нет — архивировать."),MessageBoxButtons.YesNoCancel);
  if(answer==DialogResult.Cancel)return false;
  if(answer==DialogResult.No){File.Move(file,file+"."+DateTime.UtcNow.Ticks+".bak");return true;}
  var ids=new HashSet<string>();
  foreach(DataRow r in data.Rows){
   string id=(string)r[0],v;ids.Add(id);
   r[3]=saved.edits.TryGetValue(id,out v)?v:"";
  }
  foreach(var key in saved.edits.Keys)if(!ids.Contains(key))throw new InvalidDataException(F("Katalog değişti. Taslak korundu.","Catalog changed. Draft kept.","Katalog geändert.","Catalogue modifié.","Каталог изменён."));
  dictionary.Clear();
  foreach(var pair in saved.terms)dictionary.Rows.Add(pair[0],pair[1]);
  return true;
 }
 Action installDraft(Form win,DataTable data,DataTable dictionary,DataGridView lines,DataGridView words,string initial,Action<bool,bool> showDraft){
  var timer=new Timer{Interval=1200};
  string caption=win.Text,previous=File.Exists(P(DraftName))?File.ReadAllText(P(DraftName)):initial;
  Func<string> persist=()=>{
   string current=draftSnapshot(data,dictionary,lines,words);
   if(current!=previous){
    if(current==initial)File.Delete(P(DraftName));else writeAtomic(P(DraftName),current);
    previous=current;
   }
   showDraft(current!=initial,false);
   win.Text=caption+(current==initial?"":"   •   "+F("Taslak kaydedildi","Draft saved","Entwurf gespeichert","Brouillon enregistré","Черновик сохранён"));
   return current;
  };
  timer.Tick+=(s,e)=>{try{persist();}catch(Exception ex){showDraft(true,true);win.Text=caption+"   ⚠ "+ex.Message;}};
  win.Shown+=(s,e)=>timer.Start();
  win.FormClosed+=(s,e)=>timer.Dispose();
  win.FormClosing+=(s,e)=>{
   if(win.DialogResult==DialogResult.OK)return;
   try{
    if(persist()==initial)return;
    var result=askDraft(win,F("Değişiklikler oyuna uygulanmadı. Taslak saklanarak çıkılsın mı?","Close and keep the unapplied draft?","Schließen und Entwurf behalten?","Fermer et garder le brouillon ?","Закрыть и сохранить черновик?"),MessageBoxButtons.YesNo);
    e.Cancel=result!=DialogResult.Yes;
   }catch(Exception ex){e.Cancel=true;alert(win,ex.Message);}
  };
  return ()=>{persist();};
 }
}
