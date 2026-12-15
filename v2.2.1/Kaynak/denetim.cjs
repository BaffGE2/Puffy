'use strict'
const segments=new Map(['en','fr','ru','de','tr'].map(lang=>[lang,new Intl.Segmenter(lang,{granularity:'word'})]))
function words(s,lang){
 const clean=s.replace(/\{[^}]*\}|\[[^\]]*\]/g,' ').normalize('NFC')
 return Array.from(segments.get(lang).segment(clean)).filter(x=>x.isWordLike&&/\p{L}/u.test(x.segment)).map(x=>x.segment.toLocaleLowerCase(lang))
}
const signal=/^(?:my|your|their|what|where|how|this|the|have|are|you|but|don't|can't|with|she|he|his|her|please|let|and|that|why|there|will|would|should|it's|i'm|was|were|they|could|from)$/
module.exports=function check(src,v,lang){
 if(!v||lang==='en')return ''
 const b=words(v,lang)
 if(b.length<3)return ''
 const a=words(src,'en')
 if(lang==='ru'&&b.length>=5&&!/\p{Script=Cyrillic}/u.test(v)&&a.some(x=>signal.test(x)))return 'language'
 const source=' '+a.join(' ')+' '
 for(let i=0;i+2<b.length;i++){
 const group=b.slice(i,i+3)
 if(group.some(x=>signal.test(x))&&source.includes(' '+group.join(' ')+' '))return 'language'
 }
 return ''
}