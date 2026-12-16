'use strict'
// Narrow review hints only. They never rewrite a user's translation.
const clean=text=>text.replace(/\{[^}]*\}|\[[^\]]*\]/g,' ').normalize('NFC').toLowerCase().replaceAll('ё','е')
const units=[['час','часа','часов'],['минута','минуты','минут'],['секунда','секунды','секунд'],['день','дня','дней'],['год','года','лет']]
function russianIssue(src,v){
 if(!v)return ''
 const s=clean(v)
 if(/(?<!\p{L})(я|ты|он|она|мы|вы|они|это|мне|тебе|чтобы|что|который|которая)[ \t]+\1(?!\p{L})/u.test(s))return 'ruRepeat'
 if(/(?<!\p{L})(?:ты\s+(?:хотите|можете|знаете|идете|будете|видите|понимаете|согласны)|вы\s+(?:хочешь|можешь|знаешь|идешь|будешь|видишь|понимаешь)|я\s+(?:хочешь|хотите|можете|можешь)|мы\s+(?:хочу|можешь|будешь|идешь))(?!\p{L})/u.test(s))return 'ruAddress'
 for(const m of s.matchAll(/(?<![\p{L}\d.,–\-])(\d{1,6})[ \u00a0]+([а-я]+)(?!\p{L})/gu)){
  const forms=units.find(u=>u.includes(m[2]))
  if(!forms)continue
  const prev=s.slice(0,m.index).trimEnd(),next=s.slice(m.index+m[0].length).trimStart()
  const after=/(?:^|[^\p{L}])через$/u.test(prev)
  if(!after&&!/^спустя(?!\p{L})/u.test(next)&&!/(?:^|[^\p{L}])(?:осталось|остался|осталась|прошло|прошел|прошла)$/u.test(prev))continue
  const n=Number(m[1]),last=n%10
  const idx=n%100>=11&&n%100<=14?2:last===1?0:last>=2&&last<=4?1:2
  if(idx===0&&after&&forms[0].endsWith('а'))continue
  if(m[2]!==forms[idx])return 'ruCount'
 }
 const source=clean(src)
 if(/\bi owe you\b/.test(source)&&/(?<!\p{L})(?:ты мне (?:должен|должна)|вы мне должны)(?!\p{L})/u.test(s))return 'direction'
 if(/\byou owe me\b/.test(source)&&/(?<!\p{L})я (?:вам|тебе) долж(?:ен|на)(?!\p{L})/u.test(s))return 'direction'
 return ''
}
module.exports={russianIssue}
