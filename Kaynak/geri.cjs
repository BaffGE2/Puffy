'use strict'
const path=require('path'),fs=require('fs'),crypto=require('crypto'),cp=require('child_process')
const {names,characters,valid}=require('./koruma.cjs')
module.exports=(root,name)=>{
 const match=/^\d{13}-([0-9a-f]{64})\.json$/.exec(name)
 if(!match)throw Error('Invalid name')
 const data=fs.readFileSync(path.join('Yedekler',name))
 if(crypto.createHash('sha256').update(data).digest('hex')!==match[1])throw Error('Invalid digest')
 const files=JSON.parse(data)
 if(!files['tr.json']||Object.keys(files).some(k=>!names.includes(k)||!(k===characters&&files[k]===null)&&!valid(k,files[k])))throw Error('Invalid backup')
 const restoreNames=names.filter(k=>k!==characters||Object.hasOwn(files,k))
 const dir=fs.mkdtempSync(path.resolve('.restore-'))
 const build=cwd=>cp.execFileSync(process.execPath,[path.join(__dirname,'game.cjs'),path.resolve(root)],{cwd,stdio:'pipe',windowsHide:true})
 const originals=new Map()
 function set(n,b){
 if(b===null){if(fs.existsSync(n))fs.unlinkSync(n);return}
 const tmp=path.join(dir,n+'.tmp');fs.writeFileSync(tmp,b);fs.renameSync(tmp,n)
 }
 try{
 for(const [k,v] of Object.entries(files))if(v!==null)fs.writeFileSync(path.join(dir,k),JSON.stringify(v))
 build(dir)
 if(!JSON.parse(fs.readFileSync(path.join(dir,'oyun.json'))).lines)throw Error('Profile')
 require('./koruma.cjs').snapshot()
 for(const n of restoreNames)originals.set(n,fs.existsSync(n)?fs.readFileSync(n):null)
 try{
 for(const n of restoreNames)set(n,files[n]?JSON.stringify(files[n]):null)
 build('.')
 }catch(err){
 for(const [n,b] of originals)set(n,b)
 build('.');throw err
 }
 }finally{fs.rmSync(dir,{recursive:true,force:true})}
}
