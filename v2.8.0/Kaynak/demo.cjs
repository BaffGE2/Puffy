'use strict'
// Only the shipped example is read. Never interpret Python or user game scripts here.
const fs=require('node:fs'),path=require('node:path')
const root=path.join(__dirname,'Demo','game')
const localized={de:require('./demoDe.cjs'),ru:require('./demoRu.cjs')}
function scenario(language='tr'){
 if(language!=='tr'&&!Object.hasOwn(localized,language))throw Error('Demo language')
 const script=fs.readFileSync(path.join(root,'script.rpy'),'utf8').split(/\r?\n/)
 const translations=new Map(),scenes={}
 let scene,choice
 for(const [index,line] of script.entries()){
  const label=/^label (\w+):/.exec(line)
  if(label){scene=scenes[label[1]]={lines:[],options:[],next:''};continue}
  if(!scene||!line.trim()||/^\s*(scene midnight|menu:|return)\s*$/.test(line))continue
  const jump=/^\s+jump (\w+)$/.exec(line)
  if(jump){(choice||scene).next=jump[1];choice=null;continue}
  const text=/^\s+(?:\w+\s+)?("(?:[^"\\]|\\.)*")(:?) # (.+)$/.exec(line)
  if(!text)throw Error('Demo line '+(index+1))
  const source=JSON.parse(text[1]),value=text[3].replaceAll('\\n','\n')
  if(translations.has(source)&&translations.get(source)!==value)throw Error('Demo key conflict')
  translations.set(source,value)
  if(text[2]){choice={line:index+1,next:''};scene.options.push(choice)}
  else scene.lines.push(index+1)
 }
 for(const entry of Object.values(scenes)){
  if(entry.next&&!scenes[entry.next]||entry.options.some(o=>!scenes[o.next]))throw Error('Demo route')
 }
 if(language!=='tr'){
  const map=localized[language]
  if(map.size!==translations.size||[...translations.keys()].some(src=>!map.has(src)))throw Error('Demo keys mismatch '+language)
  return {translations:new Map(map),scenes}
 }
 return {translations,scenes}
}
class MockProvider {
 constructor(language='tr'){this.map=scenario(language).translations}
 async translate(rows){
  return {out:rows.map(src=>{
   if(!this.map.has(src))throw Error('Missing demo translation')
   return this.map.get(src)
  })}
 }
}
const legacySource='At midnight, the ticket machine printed a ticket.'
const newSource='Just before midnight, a ticket slid out of the machine.'
const previousText={
 "b2c1524fbc6f1d8d": "Son vapur on iki yıl önce kalktı.",
 "23e8801ed09087d1": "Gece yarısı bilet makinesi bir bilet bastı.",
 "0973053e99e759d3": "Bu senin, [player_name].",
 "4df89ea6f71fa822": "Yarının başlamasına yedi dakika var.",
 "67fa26183d8d26a9": "Ortada vapur da yok.",
 "83d05f9c0eadb1b0": "O zaman bu motor sesi nereden geliyor?",
 "271821d9577081f4": "Çan iki kez çalıyor.\nAşağıda bir yerde kilit açılıyor.",
 "03a6da4801eadabc": "Bakın, bir kasetçalar.",
 "bcc565b4c7e26f74": "Filigranın içinde bir harita var.",
 "3585ac534f765c75": "Lambaya doğru eğ.",
 "1ec126fcfd4b25a4": "Bu çizgi tam ayağımızın altından geçiyor.",
 "4e4ed6081a49984d": "Bu bir merdiven.",
 "091862157e022931": "Merdivenin dibinde bir kasetçalar yeşil yeşil parlıyor.",
 "c25ae72f9f571b10": "Bu annemin el yazısı.",
 "d5e9804a9e2c05dc": "Hayır. Kalın.",
 "a275a2db9a5df32e": "Kaset dönüyor. Odayı tanıdık bir ses dolduruyor.",
 "f5434629d933b7c9": "{i}Bunu duyuyorsanız gelgit yön değiştiriyor demektir.{/i}",
 "42709c62b4e54351": "Kırmızı düğme hoparlörlere bağlı.",
 "ea7ecfb25ba9830c": "Mavi olan limanı arıyor.",
 "e6230a53c8460a1f": "Okulunkiler de yandı.",
 "faecbca432846ca2": "Hepsi iskeleye geliyor.",
 "17a27656c5b64fa3": "Yıllardır burada bu kadar insan görmemiştim.",
 "3d5edda4cfbb1d8c": "İlk vapuru bir kalabalık karşılıyor.",
 "cfb8f6dc28c7648c": "Biri açtı.",
 "875a70c4dd38218b": "Kaç bilete ihtiyacımız olduğunu sordular.",
 "c72e585802ee2685": "Bütün ruloyu getirsinler.",
 "708dd02ac11abab8": "Beyaz bir pruva sisi yarıyor.",
 "d8dee9f1852fff38": "Öyleyse birlikte izleyelim.",
 "f7606136f59daacc": "Biletteki yarın sözcüğü silinip bugüne dönüşüyor."
}
function migrate(engine){
 const hash=s=>require('node:crypto').createHash('sha256').update(s).digest('hex').slice(0,16)
 const before=hash(legacySource),after=hash(newSource)
 const changed=[]
 const translations=scenario().translations
 // Only the demo's original, unedited values can be refreshed. Keep everything else.
 for(const filename of ['tr.json','duzen.json','editor-taslak.json','opus.pending.json','inceleme.json']){
  if(!fs.existsSync(filename))continue
  const data=engine.read(filename),original=JSON.stringify(data)
  const memory=filename==='tr.json'||filename==='opus.pending.json'
  const keys=memory||filename==='inceleme.json'?data:data.edits
  if(keys&&Object.hasOwn(keys,before)&&!Object.hasOwn(keys,after)){
   keys[after]=keys[before]
   delete keys[before]
   if(!memory&&filename==='inceleme.json'&&keys[after]?.source===legacySource)keys[after].source=newSource
  }
  if(memory){
   for(const [text,translation] of translations){
    const id=hash(text)
    if(Object.hasOwn(keys,id)&&Object.hasOwn(previousText,id)&&keys[id]===previousText[id])keys[id]=translation
   }
  }
  if(Array.isArray(data.terms)){
   if(!data.terms.some(pair=>pair[0]===newSource))for(const item of data.terms)if(item[0]===legacySource)item[0]=newSource
  }else if(data.terms&&Object.hasOwn(data.terms,legacySource)&&!Object.hasOwn(data.terms,newSource)){
   data.terms[newSource]=data.terms[legacySource]
   delete data.terms[legacySource]
  }
  if(JSON.stringify(data)!==original)changed.push([filename,data])
 }
 if(!changed.length)return
 require('./koruma.cjs').snapshot()
 for(const [filename,data] of changed){
  const bak=filename+'.2.7.1.bak'
  if(!fs.existsSync(bak))fs.copyFileSync(filename,bak,fs.constants.COPYFILE_EXCL)
  engine.save(filename,data)
 }
}
async function execute(mode){
 const language=process.env.PUFFY_TARGET||'tr'
 if(language!=='tr'&&!Object.hasOwn(localized,language))throw Error('Demo language')
 process.env.PUFFY_TARGET=language
 process.env.PUFFY_NMM='0'
 const engine=require('./otomatik.cjs')
 if(language==='tr'&&(mode==='scan'||mode==='translate'))migrate(engine)
 if(mode==='scan'){
  require('child_process').execFileSync(process.execPath,[path.join(__dirname,'game.cjs'),root],{windowsHide:true})
  engine.save('demo-flow.json',scenario(language).scenes)
 }else if(mode==='translate'){
  const provider=new MockProvider(language)
  const result=await engine.run(root,0,rows=>provider.translate(rows))
  if(result.message&&!fs.existsSync('opus.stop'))throw Error('Demo translation failed')
 }else throw Error('Demo mode')
}
module.exports={root,scenario,MockProvider}
if(require.main===module)execute(process.argv[2]).catch(e=>{console.error(e);process.exitCode=1})
