'use strict'
// Only the generated profile script is managed. Never take a path from a manifest or game.
const fs=require('node:fs'),crypto=require('node:crypto')
const file='OpusV2/opus_episode_tr.rpy',list='puffy-manifest.json'
const hash=data=>crypto.createHash('sha256').update(data).digest('hex')
function check(name,dir=false){
 const stat=fs.lstatSync(name,{throwIfNoEntry:false})
 if(!stat)return false
 if(stat.isSymbolicLink()||!(dir?stat.isDirectory():stat.isFile()))throw Error('Unexpected profile path')
 return true
}
function apply(patch,mode,save){
 const state=check(list)?JSON.parse(fs.readFileSync(list,'utf8')):null
 if(state&&(state.version!==1||state.path!==file||!/^[a-f0-9]{64}$/.test(state.sha256)||typeof state.disabled!=='boolean'))throw Error('Invalid patch manifest')
 const present=check('OpusV2',true)&&check(file)
 const previous=present?fs.readFileSync(file):null
 const digest=present?hash(previous):null
 if(state&&present&&(state.disabled||state.sha256!==digest))throw Error('Modified translation file')
 if(!state&&present&&!previous.toString('utf8').startsWith('init 995 python:\n    _opus2_before = config.say_menu_text_filter'))throw Error('Unknown translation file')
 if(mode==='--disable'){
  if(!state||state.disabled||!present)throw Error('No verified patch')
  // The backup is outside the Ren'Py search path and is never loaded as a script.
  const backup='puffy-'+crypto.randomUUID()+'.rpy.bak'
  fs.renameSync(file,backup)
  try{save(list,JSON.stringify({...state,disabled:true}))}
  catch(error){fs.renameSync(backup,file);throw error}
  return true
 }
 if(state&&state.disabled&&mode!=='--enable')return true
 if(mode==='--enable'&&(!state||!state.disabled))throw Error('No disabled patch')
 const next=JSON.stringify({version:1,path:file,sha256:hash(patch),disabled:false})
 fs.mkdirSync('OpusV2',{recursive:true})
 if(!state&&present&&digest!==hash(patch))fs.writeFileSync('puffy-'+crypto.randomUUID()+'.rpy.bak',previous,{flag:'wx'})
 save(file,patch)
 try{save(list,next)}
 catch(error){
  if(previous)save(file,previous)
  else if(check(file)&&hash(fs.readFileSync(file))===hash(patch))fs.unlinkSync(file)
  throw error
 }
 return false
}
module.exports={apply}
