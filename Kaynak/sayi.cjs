'use strict'
// Presentation equivalences only. Never approve an AI result or change the actual text here.
const {valid}=require('./kalite.cjs')
const {spelled}=require('./karakter.cjs')
const clean=s=>s.replace(/\[[^\]]+\]|\{[^}]+\}/g,'')
const digits=s=>(clean(s).match(/\d+/g)||[]).join(',')
const price=s=>/[$€£₺]|\b(?:usd|eur|tl|try)\b|dolar|lira|\d+k\b/i.test(s)
function currency(s){
 if(/[$]|\bUSD\b|dolar/i.test(s))return 'USD'
 if(/₺|\b(?:TL|TRY)\b|lira/i.test(s))return 'TRY'
 if(/€|\bEUR\b|avro|euro/i.test(s))return 'EUR'
 if(/£|\bGBP\b|sterlin/i.test(s))return 'GBP'
 return ''
}
function equivalent(original,translation){
 // Compare exact display conversions only. Preserve number order, leading zeros and fractions.
 let source=original,translated=translation
 if(/[$€£₺]|\d+k\b/i.test(original)){
  if(currency(original)&&currency(original)!==currency(translation))return false
  if(!currency(original)&&currency(translation))return false
  source=source.replace(/(?<![\d,.])([1-9]\d{0,5})k\b/gi,(_,n)=>n+'000')
   .replace(/(?<![\d,.])[1-9]\d{0,2}(?:,\d{3})+(?!\d|[.,]\d)/g,v=>v.replaceAll(',',''))
  translated=translated.replace(/(?<![\d.,])[1-9]\d{0,2}(?:\.\d{3})+(?!\d|[.,]\d)/g,v=>v.replaceAll('.',''))
 }else if(/\d\s*(?:am|pm)\b/i.test(original)){
  source=source.replace(/(?<![\d:])([1-9]|0[1-9]|1[0-2])(?::([0-5]\d))?\s*(am|pm)\b/gi,
   (_,h,m,ap)=>String(Number(h)%12+(/pm/i.test(ap)?12:0)).padStart(2,'0')+':'+(m||'00'))
  translated=translated.replace(/(?<!\d)([01]\d|2[0-3])[.:]([0-5]\d)(?!\d)/g,'$1:$2')
 }else{
  if(/[\d][:.%/]|[$%€£₺]|(?<!\d)\d+,\d+|\d+(?:st|nd|rd|th)\b/i.test(clean(original))||price(translation))return false
  if(/(?:^|[^\p{L}])(?:yüz|bin|milyon|buçuk)(?!\p{L})/iu.test(clean(translation)))return false
  if(/(?:^|[^\p{L}])(?:on|yirmi|otuz|kırk|elli|altmış|yetmiş|seksen|doksan)\s+(?:bir|iki|üç|dört|beş|altı|yedi|sekiz|dokuz)(?!\p{L})/iu.test(clean(translation)))return false
  return spelled(original,translation)
 }
 return digits(source)===digits(translated)&&valid(source,translated)
}
function numericFlag(src,tr,lang){
 const a=clean(src),b=clean(tr)
 if(lang==='tr'&&currency(a)&&currency(b)&&currency(a)!==currency(b))return 'number'
 if(lang==='tr'&&/(?:\d\s*pm|12\s*am)\b/i.test(a)&&!/\d\s*(?:am|pm)\b/i.test(b))return equivalent(src,tr)?'':'number'
 if(digits(src)===digits(tr))return valid(src,tr)?'':'format'
 return lang==='tr'&&equivalent(src,tr)?'':'number'
}
module.exports={numericFlag}
