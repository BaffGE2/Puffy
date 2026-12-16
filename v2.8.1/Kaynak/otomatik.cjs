'use strict'
const fs=require('fs'),cp=require('child_process'),crypto=require('crypto')
const read=f=>JSON.parse(fs.readFileSync(f,'utf8').replace(/^\uFEFF/,''))
function save(f,v){const temp=f+'.'+process.pid+'.tmp';fs.writeFileSync(temp,JSON.stringify(v));fs.renameSync(temp,f)}
const delay=ms=>new Promise(r=>setTimeout(r,ms))
function good(src,v){
 const marks=s=>JSON.stringify(s.match(/\[[^\]]+\]|\{[^}]+\}|\n|%|[\[\]{}\\]/g)||[])
 return typeof v==='string'&&v.trim()&&v!==src&&v.length<=src.length*5+100&&!/[\r\x00-\x09\uFFFD]/.test(v)&&marks(src)===marks(v)
}
const {snapshot,cooldown}=require('./koruma.cjs')
async function run(root,limit,request,retries=0,options={}){
 snapshot()
 const build=(...args)=>cp.execFileSync(process.execPath,[require('path').join(__dirname,'game.cjs'),root,...args],{windowsHide:true,stdio:'pipe'})
 const pending='opus.pending.json',review='inceleme.json'
 const skipped=fs.existsSync(review)?read(review):{}
 let buffer=fs.existsSync(pending)?read(pending):{}
 function flush(){
 const memory=read('tr.json')
 for(const id of Object.keys(buffer))if(Object.hasOwn(memory,id))delete buffer[id]
 if(Object.keys(buffer).length){save(pending,buffer);build('--google',pending);buffer={};save(pending,buffer)}
 }
 let translated=0
 const report=(message,done=0,total=0,eta=0,state='running')=>(options.report||((r)=>save('ilerleme.json',r)))({state,message,done,total,eta,translated,review:Object.keys(skipped).length})
 report('Oyun taranıyor')
 build()
 const meta=read('oyun.json')
 if(meta.lang&&options.batch)return {message:'',translated:0,left:0,native:true}
 if(!meta.lines||meta.lang)throw Error('Çevrilebilir metin bulunamadı')
 flush()
 const pendingIds=new Set(read('Opus-Paket.opus').map(x=>x.id))
 for(const id of Object.keys(skipped))if(!pendingIds.has(id))delete skipped[id]
 save(review,skipped)
 let queue=read('Opus-Paket.opus').filter(x=>!Object.hasOwn(skipped,x.id))
 if(limit)queue=queue.slice(0,limit)
 const start=Date.now(),total=queue.length
 let done=0,message='',state='finished'
 try{
 while(done<total){
 if(fs.existsSync(options.stop||'opus.stop')){state='paused';message='Duraklatıldı. Devam etmek için yeniden başlat.';break}
 const part=queue.slice(done,done+12)
 report('Çeviri devam ediyor',done,total,done?Math.round((Date.now()-start)*(total-done)/done/1000):0)
 const inputs=part.map(x=>prepare(x.text,require('path').basename(process.cwd())==='NoMoreMoney'||process.env.PUFFY_NMM==='1'))
 const res=await request(inputs.map(x=>x.input))
 if(!res||(res.stop!==undefined&&typeof res.stop!=='boolean'))throw Error('Yanıt geçersiz')
 if(!Array.isArray(res.out)||res.out.length>part.length||(!res.stop&&res.out.length!==part.length))throw Error('Yanıt geçersiz')
 for(const [idx,raw] of res.out.entries()){
 const v=inputs[idx].restore(raw)
 const r=queue[done++]
 if(good(r.text,v)){buffer[r.id]=v;translated++}
 else skipped[r.id]={source:r.text,reason:v===r.text?'Aynı metin':'Biçim denetimi'}
 }
 save(pending,buffer);save(review,skipped)
 if(Object.keys(buffer).length>=84)flush()
 if(res.stop&&done<total&&retries>0){
 flush();snapshot()
 const minutes=retries===2?30:60
 retries--
 const resume=await cooldown(minutes,n=>report('Google kotası veya hizmet sınırı. '+n+' dk sonra yeniden denenecek.',done,total,n*60))
 if(!resume){state='paused';message='Duraklatıldı.';break}
 continue
 }
 if(res.stop&&done<total){state='quota';message='Google kotası veya hizmet sınırı. Daha sonra devam et.';break}
 if(done<total)await delay(500)
 }
 }catch(e){state='error';message=e.code==='PUFFY_LANGUAGE'?e.message:'Bağlantı veya Google erişim hatası. Daha sonra devam et.'}
 finally{flush();snapshot()}
 const left=read('Opus-Paket.opus').length
 report((message||'İşlem tamamlandı.')+' Kalan '+left+' • İnceleme '+Object.keys(skipped).length,done,total,0,state)
 return {message,translated,left,state}
}
module.exports={run,good,read,save}
const endpoint=fs.existsSync(require('path').join(__dirname,'../Veri/google.txt'))?fs.readFileSync(require('path').join(__dirname,'../Veri/google.txt'),'utf8').trim():''
async function send(rows,key){
 const target=process.env.PUFFY_TARGET||'tr'
 if(!/^https:\/\/script\.google\.com\/macros\/s\/[a-zA-Z0-9_-]+\/exec$/.test(endpoint))throw Error('Google adresi geçersiz')
 const sign=x=>crypto.createHmac('sha256',key).update(x).digest('base64')
 const nonce=crypto.randomBytes(16).toString('hex')
 const body=JSON.stringify({rows,time:Date.now(),nonce,target})
 const res=await fetch(endpoint,{method:'POST',body:JSON.stringify({body,sig:sign(body)}),headers:{'Content-Type':'application/json'},signal:AbortSignal.timeout(100000)})
 if(!res.ok)throw Error('HTTP')
 const reply=await res.json()
 if(typeof reply.body!=='string'||reply.sig!==sign(reply.body))throw Error('İmza doğrulanamadı')
 const obj=JSON.parse(reply.body)
 if(obj.nonce!==nonce)throw Error('Oturum eşleşmedi')
 if((obj.target||'tr')!==target)throw Object.assign(Error('Google bağlantısı bu dili desteklemiyor. Bridge.gs güncellemesi gerekli.'),{code:'PUFFY_LANGUAGE'})
 return obj.data
}
module.exports.send=send
if(require.main===module){
 const key=fs.readFileSync(0,'utf8').trim()
 const mode=process.argv[3]
 async function main(){
 if(!/^[a-zA-Z0-9+/]{43}=$/.test(key))throw Error('Anahtar okunamadı')
 if(mode==='test'){
 const sample=['Good morning!','Hello [toby!c]!','{i}Call Darlene for the real estate job.{/i}'].map(prepare)
 const r=await send(sample.map(x=>x.input),key)
 r.out=r.out.map((x,i)=>sample[i].restore(x))
 if(r.stop||r.out.length!==3||!r.out[1].includes('[toby!c]')||!r.out[2].includes('{/i}')||r.out[0]==='Good morning!')throw Error('Test başarısız')
 save('ilerleme.json',{state:'connected',message:'İmza doğrulandı • '+r.out.join('   '),done:3,total:3,eta:0})
 }else await run(process.argv[2],mode==='sample'?10:0,rows=>send(rows,key),mode==='all'?2:0)
 }
 main().catch(e=>{save('ilerleme.json',{state:'error',message:'İşlem durdu. '+(e.cause?.code||e.message.split('\n')[0]).slice(0,120),done:0,total:0,eta:0});process.exitCode=1})
}
function prepare(text,special=false){
 // The signed Google bridge preserves original bracketed tokens and title-case names.
 // Russian transliteration makes synthetic uppercase aliases impossible to restore.
 if(process.env.PUFFY_TARGET==='ru')return {input:text,restore:value=>value}
 const names=[]
 const protectedNames={mother:'CHARLOTTE',mom:'CHARLOTTE',mommy:'CHARLOTTE',dad:'ERWIN',father:'ERWIN',sister:'TRIS',sis:'TRIS',bro:'TOBY',brother:'TOBY'}
 const input=text.replace(/\[(?:toby|mother|mom|mommy|dad|father|sister|sis|bro|brother)(?:![cu])?\]|\b(?:Toby|Emma|Charlotte|Darlene|Katrina|Erwin|Tris|Patricia|Lisa|Sheila|Lauren|Beatrice|Cindy)\b/g,s=>{
 const rel=s.slice(1,-1).split('!')[0]
 if(s.startsWith('[')&&!special&&rel!=='toby')return s
 const label=s.startsWith('[')?(protectedNames[rel]||'TOBY'):s.toUpperCase()
 names.push({label,s})
 return label
 })
 function restore(value){
 if(!names.length)return value
 const used=new Set()
 const clean=value.replace(/TOBY|EMMA|CHARLOTTE|DARLENE|KATRINA|ERWIN|TRIS|PATRICIA|LISA|SHEILA|LAUREN|BEATRICE|CINDY/gi,hit=>{
 const match=names.find(n=>!used.has(n)&&n.label===hit.toUpperCase())
 if(!match)return hit
 used.add(match);return match.s
 })
 return used.size===names.length?clean:text
 }
 return {input,restore}
}
module.exports.prepare=prepare