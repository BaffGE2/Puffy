'use strict'
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),assert=require('node:assert/strict')
const {germanIssue}=require('./almanca.cjs'),{scan}=require('./Motor/scan.cjs'),demo=require('./demo.cjs')
const original=process.cwd(),work=fs.mkdtempSync(path.join(require('node:os').tmpdir(),'puffy-de-'))
const profile=code=>path.join(work,code)
const read=(code,name)=>JSON.parse(fs.readFileSync(path.join(profile(code),name+'.json'),'utf8'))
function run(code,what,...args){
 fs.mkdirSync(profile(code),{recursive:true})
 cp.execFileSync(process.execPath,[path.join(__dirname,what+'.cjs'),...args],{cwd:profile(code),stdio:'pipe',windowsHide:true,env:{...process.env,PUFFY_TARGET:code,PUFFY_NMM:'0'}})
}
function put(root,name,data=''){
 const f=path.join(root,name);fs.mkdirSync(path.dirname(f),{recursive:true});fs.writeFileSync(f,data)
}
async function test(){
 assert.equal(germanIssue('Are you here?','Du sind hier?'),'dePerson')
 assert.equal(germanIssue('I owe you.','Du schuldest mir etwas.'),'direction')
 assert.equal(germanIssue('Who?','Ich ich!'),'deRepeat')
 assert.equal(germanIssue('Two hours','2 Stunde'),'deCount')
 assert.equal(germanIssue('Years ago','Vor Jahren ago'),'english')
 assert.equal(germanIssue('A bell rings.','Ein Glocken schlägt zweimal.'),'deCount')
 assert.equal(germanIssue('Then why?','Dann warum bin ich hier?'),'deOrder')
 for(const s of ['Wir sind seit 2 Jahren hier.','Ihr Mann ist hier.','Bist du bereit?','Wir warten 1 Stunde.','Ich habe es nicht gewusst.','Warum bin ich dann hier?','[du sind] {b}Hallo!{/b}'])assert.equal(germanIssue('',s),'',s)
 const before={}
 for(const lang of ['tr','ru','de']){
  run(lang,'demo','scan');run(lang,'demo','translate')
  const rows=read(lang,'katalog'),m=read(lang,'oyun'),map=demo.scenario(lang).translations
  assert.equal(m.done,50);assert.equal(m.total,50);assert.equal(m.warnings,0);assert.equal(rows.length,51)
  assert.equal(rows.filter(r=>r.who==='menu').length,4)
  for(const row of rows){
   assert(row.tr&&row.tr===map.get(row.src))
   assert.deepEqual(row.src.match(/\{[^}]*\}|\[[^\]]*\]|\n/g),row.tr.match(/\{[^}]*\}|\[[^\]]*\]|\n/g))
   if(lang==='de')assert.equal(germanIssue(row.src,row.tr),'',row.tr)
  }
  before[lang]=rows
 }
 assert.equal(new Set(Object.values(before).map(a=>a[0].tr)).size,3)
 const id=before.de.find(x=>x.src==='Check the date.').id
 put(profile('de'),'taslak.json',JSON.stringify({terms:{},edits:{[id]:'Sieh aufs Datum.'}}))
 run('de','game',demo.root,'--edit')
 run('de','demo','translate')
 run('de','game',demo.root,'--disable');assert(read('de','oyun').disabled)
 run('de','demo','scan');assert(read('de','oyun').disabled)
 run('de','game',demo.root,'--enable');assert(!read('de','oyun').disabled)
 assert.equal(read('de','katalog').filter(x=>x.id===id&&x.tr==='Sieh aufs Datum.').length,2)
 for(const lang of ['tr','ru'])assert.deepEqual(read(lang,'katalog'),before[lang])
 const game=path.join(work,'game')
 put(game,'tl/German/common.rpy')
 put(game,'compiled.rpyc')
 assert.equal(scan(game,'de').info.lang,'')
 run('de','game',game);assert.equal(read('de','oyun').lines,0)
 for(const [folder,lang] of [['de_DE','de'],['russian','ru'],['turkish','tr'],['french','fr']]){
  put(game,'tl/'+folder+'/scene.rpyc');put(game,'tl/'+folder+'/scene.rpy')
  const info=scan(game,lang).info
  assert.equal(info.lang,folder);assert.equal(info.nativeCount,1)
 }
 assert.equal(scan(game,'en').info.lang,'')
 for(const ver of [2,3]){
  const at=path.join(work,'archive'+ver),name=Buffer.from('tl/German/story.rpyc')
  const index=Buffer.concat([Buffer.from([85,name.length]),name,Buffer.from([93,75,48,75,0])])
  const header=Buffer.from(('RPA-'+ver+'.0 '+(48).toString(16).padStart(16,'0')+(ver===3?' 00000000':'')+'\n').padEnd(48))
  put(at,'data.rpa',Buffer.concat([header,require('node:zlib').deflateSync(index)]))
  assert.equal(scan(at,'de').info.lang,'German');assert.equal(scan(at,'tr').info.lang,'')
 }
 // A frame can start immediately before or after the memo opcode.
 for(const before of [true,false]){
  const at=path.join(work,'frame'+before),name=Buffer.from('tl/german/act2.rpyc')
  const tail=Buffer.from([...(before?[148]:[]),93,148,75,48,75,0])
  const frame=Buffer.alloc(9);frame[0]=149;frame.writeBigUInt64LE(BigInt(tail.length),1)
  const index=Buffer.concat([Buffer.from([140,name.length]),name,Buffer.from(before?[]:[148]),frame,tail])
  const header=Buffer.from('RPA-3.0 0000000000000030 00000000\n'.padEnd(48))
  put(at,'language.rpa',Buffer.concat([header,require('node:zlib').deflateSync(index)]))
  assert.equal(scan(at,'de').info.nativeCount,1)
 }
 const batch=path.join(work,'batch')
 put(batch,'game/start.rpy','label start:\n    "Something won the race yesterday!"')
 put(batch,'game/tl/german/story.rpyc')
 process.chdir(batch);process.env.PUFFY_TARGET='tr'
 const calls=[]
 const results=await require('./sira.cjs')(path.join(batch,'game'),['de','tr'],(rows,lang)=>{calls.push(lang);return {out:rows.map(()=>'Dün yarışı bir şey kazandı!')}})
 assert.equal(results[0].native,true);assert.equal(results[1].done,1);assert.deepEqual(calls,['tr'])
 console.log('PASS three offline languages, German QA, edits, disable, native loose and archived packs, mixed queue')
}
test().catch(e=>{console.error(e);process.exitCode=1}).finally(()=>{process.chdir(original);fs.rmSync(work,{recursive:true,force:true})})
