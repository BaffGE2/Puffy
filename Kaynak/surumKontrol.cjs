const fs=require('fs'),path=require('path'),cp=require('child_process')
const version=fs.readFileSync(path.join(__dirname,'Surum.cs'),'utf8').match(/const string No = "(\d+\.\d+\.\d+)";/)[1]
function verify(){
 const actual=cp.execFileSync(path.join(process.env.SystemRoot,'System32/WindowsPowerShell/v1.0/powershell.exe'),['-NoProfile','-NonInteractive','-Command',"[Reflection.AssemblyName]::GetAssemblyName((Resolve-Path 'Puffy.exe').Path).Version.ToString()"],{cwd:path.resolve(__dirname,'..'),windowsHide:true,encoding:'utf8'}).trim()
 if(actual!==version+'.0')throw Error('EXE sürümü uyuşmuyor '+actual+' / '+version)
}
const candidate=fs.readFileSync(path.join(__dirname,'Surum.cs'),'utf8').match(/No \+ " (RC\d+)"/)[1]
module.exports={version,candidate,verify}
