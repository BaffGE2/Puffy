'use strict'
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),assert=require('node:assert/strict')
const {russianIssue}=require('./rusca.cjs'),{risk}=require('./karakter.cjs'),{valid}=require('./kalite.cjs'),demo=require('./demo.cjs')
for(const [src,value,why] of [
 ['Are you coming?', 'Ты идёте с нами?', 'ruAddress'],
 ['Can you hear me?', 'Вы можешь меня слышать?', 'ruAddress'],
 ['I agree.', 'Я я согласен.', 'ruRepeat'],
 ['In 7 minutes.', 'Через 7 минуты.', 'ruCount'],
 ['2 hours later', '2 часов спустя', 'ruCount'],
 ['11 days later', '11 дня спустя', 'ruCount'],
 ['I owe you money.', 'Ты мне должен денег.', 'direction'],
 ['You owe me.', 'Я тебе должна.', 'direction']
]){
 assert.equal(russianIssue(src,value),why)
 assert.equal(risk({src},value,'ru',{}),why)
}
for(const line of ['Ты идёшь?', 'Вы можете мне помочь?', 'У вас есть 2 часа?', 'Ему 12 лет.', 'Уже прошло 22 часа.', 'Через 1 минуту.', 'Через 21 день.', 'Через 11 минут.', 'Осталось 14 секунд.', 'Остался 1 час.', 'У нас нет 2 часов.', 'Встретимся в 5 часов.', 'Да, да, я знаю.'])assert.equal(russianIssue('',line),'',line)
const work=fs.mkdtempSync(path.join(require('node:os').tmpdir(),'puffy-ru-'))
const build=(which,...args)=>cp.execFileSync(process.execPath,[path.join(__dirname,which+'.cjs'),...args],{cwd:work,stdio:'pipe',windowsHide:true,env:{...process.env,PUFFY_TARGET:'ru'}})
const read=n=>JSON.parse(fs.readFileSync(path.join(work,n+'.json'),'utf8'))
try{
 build('demo','scan')
 assert.equal(read('oyun').done,0)
 build('demo','translate')
 const rows=read('katalog'),map=demo.scenario('ru').translations
 assert.equal(map.size,50)
 assert.equal(rows.length,51)
 assert.equal(read('oyun').done,50)
 assert.equal(read('oyun').warnings,0)
 for(const r of rows){
  assert.equal(r.tr,map.get(r.src))
  assert(valid(r.src,r.tr))
  assert.match(r.tr,/\p{Script=Cyrillic}/u)
  assert.equal(russianIssue(r.src,r.tr),'',r.tr)
 }
 const r=rows.find(x=>x.src.includes('7 minutes'))
 fs.writeFileSync(path.join(work,'taslak.json'),JSON.stringify({terms:{},edits:{[r.id]:'Через 7 минуты.'}}))
 build('game',demo.root,'--edit')
 build('demo','scan')
 assert.equal(read('katalog').find(x=>x.id===r.id).flag,'russian')
 assert.equal(read('duzen').edits[r.id],'Через 7 минуты.')
 console.log('PASS Russian demo, 51 lines, wording checks, preservation, tags and profile')
}finally{fs.rmSync(work,{force:true,recursive:true})}
