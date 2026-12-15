'use strict'
const {local}=require('./kalite.cjs')
function analyze(rows,lang='tr'){
 const groups=new Map()
 for(let i=0;i<rows.length;i++){
 const row=rows[i],s=row.src
 if(!groups.has(s))groups.set(s,{voices:new Set(),votes:new Set()})
 const g=groups.get(s);g.voices.add(row.who)
 const near=rows.slice(Math.max(i-3,0),i+4).filter(x=>x.file===row.file&&x!==row&&Math.abs(x.line-row.line)<45)
 const clean=x=>x.replace(/\{[^}]*\}/g,'').toLowerCase().trim()
 const choices=new Set(near.filter(x=>x.who==='menu').map(x=>clean(x.src)))
 const key=clean(s)
 let v
 if(row.who==='menu'&&['rock','paper','scissors'].includes(key)&&['rock','paper','scissors'].every(x=>x===key||choices.has(x))){
 const word=local('{i}'+key+'{/i}',lang).slice(3,-4)
 v=s.replace(/rock|paper|scissors/i,word)
 }
 if(lang==='tr'&&row.who==='menu'&&/^(ask for proof|say nothing|be a good boy|look while she changes)$/.test(key))v=s.replace(/ask for proof|say nothing|be a good boy|look while she changes/i,local('{i}'+key+'{/i}',lang).slice(3,-4))
 if(lang==='tr'&&/^Deal!$/i.test(s)&&near.some(x=>/\b(agree|deal|bet|promise|win|lose)\b/i.test(x.src)))v='Anlaştık!'
 g.votes.add(v||'')
 }
 return {suggest(s){const g=groups.get(s);return g.votes.size===1?[...g.votes][0]||null:null},
 risk(s,v){const g=groups.get(s)
 if(g.votes.size>1||g.voices.size>1&&s.length<30&&/\b(deal|right|fine|cut|love|dear|honey|sir|miss|rock|bank)\b/i.test(s))return 'context'
 if(lang==='tr'&&(/\b(my cut|your cut)\b/i.test(s)&&/saç/i.test(v)||/^(okay|yes|no|thanks)[.!]?$/i.test(s)&&/aşkım|sevgilim/i.test(v)||g.voices.has('menu')&&/(isteyin|bakın|yapın|söyleyin|gidin|seçin)[.!]?(\{\/i\})?$/i.test(v)))return 'context'
 return ''
 }}
}
module.exports=analyze