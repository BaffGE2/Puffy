'use strict'
const fs=require('fs'),path=require('path')
const {alternative}=require('./hitap.cjs')
const {model}=require('./yerel.cjs')
const {stamp,voice,prior,person,analyze,risk,save:store}=require('./karakter.cjs')
const {valid,local}=require('./kalite.cjs')
const langs={tr:'Turkish',de:'German',fr:'French',ru:'Russian'}
// Original training pairs. Labels express likely register, never character identity.
const data=[
 ['Hey buddy, come here!', 'Good morning sir, please come in.'],
 ['Hey bro, wait up!', 'May I come in, professor?'],
 ['Come on, pal!', 'Thank you, madam.'],
 ['I missed you, honey.', "Excuse me, ma'am."],
 ['Thanks, buddy!', 'Sir, may I ask a question?'],
 ['Love you, babe.', 'Good afternoon, doctor.'],
 ['Hey, dude!', 'Thank you, professor.'],
 ['Relax, bro.', 'Welcome, madam.'],
 ['Hey pal, nice work!', 'Excuse me, sir.'],
 ['Good night, honey.', "Yes, ma'am."],
 ['Hey babe, miss me?', 'Good evening, officer.'],
 ['Dude, seriously?', 'May I help you, officer?']
]
const signals=new Set("sir professor madam ma'am doctor officer buddy bro honey babe pal dude".split(' '))
const words=s=>[...new Set(s.replace(/"[^"]*"|“[^”]*”/g,' ').replace(/\{[^}]*\}|\[[^\]]*\]/g,' ').toLowerCase().replaceAll('’',"'").match(/[a-z']+/g)||[])].filter(t=>signals.has(t))
function train(pairs=data){
 const weights=new Map()
 for(let epoch=0;epoch<80;epoch++)for(const pair of pairs)pair.forEach((s,y)=>{
 const tokens=words(s),p=1/(1+Math.exp(-tokens.reduce((t,k)=>t+(weights.get(k)||0),0)))
 for(const k of tokens)weights.set(k,(weights.get(k)||0)+.15*(y-p))
 })
 return Object.fromEntries(weights)
}
function predict(s,w){
 const score=words(s).reduce((t,k)=>t+(Object.hasOwn(w,k)?w[k]:0),0)
 return score>1.1?'formal':score< -1.1?'informal':'unknown'
}
function memory(rows,i,edits,lang,w,rules=[]){
 const r=rows[i]
 return voice(rows,i,edits,lang,person(r)?predict(r.src,w):'unknown',rules)
}
// Learn word substitutions from aligned informal menu examples only.
function learnMenu(){
 const pairs=[['Sağa bakın','Sağa bak'],['Adını söyleyin','Adını söyle'],['Biraz bekleyin','Biraz bekle'],['İzin isteyin','İzin iste'],['Geri dönün','Geri dön'],['Yardım edin','Yardım et'],['Kapıyı açın','Kapıyı aç'],['Onu dinleyin','Onu dinle'],['İçeri girin','İçeri gir'],['Ona sorun','Ona sor']]
 return new Map(pairs.map(pair=>pair.map(s=>s.split(' ').at(-1))))
}
const menuRules=learnMenu()
function menu(r,lang){
 if(lang!=='tr'||r.who!=='menu'||!r.tr||!/^(\{i\})?(look|tell|wait|ask|turn|help|open|listen|enter|go|request)\b/i.test(r.src))return
 const v=r.tr.replace(/(\p{L}+)(?=[.!]?(\{\/i\})?$)/u,(m)=>menuRules.get(m)||m)
 if(v!==r.tr)return v.replace(/^(\{i\})?(\p{L})/u,(_,tag,ch)=>(tag||'')+ch.toLocaleUpperCase('tr'))
}
function pick(rows,edits,prev,reasons={}){
 const count=new Map()
 for(const r of rows)count.set(r.id,1+(count.get(r.id)||0))
 return rows.map((r,i)=>i).filter(i=>{
 const r=rows[i]
 return !(r.src===r.tr&&/^[A-Z][A-Za-z]+[!?.]*$/.test(r.src)&&r.who!=='menu'&&!r.flag&&!local(r.src,'tr'))&&!edits[r.id]&&!prev[r.id]&&count.get(r.id)===1&&r.src.length<=300&&/[A-Za-z]/.test(r.src.replace(/\[[^\]]*\]|\{[^}]*\}/g,""))&&(!r.tr||r.flag||r.tr===r.src||reasons[r.id])
 }).sort((a,b)=>Number(rows[a].flag==="number")+Number(reasons[rows[a].id]==="spelled")-Number(rows[b].flag==="number")-Number(reasons[rows[b].id]==="spelled")).slice(0,10)
}
const acceptable=(r,v)=>valid(r.src,v)&&v!==r.src&&v!==r.tr&&!(/\bI owe you\b/i.test(r.src)&&/bana|borçlusun|borcundasın/i.test(v))&&!/<\d+>/.test(v)&&!/[<>]/.test(v)&&!/^([a-z]+:|```)/i.test(v)
async function run(dir,lang,home,size){
 if(!Object.hasOwn(langs,lang))throw Error('Dil')
 const w=train(),{rows,edits,rules,reasons}=analyze(dir,lang,s=>predict(s,w))
 const {read}=require('./karakter.cjs'),prev=read(dir,'ai-oneri'),seen=read(dir,'ai-seen')
 const save=(k,v)=>store(dir,k,v)
 const versions=rows.map((r,i)=>require('crypto').createHash('sha256').update(JSON.stringify([3,r.src,r.tr,r.file,r.line,r.who,r.scene,r.branch,r.flag,lang,edits[r.id],memory(rows,i,edits,lang,w,rules),prior(rows,i)[0]?.src])).digest('hex'))
 const unique=new Set(),duplicates=new Set()
 for(const r of rows){if(unique.has(r.id))duplicates.add(r.id);unique.add(r.id)}
 for(const id of Object.keys(prev))if(!unique.has(id)||duplicates.has(id))delete prev[id]
 for(const id of Object.keys(seen))if(!unique.has(id)||duplicates.has(id))delete seen[id]
 const skip={}
 for(const [i,r] of rows.entries()){
 if(seen[r.id]===versions[i])skip[r.id]=true
 else delete prev[r.id]
 if(edits[r.id])delete prev[r.id]
 }
 const hasModel=process.env.PUFFY_LITE!=='1'&&fs.existsSync(path.join(home,size+'.gguf'))&&fs.existsSync(path.join(home,'runtime','llama-server.exe'))
 const offline=i=>menu(rows[i],lang)||alternative(rows[i],lang,memory(rows,i,edits,lang,w,rules))||local(rows[i].src,lang)
 if(!hasModel)for(const [i,r] of rows.entries())if(!skip[r.id]&&!offline(i))skip[r.id]=true
 const ids=pick(rows,edits,skip,reasons)
 save('ai-hitap',{version:1,weights:w})
 const pending=[]
 let added=0
 for(const i of ids){
 const r=rows[i],v=offline(i)
 if(v){if(acceptable(r,v)&&!risk(r,v,lang,memory(rows,i,edits,lang,w,rules))){prev[r.id]=v;added++}}else pending.push(i)
 }
 const finished=new Set(ids.filter(i=>!pending.includes(i)))
 const commit=()=>{
 for(const i of finished)seen[rows[i].id]=versions[i]
 save('ai-oneri',prev)
 save('ai-seen',seen)
 save('ai-status',{stamp:stamp(dir),hasModel,added,processed:finished.size})
 }
 try{
 if(pending.length)await model(home,size,async ask=>{
 for(const k of pending){
 const r=rows[k],last=prior(rows,k)[0],single={speaker:r.who,before:last?[last.who,last.src.slice(0,160)]:null,translate:r.src,draft:r.tr}
 const info=memory(rows,k,edits,lang,w,rules)
 const v=await ask({single},langs[lang],info)
 if(acceptable(r,v)&&!risk(r,v,lang,info)){prev[r.id]=v;added++}
 finished.add(k)
 }
 })
 }finally{commit()}
 return added
}
module.exports={menu,train,predict,memory,pick,run,acceptable}
if(require.main===module)run(process.cwd(),process.env.PUFFY_TARGET||'tr',process.env.PUFFY_AI_HOME||'C:\\workspace\\PuffyAI',8).then(console.log).catch(e=>{console.log(e.message);process.exitCode=1})