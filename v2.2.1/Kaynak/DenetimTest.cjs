const check=require('./denetim.cjs'),assert=require('node:assert/strict')
const data=require('./menus.cjs'),{local,valid,phrases}=require('./kalite.cjs')
for(const lang of ['de','fr','ru']){
 assert.equal(data.size,105)
 for(const [k,v] of data)assert(valid(k,v[lang]),k)
 for(const [k] of phrases)assert(valid(k,local(k,lang)),k)
 assert.equal(check('Hello, where are you going?', 'Hallo, where are you going?',lang),'language')
 assert.equal(check('Hello [name]!', 'Hallo [name]!',lang),'')
}
assert.equal(check('I will be there.','Orada olacağım.','tr'),'')
assert.equal(check('Who are you?','Who are you?','en'),'')
console.log('PASS 315 UI entries, dialogue formats, language warnings')