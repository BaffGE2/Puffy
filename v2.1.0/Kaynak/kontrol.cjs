const fs=require('fs'),assert=require('node:assert/strict')
const raw=fs.readFileSync(require('path').join(__dirname,'../Veri/NoMoreMoney/OpusV2/opus_episode_tr.rpy'),'utf8')
assert(!raw.includes('�')&&!raw.includes('undefined'))
const pairs=new Map(raw.split('\n').filter(x=>x.startsWith('        u"')).map(x=>JSON.parse('['+x.trim().slice(1,-1).replace('": u"','","')+']')))
const rows=require('../Veri/NoMoreMoney/katalog.json').filter(x=>x.file==='story/episode1.rpy')
assert.equal(rows.length,649)
for(let r of rows){
 let k=r.src.replaceAll('\\%','%%'),v=pairs.get(k)
 assert(v&&v!==k,r.line+'')
 const tags=/\{[^}]+\}|\[toby!c\]/g
 assert.deepEqual(v.match(tags),k.match(tags))
}
for(let [k,v] of Object.entries({'NEW GAME':'YENİ OYUN','OPTIONS':'AYARLAR','Fullscreen':'Tam ekran','Music Volume':'Müzik sesi','Text Speed':'Metin hızı'}))assert.equal(pairs.get(k),v)
console.log('PASS',rows.length,pairs.size)

