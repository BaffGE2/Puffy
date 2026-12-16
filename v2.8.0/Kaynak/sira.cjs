'use strict'
const fs=require('fs'),path=require('path')
const {run,read,save,send}=require('./otomatik.cjs')
async function queue(root,targets,request,limit=0){
 const origin=process.cwd(),start=process.env.PUFFY_TARGET||'tr'
 if(!['tr','de','fr','ru','en'].includes(start)||!targets.length||new Set(targets).size!==targets.length||targets.some(t=>!['tr','de','fr','ru'].includes(t)))throw Error('Dil listesi')
 const base=start==='tr'?origin:path.resolve(origin,'../..')
 if(start!=='tr'&&(path.basename(origin)!==start||path.basename(path.dirname(origin))!=='Diller'))throw Error('Profil')
 const stop=path.join(origin,'opus.stop'),progress=path.join(origin,'ilerleme.json')
 const results=[]
 let state='finished',current='',position=0
 const report=r=>save(progress,{...r,batch:current.toUpperCase(),position,size:targets.length,state,results})
 try{
 for(const lang of targets){
 if(fs.existsSync(stop)){state='paused';break}
 current=lang;position++
 const dir=lang==='tr'?base:path.join(base,'Diller',lang)
 fs.mkdirSync(dir,{recursive:true});process.chdir(dir);process.env.PUFFY_TARGET=lang
 state='running';report({message:'Oyun taranıyor'})
 const result=await run(root,limit,rows=>request(rows,lang),0,{stop,report,batch:true})
 const m=read('oyun.json')
 results.push(result.native?{lang,native:true,done:0,total:0,review:0,translated:0}:{lang,done:m.done,total:m.total,review:m.review,translated:result.translated})
 if(result.message||fs.existsSync(stop)){
 state=fs.existsSync(stop)||result.message.startsWith('Duraklat')?'paused':result.message.startsWith('Google kotası')?'quota':'error'
 report({message:result.message||'Duraklatıldı.'});return results
 }
 state='finished'
 }
 report({message:state==='paused'?'Duraklatıldı.':'İşlem tamamlandı.'})
 return results
 }catch(err){
 state='error';report({message:'İşlem durdu.'});throw err
 }finally{process.chdir(origin);process.env.PUFFY_TARGET=start}
}
module.exports=queue
if(require.main===module){
 const key=fs.readFileSync(0,'utf8').trim()
 if(!/^[a-zA-Z0-9+/]{43}=$/.test(key))throw Error('Anahtar')
 queue(process.argv[2],process.argv[3].split(','),rows=>send(rows,key),process.argv[4]==='sample'?10:0).catch(()=>{process.exitCode=1})
}