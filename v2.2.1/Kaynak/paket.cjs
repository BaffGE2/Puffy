const cp=require('child_process'),fs=require('fs'),path=require('path')
process.chdir(path.join(__dirname,'..'))
const files=['Puffy.exe','Motor/node.exe','README.md','.gitignore',...fs.readdirSync('Kaynak',{recursive:true}).filter(x=>/^(?:Motor[\\/]scan\.cjs|[a-z0-9_-]+\.(?:cs|cjs|gs|html)|arayuz\.txt|Derle\.cmd)$/i.test(x)).map(x=>'Kaynak/'+x)]
const ps=cmd=>cp.execFileSync('powershell.exe',['-NoProfile','-NonInteractive','-Command',cmd],{stdio:'inherit',windowsHide:true})
const name='Puffy-Kurulum-2.2.1.exe'
const tmp='Puffy-'+process.pid+'.zip'
try{
 ps("$ErrorActionPreference='Stop';Add-Type -AssemblyName System.IO.Compression.FileSystem;$zip=[IO.Compression.ZipFile]::Open((Join-Path (Get-Location) '"+tmp+"'),'Create');try{foreach($f in @("+files.map(x=>"'"+x+"'").join(',')+")){[IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip,(Resolve-Path $f).Path,$f)|Out-Null}}finally{$zip.Dispose()}")
 cp.execFileSync(path.join(process.env.WINDIR,'Microsoft.NET','Framework64','v4.0.30319','csc.exe'),['/nologo','/win32icon:Puffy.ico','/r:Microsoft.CSharp.dll','/target:winexe','/r:System.IO.Compression.dll','/r:System.IO.Compression.FileSystem.dll','/resource:'+tmp+',Puffy.zip','/out:'+name,path.resolve('Kaynak','Kurulum.cs')],{stdio:'inherit'})
 cp.execFileSync(path.resolve(name),['--test'],{windowsHide:true})
 console.log('PASS install, update, data preservation',files.length)
}finally{if(fs.existsSync(tmp))fs.unlinkSync(tmp)}
