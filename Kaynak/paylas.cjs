'use strict'
const fs=require('node:fs'),crypto=require('node:crypto'),path=require('node:path')
const hash=value=>crypto.createHash('sha256').update(JSON.stringify(value)).digest('hex')
const limit=32*1024*1024
const signature=s=>JSON.stringify(s.match(/\[[^\]]+\]|\{[^}]+\}|\n|\\%|%[sd]?|[\[\]{}\\]/g)||[])
function transferable(src,v){
 return typeof v==='string'&&!!v.trim()&&v!==src&&v.length<=src.length*5+100&&!/[\r\x00-\x09\uFFFD]/.test(v)&&signature(src)===signature(v)
}
function fingerprint(rows){
 return hash([...new Set(rows.map(r=>r.id))].sort())
}
function create(rows,target){
 if(!['tr','de','fr','ru'].includes(target))throw Error('Geçersiz dil')
 const translations={}
 for(const {src,tr,id} of rows){
 if(!/^[0-9a-f]{16}$/.test(id)||!transferable(src,tr))continue
 translations[id]=tr
 }
 if(!Object.keys(translations).length)throw Error('Aktarılabilir kayıt bulunamadı')
 const data={format:'puffy-pack-1',target,catalog:fingerprint(rows),translations}
 return {...data,digest:hash(data)}
}
function unpack(pack,rows,target){
 if(!pack||pack.format!=='puffy-pack-1'||pack.target!==target||pack.catalog!==fingerprint(rows))throw Error('Oyun sürümü veya dil farklı')
 const {format,catalog,translations}=pack
 if(!translations||typeof translations!=='object'||Array.isArray(translations)||pack.digest!==hash({format,target,catalog,translations}))throw Error('Paket hasarlı')
 const lookup=new Map(rows.map(r=>[r.id,r.src]))
 for(const [id,v] of Object.entries(translations)){
 if(!lookup.has(id)||!transferable(lookup.get(id),v))throw Error('Geçersiz paket satırı')
 }
 return translations
}
function read(file){
 if(fs.statSync(file).size>limit)throw Error('Paket çok büyük')
 return JSON.parse(fs.readFileSync(file,'utf8').replace(/^\uFEFF/,''))
}
function write(file,rows,target){
 if(path.extname(file).toLowerCase()!=='.puffypack')throw Error('Dosya uzantısı')
 const pack=create(rows,target)
 const data=JSON.stringify(pack)
 if(Buffer.byteLength(data)>limit)throw Error('Paket çok büyük')
 // Never overwrite a previous export or an unrelated file.
 const temp=file+'.'+crypto.randomUUID()+'.tmp'
 try{
 fs.writeFileSync(temp,data,{flag:'wx'})
 fs.copyFileSync(temp,file,fs.constants.COPYFILE_EXCL)
 }finally{if(fs.existsSync(temp))fs.unlinkSync(temp)}
 return Object.keys(pack.translations).length
}
module.exports={create,unpack,read,write,signature,transferable}
if(require.main===module){
 const rows=JSON.parse(fs.readFileSync('katalog.json','utf8'))
 console.log(write(process.argv[2],rows,process.env.PUFFY_TARGET||'tr'))
}