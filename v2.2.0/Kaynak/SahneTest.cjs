'use strict'
const assert=require('node:assert/strict'),fs=require('fs'),path=require('path'),vm=require('vm')
const scene=require('./sahne.cjs')
const rows=['rock','paper','scissors'].map((src,line)=>({src,line,file:'x',who:'menu'}))
for(const [lang,word] of Object.entries({tr:'Taş',de:'Stein',fr:'Pierre',ru:'Камень',en:'rock'}))assert.equal(scene(rows,lang).suggest('rock').toLowerCase(),word.toLowerCase())
assert.equal(scene([...rows,{...rows[0],file:'y'}]).suggest('rock'),null)
assert.equal(scene(rows).suggest('paper'),'Kâğıt')
const ctx={LanguageApp:{translate:(s,from,to)=>to==='tr'?s.replace('my cut is 20% of the profit','payım kârın %20 kadarı'):to+' '+s}}
vm.runInNewContext(fs.readFileSync(path.join(__dirname,'Bridge.gs'),'utf8'),ctx)
assert.equal(ctx.cevir_(['my cut is 20\\% of the profit'],'tr').out[0],'payım kârın \\%20 kadarı')
for(const lang of ['fr','ru','de'])assert.equal(ctx.cevir_(['Hello [name]'],lang).out[0],lang+' Hello [name]')
assert.throws(()=>ctx.cevir_(['Hello'],'xx'))
console.log('PASS context, ambiguity, bridge language routing and percentage')