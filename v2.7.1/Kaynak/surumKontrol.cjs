const fs=require('fs'),path=require('path'),cp=require('child_process')
const version=fs.readFileSync(path.join(__dirname,'Surum.cs'),'utf8').match(/const string No = "(\d+\.\d+\.\d+)";/)[1]
function verify(){
 const actual=cp.execFileSync('powershell.exe',['-NoProfile','-NonInteractive','-Command',"[Reflection.AssemblyName]::GetAssemblyName((Resolve-Path 'Puffy.exe').Path).Version.ToString()"],{cwd:path.resolve(__dirname,'..'),windowsHide:true,encoding:'utf8'}).trim()
 if(actual!==version+'.0')throw Error('EXE sürümü uyuşmuyor '+actual+' / '+version)
}
module.exports={version,verify}
