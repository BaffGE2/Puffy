'use strict'
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process')
const tests=fs.readdirSync(__dirname).filter(name=>/Test\.cjs$/i.test(name)).sort()
if(!tests.length)throw Error('Test yok')
const home=path.resolve(__dirname,'..')
for(const name of tests){
 console.log(name)
 cp.execFileSync(process.execPath,[path.join(__dirname,name)],{cwd:home,stdio:'inherit',windowsHide:true,timeout:90000,env:{...process.env,PUFFY_TARGET:'tr',PUFFY_NMM:'0'}})
}
if(process.platform==='win32'&& !process.argv.includes('--node-only')){
 require('./surumKontrol.cjs').verify()
 cp.execFileSync(path.join(home,'Puffy.exe'),['--test-report'],{windowsHide:true,timeout:20000})
 console.log('PASS UI and local reports')
}
console.log('PASS',tests.length,'Node test suites')