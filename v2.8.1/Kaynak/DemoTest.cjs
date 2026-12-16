'use strict'
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),assert=require('node:assert/strict')
const demo=require('./demo.cjs'),original=fs.readFileSync(path.join(demo.root,'script.rpy'))
const work=fs.mkdtempSync(path.join(require('node:os').tmpdir(),'puffy-ferry-'))
const run=(what,...args)=>cp.execFileSync(process.execPath,[path.join(__dirname,what+'.cjs'),...args],{cwd:work,stdio:'pipe',windowsHide:true})
const read=n=>JSON.parse(fs.readFileSync(path.join(work,n+'.json'),'utf8'))
try{
 run('demo','scan')
 const rows=read('katalog'),story=read('demo-flow')
 const lookup=new Map(rows.map(r=>[r.line,r]))
 assert.equal(rows.length,51)
 assert.equal(read('oyun').total,50)
 assert(rows.filter(r=>['mira','efe','ada'].includes(r.who)).length>=30)
 assert.equal(rows.filter(r=>r.who==='menu').length,4)
 assert(rows.some(r=>r.src.includes('\n')))
 let paths=0
 function visit(key,previous){
  assert(!previous.includes(key));const s=story[key]
  assert(s.lines.length>0)
  for(const n of s.lines)assert(lookup.has(n))
  if(s.options.length){
   assert.equal(s.options.length,2)
   for(const opt of s.options){assert.equal(lookup.get(opt.line).who,'menu');visit(opt.next,previous.concat(key))}
  }else if(s.next)visit(s.next,previous.concat(key))
  else{assert.equal(key,'dawn');paths++}
 }
 visit('start',[]);assert.equal(paths,4)
 run('demo','translate')
 const finished=read('oyun'),catalog=read('katalog')
 assert.equal(finished.done,finished.total)
 assert.equal(finished.warnings,0)
 for(const x of catalog)assert.equal(x.tr,demo.scenario().translations.get(x.src))
 const patch=fs.readFileSync(path.join(work,'OpusV2','opus_episode_tr.rpy'),'utf8')
 assert(patch.includes('[player_name]')&&patch.includes('{b}')&&patch.includes('{i}'))
 const id=catalog[0].id
 fs.writeFileSync(path.join(work,'taslak.json'),JSON.stringify({terms:{},edits:{[id]:'Son vapur iskeleden on iki yıl önce ayrıldı.'}}))
 run('game',demo.root,'--edit')
 run('demo','translate')
 assert.equal(read('katalog')[0].tr,'Son vapur iskeleden on iki yıl önce ayrıldı.')
 assert.deepEqual(fs.readFileSync(path.join(demo.root,'script.rpy')),original)
 console.log('PASS demo, four paths, cached edits, tags, offline mock, original intact')
}finally{fs.rmSync(work,{recursive:true,force:true})}
