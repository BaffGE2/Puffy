'use strict'
const fs=require('fs'),assert=require('assert/strict'),path=require('path'),cp=require('child_process')
const {register,voice,risk,prior,analyze,read,save}=require('./karakter.cjs')
const {predict,train,run}=require('./hibrit.cjs')
const w=train()
for(const text of ['I want to get to know you.', 'You will join me.', 'Good boy.', '[sir] called.'])assert.equal(predict(text,w),'unknown')
for(const [lang,casual,polite] of [['tr','NasılSın?','Sizin için.'],['de','Wie geht es dir?','Wie geht es Ihnen?'],['ru','Ты здесь?','Вы здесь?'],['fr','Tu es là ?','Vous êtes là ?']]){
 assert.equal(register(casual,lang),'informal',lang)
 assert.equal(register(polite,lang),'formal',lang)
 assert.equal(register(casual+' '+polite,lang),'unknown')
 assert.equal(register('[x] {i}...{/i}',lang),'unknown')
 assert.equal(risk({src:'Hi there!'},polite,lang,{register:'informal'}),'address')
}
const a=['A','B','A','B','A'].map((who,i)=>({who,file:'day.rpy',scene:2,branch:0,line:i+5,id:String(i),src:'Hi there!',tr:'Selam!'}))
const edits={0:'Nasılsın?',2:'Sen iyi misin?',4:'İyi misiniz?'}
const check=(rows,rules=[])=>voice(rows,4,edits,'tr','unknown',rules)
assert.equal(check(a).listener,'B')
assert.equal(check(a).register,'informal')
assert.equal(check(a).origin,'edits')
assert(!JSON.stringify(check(a)).includes('İyi misiniz'))
const changed=(i,extra)=>a.map((r,j)=>j===i?{...r,...extra}:r)
assert.equal(check(changed(1,{who:'C'})).listener,null)
assert.equal(check(changed(1,{who:'C'})).recentApprovedBySpeaker.length,0)
for(const diff of [{file:'new'},{scene:5},{branch:9},{who:'menu'},{who:'narrator'},{line:400},{line:2}]){
 assert.equal(prior(changed(4,diff),4).length,0)
}
const rules=[{speaker:'A',style:'Dry humor',tone:'informal'},{speaker:'A',listener:'B',tone:'formal',file:'day.rpy',from:9,to:12,style:'Reserved'}]
assert.equal(check(a,rules).register,'formal')
assert.equal(check(a,rules).style,'Reserved')
assert.equal(check(changed(4,{line:13}),rules).style,'Dry humor')
assert.equal(check(changed(1,{who:'C'}),rules).style,'Dry humor')
assert.equal(risk({src:'Okay.'},'Tamam aşkım.','tr'),'affection')
assert.equal(risk({src:'My cut?'},'Saç kesimim mi?','tr'),'meaning')
assert.equal(risk({src:'Do I owe you money?'},'Bana borçlu musun?','tr'),'direction')
assert.equal(risk({src:'You owe me money.'},'Sana borcum var.','tr'),'direction')
assert.equal(risk({src:'Thank you!'},'Thank you!','tr'),'english')
assert.equal(risk({src:'Hi [name].'},'Merhaba.','tr'),'format')
assert.equal(risk({src:'It was 7 hours ago.'},'Yedi saat önceydi.','tr'),'spelled')
assert.equal(risk({src:'It was 7 hours ago.'},'Sekiz saat önceydi.','tr'),'format')
assert.equal(risk({src:'It was 7 [time].'},'Yedi saat önceydi.','tr'),'format')
assert.equal(risk({src:'More time?'},'Biraz daha zaman mı需要?','tr'),'language')
assert.equal(risk({src:'Ready?'},'Готовы?','de'),'language')
assert.equal(risk({src:'Ready?'},'Готовы?','ru'),'')
const dir=fs.mkdtempSync(path.join(require('os').tmpdir(),'puffy-voice-'))
async function main(){
 try{
 const game=path.join(dir,'game')
 fs.mkdirSync(game)
 fs.writeFileSync(path.join(game,'demo.rpy'),'label start:\n    a "Hi!"\n    b "Hey."\n    a "How are you?"\n    if x:\n        b "Fine."\n    else:\n        b "Not fine."\n    a "What?"\n    scene beach\n    b "Ready?"\n')
 cp.execFileSync(process.execPath,[path.join(__dirname,'game.cjs'),game],{cwd:dir,windowsHide:true})
 const rows=read(dir,'katalog').filter(r=>r.file==='demo.rpy')
 assert.equal(rows.length,7)
 assert.equal(prior(rows,2).length,2)
 for(const i of [3,4,5,6])assert.equal(prior(rows,i).length,0)
 save(dir,'katalog',a);save(dir,'karakterler',rules)
 const result=analyze(dir,'tr',s=>predict(s,w))
 assert.equal(result.summary.inferred,3)
 assert.equal(read(dir,'ai-analiz').details['4'][2],'formal')
 save(dir,'katalog',[{who:'menu',id:'abc',src:'{i}look closer{/i}',tr:'{i}daha yakından bakın{/i}',flag:'context'}])
 assert.equal(await run(dir,'tr',dir,8),1)
 assert.equal(await run(dir,'tr',dir,8),0)
 save(dir,'duzen',{edits:{abc:'{i}Bak{/i}'}})
 await run(dir,'tr',dir,8)
 assert.deepEqual(read(dir,'ai-oneri'),{})
 const {alternative,lexicon}=require('./hitap.cjs')
 for(const lang of ['tr','de','fr','ru']){
 const entry={speaker:'A',listener:'B',tone:'formal'}
 save(dir,'karakterler',[entry])
 const dataset=a.slice(0,3).map((r,i)=>({...r,src:i===2?'How are you?':'One.',tr:i===2?alternative({src:'How are you?'},lang,{origin:'profile',register:'informal'}):'OK'}))
 save(dir,'katalog',dataset)
 assert.equal(await run(dir,lang,dir,8),1)
 assert.equal(read(dir,'ai-oneri')['2'],alternative(dataset[2],lang,{origin:'profile',register:'formal'}))
 for(const pair of lexicon){
 assert.equal(pair.length,9)
 const r={src:pair[0]}
 assert.equal(alternative(r,lang,{origin:'unknown',register:'unknown'}),undefined)
 for(const register of ['formal','informal']){
 const info={register,origin:'profile'},text=alternative(r,lang,info)
 if(text)assert.equal(risk(r,text,lang,info),'',text)
 }
 }
 }
 assert.equal(risk({src:'I have a girlfriend.'},'Bir sevgilim var.','tr'),'')
 assert.equal(predict('She said "honey, wait" and left.',w),'unknown')
 console.log('PASS scene boundaries, pair preferences, 4 languages, review, cache')
 }finally{fs.rmSync(dir,{recursive:true,force:true})}
}
main().catch(e=>{console.error(e);process.exitCode=1})