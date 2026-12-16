'use strict'
const fs=require('fs'),cp=require('child_process'),path=require('path'),crypto=require('crypto')
function version(s){
 const m=/^v?(\d{1,5})\.(\d{1,5})\.(\d{1,5})$/.exec(s)
 return m?m.slice(1).reduce((n,v)=>n*100000+Number(v),0):-1
}
function check(current,release){
 const tag=release.tag_name
 if(release.draft||release.prerelease||version(tag)<=version(current))return
 const name='Puffy-Kurulum-'+tag.replace(/^v/,'')+'.exe'
 const asset=release.assets.find(a=>a.name===name&&/^sha256:[0-9a-f]{64}$/.test(a.digest)&&a.size>0&&a.size<180000000)
 return asset&&{name,tag,digest:asset.digest}
}
if(require.main===module){
 const gh=path.join(process.env.ProgramW6432||process.env.ProgramFiles,'GitHub CLI','gh.exe')
 if(!fs.existsSync(gh)){console.log('unavailable');process.exit(0)}
 const run=(args,timeout=12000)=>cp.execFileSync(gh,args,{cwd:__dirname,timeout,windowsHide:true,stdio:['ignore','pipe','ignore'],env:{...process.env,GH_PROMPT_DISABLED:'1',GH_NO_UPDATE_NOTIFIER:'1',GH_HOST:'github.com'}})
 const repo='BaffGE2/Puffy'
 try{
 const release=JSON.parse(run(['api','repos/'+repo+'/releases/latest']))
 const next=check(process.argv[2],release)
 if(!next)console.log(version(release.tag_name)>=0&&version(release.tag_name)<=version(process.argv[2])?'current':'unavailable')
 if(next){
 const dir=path.resolve(__dirname,'../Guncelleme')
 fs.mkdirSync(dir,{recursive:true})
 const file=path.join(dir,next.name)
 const valid=f=>'sha256:'+crypto.createHash('sha256').update(fs.readFileSync(f)).digest('hex')===next.digest
 if(!fs.existsSync(file)||!valid(file)){
 const tmp=file+'.'+process.pid+'.part'
 try{
 run(['release','download',next.tag,'-R',repo,'-p',next.name,'-O',tmp],120000)
 if(!valid(tmp))throw Error('Digest')
 fs.renameSync(tmp,file)
 }finally{if(fs.existsSync(tmp))fs.unlinkSync(tmp)}
 }
 console.log(next.name)
 }
 }catch{process.exitCode=1}
}
module.exports={check,version}
