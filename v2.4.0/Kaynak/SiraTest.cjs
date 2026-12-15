'use strict'
const fs=require('fs'),os=require('os'),path=require('path'),assert=require('assert/strict')
const queue=require('./sira.cjs')
const tmp=fs.mkdtempSync(path.join(os.tmpdir(),'puffy24-')),root=path.join(tmp,'game')
fs.mkdirSync(root)
fs.writeFileSync(path.join(root,'start.rpy'),'label start:\n    e "Good morning [user]!"\n    e "Look at this!"')
const origin=path.join(tmp,'Diller','fr')
fs.mkdirSync(origin,{recursive:true})
process.chdir(origin)
process.env.PUFFY_TARGET='fr'
const report=()=>JSON.parse(fs.readFileSync('ilerleme.json'))
const fake=(rows,lang)=>({out:rows.map(s=>lang+' '+s)})
;(async()=>{
 await assert.rejects(queue(root,['../'],fake))
 await queue(root,['de','fr'],(rows,l)=>{fs.writeFileSync(path.join(origin,'opus.stop'),'1');return fake(rows,l)})
 assert.equal(report().state,'paused')
 assert(!fs.existsSync('oyun.json'))
 fs.unlinkSync('opus.stop')
 const langs=['tr','de','fr','ru']
 await queue(root,langs,fake)
 assert.equal(process.cwd(),origin)
 assert.equal(process.env.PUFFY_TARGET,'fr')
 assert.equal(report().state,'finished')
 for(const l of langs){
 const dir=l==='tr'?tmp:path.join(tmp,'Diller',l)
 const rows=JSON.parse(fs.readFileSync(path.join(dir,'katalog.json')))
 assert.equal(rows.find(x=>x.src.includes('morning')).tr,l+' Good morning [user]!')
 }
 let calls=0
 await queue(root,langs,()=>{calls++})
 assert.equal(calls,0)
 fs.appendFileSync(path.join(root,'start.rpy'),'\n    e "One more line!"')
 await queue(root,langs,()=>({stop:true,out:[]}))
 assert.equal(report().state,'quota')
 await queue(root,langs,()=>{throw Error('offline')})
 assert.equal(report().state,'error')
 console.log('PASS queue, stop, resume, cache, isolation, quota, network errors')
})()