'use strict'
const marks=/\[[^\]]+\]|\{[^}]+\}|\n|%|[\[\]{}\\]/g
const signature=s=>JSON.stringify(s.match(marks)||[])
module.exports=({edits,terms})=>{
 const pairs=Object.entries(terms).sort((a,b)=>b[0].length-a[0].length)
 for(const [a,b] of pairs)if(!a.trim()||!b.trim()||signature(a)!=='[]'||signature(b)!=='[]')throw Error('Sözlükte etiket kullanılamaz')
 const pattern=pairs.length?new RegExp('(?<![\\p{L}\\p{N}_])(?:'+pairs.map(([k])=>k.replace(/[.*+?^${}()|[\]\\]/g,'\\$&')).join('|')+')(?![\\p{L}\\p{N}_])','gu'):null
 return (src,id,tr)=>{
 let v=tr
 if(Object.hasOwn(edits,id))v=edits[id]
 else if(Object.hasOwn(terms,src))v=terms[src]
 else if(pattern&&v)v=v.replace(/\[[^\]]+\]|\{[^}]+\}|[^\[\]{}\n]+/g,x=>/^[\[{]/.test(x)?x:x.replace(pattern,m=>terms[m]))
 if(v!==tr&&(!v.trim()||signature(src)!==signature(v)||/[\r\x00-\x09\uFFFD]/.test(v)))throw Error('Geçersiz düzenleme '+id)
 return v
 }
}
