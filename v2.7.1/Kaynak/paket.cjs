const cp=require('child_process'),fs=require('fs'),path=require('path')
const {version,verify}=require('./surumKontrol.cjs')
verify()
process.chdir(path.join(__dirname,'..'))
cp.execFileSync(path.resolve('Puffy.exe'),['--test-report'],{windowsHide:true,timeout:20000})
console.log('PASS form, feedback round-trip, isolation and edit conflicts')
const files=['Kaynak/NODE-LICENSE.txt','Kaynak/Demo/game/script.rpy','Puffy.exe','Motor/node.exe','README.md','.gitignore',...fs.readdirSync('Kaynak',{recursive:true}).filter(x=>/^(?:Motor[\\/]scan\.cjs|[a-z0-9_-]+\.(?:cs|cjs|gs|html)|arayuz\.txt|Derle\.cmd)$/i.test(x)).map(x=>'Kaynak/'+x)]
const bridge=fs.readFileSync('Kaynak/Bridge.gs','utf8')
if(!bridge.includes("getProperty('PUFFY_KEY')||'__KEY__'"))throw Error('Paket için özgün Bridge.gs şablonunu kullan')
for(const f of files.filter(x=>!x.endsWith('.exe'))){
 const src=fs.readFileSync(f,'utf8')
 if(/(?:^|[^A-Za-z0-9+/])[a-zA-Z0-9+/]{43}=(?:[^a-zA-Z0-9+/]|$)|https:\/\/script\.google\.com\/macros\/s\/[\w-]{25,}\/exec|sk-proj-[\w-]{20,}/.test(src))throw Error('Dosyada olası gizli bilgi: '+f)
}
const ps=cmd=>cp.execFileSync('powershell.exe',['-NoProfile','-NonInteractive','-Command',cmd],{stdio:'inherit',windowsHide:true})
const name='Puffy-Kurulum-'+version+'.exe'
if(fs.existsSync(name))throw Error('Mevcut kurucu korunuyor: '+name)
const tmp='Puffy-'+process.pid+'.zip'
try{
 ps("$ErrorActionPreference='Stop';Add-Type -AssemblyName System.IO.Compression.FileSystem;$zip=[IO.Compression.ZipFile]::Open((Join-Path (Get-Location) '"+tmp+"'),'Create');try{foreach($f in @("+files.map(x=>"'"+x+"'").join(',')+")){[IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,(Resolve-Path $f).Path,$f)|Out-Null}}finally{$zip.Dispose()}")
 cp.execFileSync(path.join(process.env.WINDIR,'Microsoft.NET','Framework64','v4.0.30319','csc.exe'),['/nologo','/codepage:65001','/win32icon:Puffy.ico','/r:Microsoft.CSharp.dll','/target:winexe','/r:System.IO.Compression.dll','/r:System.IO.Compression.FileSystem.dll','/resource:'+tmp+',Puffy.zip','/out:'+name,path.resolve('Kaynak','Surum.cs'),path.resolve('Kaynak','Kurulum.cs')],{stdio:'inherit'})
 cp.execFileSync(path.resolve(name),['--test'],{windowsHide:true})
 if(process.argv[2])cp.execFileSync(path.resolve(name),['--test',path.resolve(process.argv[2])],{windowsHide:true})
 console.log('PASS install, update, data preservation',files.length)
}finally{if(fs.existsSync(tmp))fs.unlinkSync(tmp)}