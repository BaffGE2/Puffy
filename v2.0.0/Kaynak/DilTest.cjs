const fs=require('fs'),path=require('path'),cp=require('child_process'),assert=require('assert/strict')
const base=__dirname,dir=fs.mkdtempSync(path.join(require('os').tmpdir(),'puffy13-'))
process.chdir(dir)
fs.mkdirSync('game')
fs.writeFileSync('game/test.rpy',"$ renpy.notify(_('Prize'))\nlabel start:\n    e happy \"Hello [name]\" with dissolve\n    'Leave'\n    play music 'skip'\n    \"Book\"\n")
const build=(...args)=>cp.execFileSync(process.execPath,[path.join(base,'game.cjs'),path.resolve('game'),...args],{stdio:'pipe'})
const read=f=>JSON.parse(fs.readFileSync(f))
build()
const rows=read('katalog.json')
assert.equal(rows.length,4)
const key=rows.find(x=>x.src.startsWith('Hello')).id
const book=rows.find(x=>x.src==='Book').id
fs.writeFileSync('tr.json',JSON.stringify({[book]:'Kitap var'}))
const prefs={edits:{[key]:'Selam [name]'},terms:{Prize:'Ödül',Kitap:'Defter'}}
function edit(){fs.writeFileSync('taslak.json',JSON.stringify(prefs));build('--edit')}
edit();build()
assert.deepEqual(read('duzen.json'),prefs)
assert.equal(read('oyun.json').done,3)
assert.equal(read('rapor.json').missing.length,0)
assert.equal(read('katalog.json').find(x=>x.id===book).tr,'Defter var')
assert.equal(read('tr.json')[book],'Kitap var')
const patch=()=>fs.readFileSync('OpusV2/opus_episode_tr.rpy','utf8')
const prev=patch()
assert(prev.includes('config.notify = _puffy_notify'))
prefs.edits[key]='Selam'
assert.throws(edit)
assert.equal(prev,patch())
prefs.edits={};prefs.terms={};edit()
assert.equal(read('oyun.json').done,1)
console.log('PASS editor dictionary notifications tags rollback syntax')
for(const ver of [2,3]){
 const z=require('zlib'),payload=Buffer.from('label start:\n    "Game"'),name=Buffer.from('archive.rpy')
 const index=Buffer.concat([Buffer.from([85,name.length]),name,Buffer.from([93,75,48,75,payload.length])])
 const header=Buffer.from(('RPA-'+ver+'.0 '+(48+payload.length).toString(16).padStart(16,'0')+(ver===3?' 00000000':'')+'\n').padEnd(48))
 fs.writeFileSync('game/demo.rpa',Buffer.concat([header,payload,z.deflateSync(index)]))
 assert.equal(require('./Motor/scan.cjs').scan('game').files.get('archive.rpy'),payload.toString())
}
console.log('PASS RPA 2 and 3')
