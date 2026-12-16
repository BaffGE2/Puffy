'use strict'
// Only the shipped example is read. Never interpret Python or user game scripts here.
const fs=require('node:fs'),path=require('node:path')
const root=path.join(__dirname,'Demo','game')
function scenario(){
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
 return {translations,scenes}
}
class MockProvider {
 constructor(){this.map=scenario().translations}
 async translate(rows){
  return {out:rows.map(src=>{
   if(!this.map.has(src))throw Error('Missing demo translation')
   return this.map.get(src)
  })}
 }
}
async function execute(mode){
 process.env.PUFFY_TARGET='tr'
 process.env.PUFFY_NMM='0'
 const engine=require('./otomatik.cjs')
 if(mode==='scan'){
  require('child_process').execFileSync(process.execPath,[path.join(__dirname,'game.cjs'),root],{windowsHide:true})
  engine.save('demo-flow.json',scenario().scenes)
 }else if(mode==='translate'){
  const provider=new MockProvider()
  const result=await engine.run(root,0,rows=>provider.translate(rows))
  if(result.message&&!fs.existsSync('opus.stop'))throw Error('Demo translation failed')
 }else throw Error('Demo mode')
}
module.exports={root,scenario,MockProvider}
if(require.main===module)execute(process.argv[2]).catch(e=>{console.error(e);process.exitCode=1})
