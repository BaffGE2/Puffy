'use strict'
const fs=require('fs'),c=require('crypto'),path=require('path')
const {read,unpack}=require('./paylas.cjs')
const digest=data=>c.createHash('sha256').update(data).digest('hex')
const fingerprint=rows=>digest(JSON.stringify([...new Set(rows.map(r=>r.id))].sort()))
function sign(packs,key,expires=Date.now()+30*86400000){
 if(key.asymmetricKeyType!=='ed25519')throw Error('Ed25519')
 const entries={}
 for(const bytes of packs){
 const p=JSON.parse(bytes),id=p.catalog+'-'+p.target
 if(!/^[a-f0-9]{64}-(tr|de|fr|ru)$/.test(id)||entries[id]||p.format!=='puffy-pack-1'||bytes.length>33554432)throw Error('Geçersiz veya yinelenen paket')
 entries[id]=digest(bytes)
 }
 const data=JSON.stringify({version:1,expires,entries})
 return JSON.stringify({data,signature:c.sign(null,Buffer.from(data),key).toString('base64')})
}
async function download({base,publicKey},rows,lang){
 const url=new URL(base)
 if(url.protocol!=='http:'||url.hostname!=='127.0.0.1'||url.username||url.password)throw Error('Yalnızca yerel test')
 const key=c.createPublicKey(publicKey)
 async function get(name,max){
 const r=await fetch(new URL(name,url),{redirect:'error',signal:AbortSignal.timeout(15000)})
 if(!r.ok)throw Error('Arşiv HTTP '+r.status)
 let size=0;const chunks=[]
 for await(const b of r.body){size+=b.length;if(size>max)throw Error('Boyut sınırı');chunks.push(b)}
 return Buffer.concat(chunks)
 }
 const {data,signature}=JSON.parse(await get('index.json',1048576))
 if(key.asymmetricKeyType!=='ed25519'||typeof data!=='string'||!c.verify(null,Buffer.from(data),key,Buffer.from(signature,'base64')))throw Error('İmza geçersiz')
 const index=JSON.parse(data)
 if(index.version!==1||!Number.isSafeInteger(index.expires)||index.expires<=Date.now())throw Error('Süre doldu')
 const hash=index.entries[fingerprint(rows)+'-'+lang]
 if(!/^[a-f0-9]{64}$/.test(hash))throw Error('Bu katalog ve dil için paket yok')
 const raw=await get(hash+'.puffypack',33554432)
 if(digest(raw)!==hash)throw Error('Paket değişmiş')
 unpack(JSON.parse(raw),rows,lang)
 return raw
}
module.exports={sign,download,digest}
if(require.main===module)(async()=>{
 const [action,keyFile,out,...files]=process.argv.slice(2)
 if(action==='sign'){
 const bytes=files.map(f=>fs.readFileSync(f))
 const index=sign(bytes,c.createPrivateKey(fs.readFileSync(keyFile)))
 fs.mkdirSync(out,{recursive:true})
 for(const b of bytes)fs.writeFileSync(path.join(out,digest(b)+'.puffypack'),b,{flag:'wx'})
 fs.writeFileSync(path.join(out,'index.json'),index,{flag:'wx'})
 return
 }
 const config=path.resolve(__dirname,'../Veri/arsiv.json')
 if(!fs.existsSync(config))throw Error('Yerel arşiv ayarlanmamış.')
 const raw=await download(read(config),JSON.parse(fs.readFileSync('katalog.json')),process.env.PUFFY_TARGET)
 const name=c.randomUUID()+'.puffypack'
 fs.writeFileSync(name,raw,{flag:'wx'})
 console.log(name)
})().catch(e=>{console.log(e.message);process.exitCode=1})