const fs=require('fs'),path=require('path'),z=require('zlib')
function read(fd,pos,len){
 if(!Number.isSafeInteger(pos)||pos<0||len<0||len>64000000)throw Error('Arşiv boyutu')
 const b=Buffer.alloc(len)
 if(fs.readSync(fd,b,0,len,pos)!==len)throw Error('Eksik veri')
 return b
}
function* archive(file,info){
 const fd=fs.openSync(file,'r')
 try{
 const [magic,pos,key]=read(fd,0,34).toString().trim().split(' ')
 if(!['RPA-3.0','RPA-2.0'].includes(magic)){info.unsupported++;return}
 const offset=parseInt(pos,16),k=magic==='RPA-2.0'?0:parseInt(key,16)
 const d=z.inflateSync(read(fd,offset,fs.fstatSync(fd).size-offset),{maxOutputLength:128000000})
 for(let i=0;i<d.length-5;i++){
 const short=d[i]===140||d[i]===85||d[i]===67
 if(!short&&![88,84,66].includes(d[i]))continue
 const n=short?d[i+1]:d.readUInt32LE(i+1)
 if(n>1024||!n)continue
 const a=i+(short?2:5),name=d.toString('utf8',a,a+n)
 if(!/\.rpyc?$/i.test(name)||/[\x00-\x1f]/.test(name))continue
 let p=a+n
 function memo(){if(d[p]===113)p+=2;else if(d[p]===114)p+=5;else if(d[p]===148)p++}
 memo();if(d[p++]!==93)continue
 const lang=name.match(/^tl\/(turkish|turkce|türkçe|tr_TR|tr)\//i)
 if(lang){info.lang=lang[1];info.nativeCount++}
 if(name.startsWith('tl/'))continue
 if(name.endsWith('.rpyc')){info.compiled++;continue}
 memo()
 function num(){
 let t=d[p++],size=t===138?d[p++]:({74:4,75:1,77:2})[t]
 if(!size||size>6)throw Error('Dizin')
 let v=d.readUIntLE(p,size);p+=size;return Math.floor(v/4294967296)*4294967296+((v^k)>>>0)
 }
 try{
 const start=num(),len=num()
 if(len>32000000||start+len>offset)throw Error('Boyut')
 yield [name,read(fd,start,len).toString('utf8')]
 }catch(err){info.unsupported++}
 }
 }finally{fs.closeSync(fd)}
}
function scan(root){
 const info={lang:'',nativeCount:0,compiled:0,unsupported:0}
 const files=new Map()
 for(const f of fs.readdirSync(root).filter(x=>/\.rpa$/i.test(x))){
 try{for(const [name,s] of archive(path.join(root,f),info))files.set(name,s)}catch(e){info.unsupported++}
 }
 function walk(base){
 for(const e of fs.readdirSync(base,{withFileTypes:true})){
 if(e.isSymbolicLink())continue
 const full=path.join(base,e.name),name=path.relative(root,full).split(path.sep).join('/')
 if(e.isDirectory()){if(!/^(saves|cache|images|audio|fonts|gui|video|videos)$/i.test(e.name))walk(full);continue}
 if(!/\.rpyc?$/.test(name)||/^(opus_|opus2_)/.test(name))continue
 const match=name.match(/^tl\/(turkish|turkce|türkçe|tr_TR|tr)\//i)
 if(match){info.lang=match[1];info.nativeCount++}
 if(name.startsWith('tl/'))continue
 if(name.endsWith('.rpyc'))info.compiled++
 else if(fs.statSync(full).size<32000000)files.set(name,fs.readFileSync(full,'utf8'))
 }
 }
 walk(root)
 info.sources=files.size
 return {info,files}
}
module.exports={scan}
if(require.main===module)console.log(scan(process.argv[2]).info)
