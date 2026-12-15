'use strict'
const assert=require('node:assert/strict'),fs=require('node:fs'),path=require('node:path'),vm=require('node:vm'),crypto=require('node:crypto')
const key=crypto.randomBytes(32).toString('base64')
const sign=(s,k=key)=>crypto.createHmac('sha256',k).update(s).digest()
let translations=0,secret=key
const memory=new Map()
const ctx={
 LanguageApp:{translate(s,src,dst){translations++;return dst+' '+s}},
 PropertiesService:{getScriptProperties:()=>({getProperty:()=>secret})},
 Utilities:{computeHmacSha256Signature:sign,base64Encode:b=>b.toString('base64'),Charset:{UTF_8:'utf8'}},
 LockService:{getScriptLock:()=>({waitLock(){},releaseLock(){}})},
 CacheService:{getScriptCache:()=>({get:k=>memory.get(k),put:(k,v)=>memory.set(k,v)})},
 ContentService:{MimeType:{JSON:'json'},createTextOutput:s=>({setMimeType:()=>s})}
}
vm.runInNewContext(fs.readFileSync(path.join(__dirname,'Bridge.gs'),'utf8'),ctx)
function packet(target,overrides={}){
 const body=JSON.stringify({target,rows:['Hello [user]!'],nonce:crypto.randomBytes(16).toString('hex'),time:Date.now(),...overrides})
 return {body,sig:sign(body).toString('base64')}
}
const post=p=>JSON.parse(ctx.doPost({postData:{contents:JSON.stringify(p)}}))
for(const l of ['tr','de','fr','ru',undefined]){
 const p=packet(l),r=post(p)
 assert.equal(r.sig,sign(r.body).toString('base64'))
 const b=JSON.parse(r.body)
 assert.equal(b.target,l||'tr');assert.equal(b.nonce,JSON.parse(p.body).nonce)
 assert.equal(b.data.out[0],(l||'tr')+' Hello [user]!')
 assert.equal(post(p).error,'denied')
}
const before=translations
for(const p of [packet('xx'),packet('de',{time:1}),packet('tr',{rows:Array(17).fill('Hi')}),{...packet('tr'),sig:'incorrect'}])assert.equal(post(p).error,'denied')
secret=''
assert.equal(post(packet('tr')).error,'denied')
assert.equal(before,translations)
console.log('PASS signed bridge simulation, replay, expiration, quota bounds, missing key')