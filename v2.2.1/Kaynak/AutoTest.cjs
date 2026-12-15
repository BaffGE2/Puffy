const {run,read,good,prepare}=require('./otomatik.cjs'),fs=require('fs'),assert=require('assert')
const dir=fs.mkdtempSync(require('path').join(require('os').tmpdir(),'opus-'))
fs.copyFileSync(require('path').join(__dirname,'../Veri/NoMoreMoney/tr.json'),dir+'/tr.json')
process.chdir(dir)
const root=process.argv[2]
;(async()=>{
const base=read('tr.json'),n=Object.keys(base).length
const s=prepare('Call Darlene, [toby!c].')
assert.equal(s.restore('TOBY, DARLENE’i ara.'),'[toby!c], Darlene’i ara.')
assert(!good('[a]','[b]'))
const handler=async rows=>({out:rows.map(v=>'TR '+v),stop:false})
await run(root,24,async rows=>{fs.writeFileSync('opus.stop','1');return handler(rows)})
assert.equal(read('ilerleme.json').done,12)
fs.unlinkSync('opus.stop')
const first=read('tr.json')
assert.equal(Object.keys(first).length,n+12)
await run(root,24,async rows=>({out:rows.slice(0,4).map(v=>'TR '+v),stop:true}))
assert.equal(Object.keys(read('tr.json')).length,n+16)
await run(root,10,handler)
assert.equal(Object.keys(read('tr.json')).length,n+26)
for(const [id,v] of Object.entries(first))assert.equal(read('tr.json')[id],v)
console.log('PASS pause, resume, quota, preservation')
})()

