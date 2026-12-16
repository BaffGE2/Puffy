const {snapshot,cooldown}=require('./koruma.cjs')
const fs=require('fs'),assert=require('assert/strict'),path=require('path')
process.chdir(fs.mkdtempSync(path.join(require('os').tmpdir(),'Puffy14-')))
;(async()=>{
 fs.writeFileSync('opus.key','private')
 for(let i=0;i<14;i++){fs.writeFileSync('tr.json',JSON.stringify({i}));snapshot();await new Promise(r=>setTimeout(r,3))}
 snapshot()
 const files=fs.readdirSync('Yedekler')
 assert.equal(files.length,10)
 assert.deepEqual(JSON.parse(fs.readFileSync(path.join('Yedekler',files.sort().at(-1)))),{'tr.json':{i:13},'karakterler.json':null})
 let time=0,events=[]
 assert(await cooldown(30,n=>events.push(n),async ms=>{time+=ms},()=>time))
 assert.equal(events.length,30);assert.equal(time,1800000)
 assert.equal(await cooldown(60,()=>{},async()=>fs.writeFileSync('opus.stop','1'),()=>time),false)
 console.log('PASS backup retention, secret exclusion, retry timer, cancellation')
})()
const {check}=require('./surum.cjs')
const release={tag_name:'v1.4.1',assets:[{name:'Puffy-Kurulum-1.4.1.exe',size:50,digest:'sha256:'+'a'.repeat(64)}]}
assert(check('1.4.0',release))
assert(!check('1.4.1',release))
assert(!check('1.4.0',{...release,prerelease:true}))
release.assets[0].digest=''
assert(!check('1.4.0',release))
console.log('PASS update version and digest filters')
