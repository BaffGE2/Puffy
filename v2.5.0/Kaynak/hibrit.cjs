'use strict'
const fs=require('fs'),path=require('path')
const {model,scene}=require('./yerel.cjs')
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
const words=s=>[...new Set(s.toLowerCase().match(/[a-z']+/g)||[])]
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
function memory(rows,i,edits,lang,w){
 const r=rows[i],samples=[],history=[]
 for(let j=i-1;j>=0&&j>=i-100;j--){
 const a=rows[j]
 if(a.file!==r.file||a.line>=r.line||r.line-a.line>160)break
 if(a.who===r.who&&a.who&&a.who!=="menu"&&history.length<3)history.push(a.src.slice(0,125))
 if(a.who===r.who&&a.who&&a.who!=='menu'&&edits[a.id]&&valid(a.src,edits[a.id]))samples.push([a.src.slice(0,120),edits[a.id].slice(0,140)])
 if(samples.length===2)break
 }
 return {priorVoice:history.reverse(),register:predict(r.src,w),recentApprovedBySpeaker:samples.reverse(),target:lang}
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
function pick(rows,edits,prev){
 const count=new Map()
 for(const r of rows)count.set(r.id,1+(count.get(r.id)||0))
 return rows.map((r,i)=>i).filter(i=>{
 const r=rows[i]
 return !(r.src===r.tr&&/^[A-Z][A-Za-z]+[!?.]*$/.test(r.src)&&r.who!=='menu'&&!r.flag)&&!edits[r.id]&&!prev[r.id]&&count.get(r.id)===1&&r.src.length<=300&&/[A-Za-z]/.test(r.src.replace(/\[[^\]]*\]|\{[^}]*\}/g,""))&&(!r.tr||r.flag||r.tr===r.src)
 }).sort((a,b)=>Number(rows[a].flag==="number")-Number(rows[b].flag==="number")).slice(0,10)
}
const acceptable=(r,v)=>valid(r.src,v)&&v!==r.src&&v!==r.tr&&!(/\bI owe you\b/i.test(r.src)&&/bana|borçlusun|borcundasın/i.test(v))&&!/<\d+>/.test(v)&&!/[<>]/.test(v)&&!/^([a-z]+:|```)/i.test(v)
async function run(dir,lang,home,size){
 if(!Object.hasOwn(langs,lang))throw Error('Dil')
 const file=n=>path.join(dir,n+'.json')
 const read=n=>fs.existsSync(file(n))?JSON.parse(fs.readFileSync(file(n),'utf8').replace(/^\uFEFF/,'')):{}
 const save=(n,obj)=>{fs.writeFileSync(file(n)+'.tmp',JSON.stringify(obj));fs.renameSync(file(n)+'.tmp',file(n))}
 const rows=read('katalog'),edits=read('duzen').edits||{},prev=read('ai-oneri')
 const seen=read('ai-seen'),hash=r=>require('crypto').createHash('sha256').update(JSON.stringify([r.src,r.tr,r.file,r.line,r.who])).digest('hex')
 const skip={}
 for(const r of rows){
 if(seen[r.id]===hash(r))skip[r.id]=true
 else delete prev[r.id]
 if(edits[r.id])delete prev[r.id]
 }
 const ids=pick(rows,edits,skip)
 const w=train()
 save('ai-hitap',{version:1,weights:w})
 const pending=[]
 let added=0
 for(const i of ids){
 const r=rows[i],v=menu(r,lang)||local(r.src,lang)
 if(v){if(acceptable(r,v)){prev[r.id]=v;added++}}else pending.push(i)
 }
 if(pending.length)await model(home,size,async ask=>{
 for(const k of pending){
 const r=rows[k],single={...scene(rows,k),draft:r.tr}
 const v=await ask({single},langs[lang],memory(rows,k,edits,lang,w))
 if(acceptable(r,v)){prev[r.id]=v;added++}
 }
 })
 for(const i of ids)seen[rows[i].id]=hash(rows[i])
 save('ai-oneri',prev)
 save('ai-seen',seen)
 return added
}
module.exports={menu,train,predict,memory,pick,run,acceptable}
if(require.main===module)run(process.cwd(),process.env.PUFFY_TARGET||'tr',process.env.PUFFY_AI_HOME||'C:\\workspace\\PuffyAI',8).then(console.log).catch(e=>{console.log(e.message);process.exitCode=1})