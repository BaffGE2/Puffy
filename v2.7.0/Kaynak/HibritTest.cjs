'use strict'
const assert=require('assert/strict'),crypto=require('crypto'),http=require('http')
const {create}=require('./paylas.cjs'),{sign,download,digest}=require('./arsiv.cjs')
const {menu,train,predict,memory,pick,acceptable}=require('./hibrit.cjs')
async function main(){
 const choice={src:'{i}look closer{/i}',who:'menu',tr:'{i}daha yakından bakın{/i}'}
 assert.equal(menu(choice,'tr'),'{i}Daha yakından bak{/i}')
 assert.equal(menu({...choice,who:'Alex'},'tr'),undefined)
 assert.equal(menu(choice,'fr'),undefined)
 assert(!acceptable({src:'I owe you [amount] coins.'},'Bana [amount] para borcundasın.'))
 const w=train()
 assert.equal(predict('Are you ready, sir?',w),'formal')
 assert.equal(predict('Hey buddy!',w),'informal')
 assert.equal(predict('Fine.',w),'unknown')
 const rows=[{id:'1234567890abcdef',src:'Hello [x]!',tr:'Selam [x]!',file:'a',line:1,who:'a'},{id:'1212121212121212',src:'How are you?',tr:'Nasılsın?',file:'a',line:2,who:'a',flag:'context'}]
 const edits={[rows[0].id]:rows[0].tr}
 assert.equal(memory(rows,1,edits,'tr',w).recentApprovedBySpeaker.length,1)
 assert.equal(memory(rows,0,edits,'tr',w).recentApprovedBySpeaker.length,0)
 assert.deepEqual(pick(rows,edits,{}),[1])
 assert.deepEqual(pick(rows.concat(rows),{},{}),[])
 assert(!acceptable(rows[0],'Selam!'))
 const raw=Buffer.from(JSON.stringify(create(rows,'tr')))
 const {privateKey,publicKey}=crypto.generateKeyPairSync('ed25519')
 let index=sign([raw],privateKey),bytes=raw
 const server=http.createServer((req,res)=>{
 if(req.url==='/index.json')res.end(index)
 else if(req.url==='/'+digest(raw)+'.puffypack')res.end(bytes)
 else{res.writeHead(404);res.end()}
 })
 await new Promise(r=>server.listen(0,'127.0.0.1',r))
 try{
 const config={base:'http://127.0.0.1:'+server.address().port+'/',publicKey:publicKey.export({type:'spki',format:'pem'})}
 const get=()=>download(config,rows,'tr')
 assert.deepEqual(await get(),raw)
 await assert.rejects(download({...config,base:'https://example.org/'},rows,'tr'),/yerel/)
 await assert.rejects(download(config,rows,'de'),/paket yok/)
 await assert.rejects(download(config,rows.slice(1),'tr'),/paket yok/)
 bytes=Buffer.from('tamper');await assert.rejects(get(),/değişmiş/)
 index=index.replace('version','VERSION');await assert.rejects(get(),/İmza/)
 index=sign([raw],privateKey,1234);await assert.rejects(get(),/Süre/)
 }finally{server.close()}
 console.log('PASS local signed archive + hybrid')
}
main().catch(e=>{console.error(e);process.exitCode=1})