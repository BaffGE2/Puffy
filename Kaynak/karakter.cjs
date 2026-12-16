'use strict'
const fs=require('fs'),path=require('path'),crypto=require('crypto')
const {alternative}=require('./hitap.cjs')
const {valid}=require('./kalite.cjs')
const person=r=>!!r?.who&&!/^(menu|narrator|screen|sms|notification|notify|input|unknown|system|none|centered)$/i.test(r.who)&&!/\*\s*thinking\s*\*/i.test(r.src)
function prior(rows,i){
 const r=rows[i],out=[]
 if(!person(r)||!r.file||!r.line)return out
 for(let j=i-1;j>=0&&out.length<10;j--){
 const a=rows[j],b=rows[j+1]
 if(!person(a)||a.file!==r.file||!a.line||b.line<=a.line||b.line-a.line>24||r.line-a.line>100||a.scene!==r.scene||a.branch!==r.branch)break
 out.push(a)
 }
 return out
}
const pronouns={
 tr:[/(?:^|[^\p{L}])(?:sen|sana|seni|senden|senin|seninle|misin|mısın|musun|müsün|nasılsın)(?!\p{L})/iu,/(?:^|[^\p{L}])(?:siz|sizi|size|sizin|sizden|sizinle|misiniz|mısınız|musunuz|müsünüz|nasılsınız)(?!\p{L})/iu],
 de:[/\b(du|dir|dich|dein|deine)\b/i,/\b(Sie|Ihnen|Ihr|Ihre)\b/],
 fr:[/(?<!\p{L})(tu|te|toi|ton|tes)(?!\p{L})/iu,/(?<!\p{L})(vous|votre|vos)(?!\p{L})/iu],
 ru:[/(?:^|[^\p{L}])(ты|тебя|тебе|тобой|твой)(?!\p{L})/iu,/(?:^|[^\p{L}])(вы|вас|вам|вами|ваш)(?!\p{L})/iu]
}
function register(text,lang){
 const s=(text||'').replace(/\{[^}]*\}|\[[^\]]*\]/g,' ')
 if(lang==='tr'&&/\b(?:gördün|istersin|verirsin|duydun)\s+m[üiıu]\b/iu.test(s))return 'informal'
 const [casual,polite]=(pronouns[lang]||[]).map(re=>re.test(s))
 return casual===polite?'unknown':casual?'informal':'formal'
}
function voice(rows,i,edits,lang,hint='unknown',rules=[]){
 const r=rows[i],past=prior(rows,i),others=new Set(past.filter(x=>x.who!==r.who).map(x=>x.who))
 const listener=others.size===1&&past.length>=2&&past.some(x=>x.who===r.who)&&past[0].who!==r.who?[...others][0]:null
 const own=past.filter(x=>x.who===r.who)
 const samples=others.size>1?[]:own.filter(x=>Object.hasOwn(edits,x.id)&&valid(x.src,edits[x.id])).slice(0,3)
 const votes=listener?samples.map(x=>register(edits[x.id],lang)).filter(x=>x!=='unknown'):[]
 const learned=votes.length>=2&&votes[0]===votes[1]?votes[0]:'unknown'
 const applicable=rules.filter(x=>person(r)&&x.speaker===r.who&&(!x.listener||x.listener===listener)&&(!x.file||x.file===r.file)&&(!x.from||x.from<=r.line)&&(!x.to||x.to>=r.line))
 applicable.sort((a,b)=>Number(!!b.listener)-Number(!!a.listener)||Number(!!b.file)-Number(!!a.file)||(b.from||0)-(a.from||0))
 const rule=applicable[0],forced=['formal','informal'].includes(rule?.tone)
 const tone=forced?rule.tone:hint!=='unknown'?hint:learned
 const origin=forced?'profile':hint!=='unknown'?'source':learned!=='unknown'?'edits':'unknown'
 return {listener,register:tone,origin,style:rule?.style?.slice(0,160)||'',target:lang,
 priorVoice:own.slice(0,3).reverse().map(x=>x.src.slice(0,125)),
 recentApprovedBySpeaker:samples.slice(0,2).reverse().map(x=>[x.src.slice(0,120),edits[x.id].slice(0,140)])}
}
// Advisory only. Never relax marker/number checks when accepting an AI answer.
function spelled(src,v){
 const digits=src.replace(/\{[^}]*\}|\[[^\]]*\]/g,'').match(/\d+/g)
 if(!digits||/[%.,]\d|\d[.,]\d|\d%/.test(src))return false
 const units='sıfır bir iki üç dört beş altı yedi sekiz dokuz'.split(' ')
 const tens='_ on yirmi otuz kırk elli altmış yetmiş seksen doksan'.split(' ')
 let n=0
 // Match in the original string, excluding markup. Use the strict validator after replacement.
 const updated=v.replace(/\{[^}]*\}|\[[^\]]*\]|[\p{L}]+|\d+/gu,m=>{
 if(n>=digits.length||!/^(\p{L}|\d)/u.test(m))return m
 const d=digits[n],num=Number(d)
 if(m===d){n++;return m}
 if(num>99||d.length>1&&d[0]==='0'||num>10&&num%10)return m
 const name=num<10?units[num]:tens[num/10]
 if(m.toLocaleLowerCase('tr')!==name)return m
 n++;return d
 })
 return n===digits.length&&valid(src,updated)
}
function stamp(dir){
 const hash=crypto.createHash('sha256')
 for(const file of ['katalog.json','duzen.json','karakterler.json']){
 const f=path.join(dir,file)
 hash.update(fs.existsSync(f)?fs.readFileSync(f):Buffer.alloc(0));hash.update(Buffer.from([0]))
 }
 return hash.digest('hex')
}
function risk(r,v,lang,info){
 if(!v?.trim())return 'missing'
 if(!valid(r.src,v))return lang==='tr'&&spelled(r.src,v)?'spelled':'format'
 const clean=v.replace(/\{[^}]*\}|\[[^\]]*\]/g,'')
 if(/[\p{Script=Han}\p{Script=Hangul}\p{Script=Hiragana}\p{Script=Katakana}]/u.test(clean)&&!/[\p{Script=Han}\p{Script=Hangul}\p{Script=Hiragana}\p{Script=Katakana}]/u.test(r.src))return 'language'
 if(lang!=='ru'&&/\p{Script=Cyrillic}/u.test(clean)&&!/\p{Script=Cyrillic}/u.test(r.src))return 'language'
 const s=r.src.replace(/\{[^}]*\}|\[[^\]]*\]/g,'').trim()
 if(v===r.src&&/[a-z]{2,}\s+[a-z]{2,}/i.test(s))return 'english'
 if(lang==='de'){
 const issue=require('./almanca.cjs').germanIssue(r.src,v)
 if(issue)return issue
 }
 if(lang==='ru'){
 const issue=require('./rusca.cjs').russianIssue(r.src,v)
 if(issue)return issue
 }
 if(lang==='tr'){
 if(/\b(?:i owe you|do i owe you)\b/i.test(s)&&/bana|borçlusun|borcundasın/i.test(v))return 'direction'
 if(/\byou owe me\b/i.test(s)&&/sana|borçluyum|borcum/i.test(v))return 'direction'
 if(!/\b(babe|dear|baby|darling|honey|love|lover|girlfriend|boyfriend|sweetheart)\b/i.test(s)&&/(?:^|\s)(aşkım|sevgilim|bebeğim)(?!\p{L})/iu.test(v))return 'affection'
 if(/\b(your cut|my cut)\b/i.test(s)&&/saç/i.test(v)&&!/\bhair\b/i.test(s))return 'meaning'
 if(r.who==='menu'&&/(bakın|isteyin|söyleyin|gidin|yapın|bekleyin|dinleyin|açın|girin|dönün|sorun|edin)[.!]?(\{\/i\})?$/i.test(v))return 'menu'
 }
 const known=alternative(r,lang,info)
 if(known&&v===alternative(r,lang,{...info,register:info.register==='formal'?'informal':'formal'}))return 'address'
 const actual=register(v,lang)
 if(info?.register&&info.register!=='unknown'&&actual!=='unknown'&&actual!==info.register)return 'address'
 return ''
}
function read(dir,key,other={}){
 const f=path.join(dir,key+'.json')
 return fs.existsSync(f)?JSON.parse(fs.readFileSync(f,'utf8').replace(/^\uFEFF/,'')):other
}
function save(dir,key,data){
 const f=path.join(dir,key+'.json'),tmp=f+'.'+crypto.randomUUID()+'.tmp'
 fs.writeFileSync(tmp,JSON.stringify(data),{flag:'wx'});fs.renameSync(tmp,f)
}
function analyze(dir,lang,guess){
 const rows=read(dir,'katalog',[]),edits=read(dir,'duzen').edits||{},rules=read(dir,'karakterler',[])
 const reasons={},details={},counts={},speakers=new Set()
 let inferred=0
 for(const [i,r] of rows.entries()){
 if(person(r))speakers.add(r.who)
 const info=voice(rows,i,edits,lang,person(r)?guess(r.src):'unknown',rules)
 if(info.listener)inferred++
 const reason=risk(r,edits[r.id]||r.tr,lang,info)
 if(reason){reasons[r.id]=reason;counts[reason]=(counts[reason]||0)+1}
 if(info.listener||info.style||info.register!=='unknown'||reason)details[i]=[r.id,info.listener||'',info.register,info.origin,reason,info.style]
 }
 const summary={rows:rows.length,speakers:speakers.size,inferred,review:Object.keys(reasons).length,counts}
 save(dir,'ai-analiz',{details,reasons,summary,stamp:stamp(dir)})
 return {rows,edits,rules,reasons,summary}
}
module.exports={stamp,spelled,prior,voice,register,risk,analyze,read,save,person}
if(require.main===module){
 const {train,predict}=require('./hibrit.cjs'),w=train()
 const result=analyze(process.cwd(),process.env.PUFFY_TARGET||'tr',s=>predict(s,w))
 console.log(JSON.stringify(result.summary))
}