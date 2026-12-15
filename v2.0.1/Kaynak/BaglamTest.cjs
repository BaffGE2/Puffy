const fs=require('fs'),path=require('path'),assert=require('assert/strict')
const {valid,languages,local,phrases}=require('./kalite.cjs'),run=require('./baglam.cjs')
const dir=fs.mkdtempSync(path.join(require('os').tmpdir(),'puffy-lang-'))
for(const [src] of phrases)for(const lang of languages){
 const v=local(src,lang)
 if(v)assert(valid(src,v),src+lang)
}
assert(!valid('A [user] 20','B 21'))
assert(!valid('{i}A{/i}','A'))
assert.equal(local('Deal!','tr'),'Anlaştık!')
assert.equal(local('{i}rock{/i}','tr'),'{i}Taş{/i}')
const rows=[{who:'a',src:'A [name]',file:'x'},{who:'b',src:'Deal!',file:'x'}]
fs.writeFileSync(path.join(dir,'katalog.json'),JSON.stringify(rows))
;(async()=>{
 for(const target of languages){
 const source=target==='en'?'de':'en'
 const fake=async(s,t,a)=>{assert.equal(a[0].near[1][1],'Deal!');return [{id:0,value:'B [name]'}]}
 await assert.rejects(run(dir,source,target,1,async()=>[{id:0,value:'B'}]))
 assert.equal((await run(dir,source,target,1,fake)).sent,1)
 if(source==='en')assert.equal((await run(dir,source,target,1,()=>assert.fail())).sent,0)
 }
 console.log('PASS 5 languages, context, placeholders, cache, invalid responses')
})()