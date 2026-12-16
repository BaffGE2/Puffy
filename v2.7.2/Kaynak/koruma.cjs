'use strict'
const fs=require('fs'), path=require('path'), crypto=require('crypto')
const characters='karakterler.json'
function valid(name,obj){
 if(name===characters)return Array.isArray(obj)&&obj.every(r=>r&&typeof r.speaker==='string'&&typeof r.listener==='string'&&['auto','formal','informal'].includes(r.tone)&&typeof r.style==='string'&&typeof r.file==='string'&&Number.isInteger(r.from)&&Number.isInteger(r.to)&&r.from>=0&&r.to>=0&&(!r.to||r.to>=r.from))
 return !!obj&&typeof obj==='object'&&!Array.isArray(obj)
}
const names=['tr.json','duzen.json','inceleme.json','opus.pending.json','yeni.json',characters]
const dir='Yedekler'
function snapshot(){
 const files={}
 for(const name of names)if(fs.existsSync(name)){
 const raw=fs.readFileSync(name,'utf8').replace(/^\uFEFF/,'')
 const obj=JSON.parse(raw)
 if(!valid(name,obj))throw Error('Geçersiz profil')
 files[name]=obj
 }
 if(!files['tr.json'])return
 if(!Object.hasOwn(files,characters))files[characters]=null
 const payload=JSON.stringify(files)
 const hash=crypto.createHash('sha256').update(payload).digest('hex')
 fs.mkdirSync(dir,{recursive:true})
 const archives=fs.readdirSync(dir).filter(n=>/^\d{13}-[a-f0-9]{64}\.json$/.test(n)).sort()
 if(archives.at(-1)?.includes(hash)&&fs.readFileSync(path.join(dir,archives.at(-1)),'utf8')===payload)return
 const target=path.join(dir,Date.now()+'-'+hash+'.json')
 const temp=target+'.'+process.pid+'.tmp'
 fs.writeFileSync(temp,payload,{flag:'wx'})
 fs.renameSync(temp,target)
 for(const old of archives.slice(0,Math.max(0,archives.length-9)))fs.unlinkSync(path.join(dir,old))
}
async function cooldown(minutes,report,wait=ms=>new Promise(resolve=>setTimeout(resolve,ms)),now=Date.now){
 const end=now()+minutes*60000
 let last=0
 while(now()<end){
 if(fs.existsSync('opus.stop'))return false
 const remaining=Math.ceil((end-now())/60000)
 if(last!==remaining){report(remaining);last=remaining}
 await wait(1000)
 }
 return !fs.existsSync('opus.stop')
}
module.exports={snapshot,cooldown,valid,names,characters}
