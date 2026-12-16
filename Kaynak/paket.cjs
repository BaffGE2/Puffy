const cp=require('child_process'),fs=require('fs'),path=require('path')
const {version,verify}=require('./surumKontrol.cjs')
verify()
process.chdir(path.join(__dirname,'..'))
cp.execFileSync(path.resolve('Puffy.exe'),['--test-report'],{windowsHide:true,timeout:20000})
console.log('PASS form, feedback round-trip, isolation and edit conflicts')
// Only reviewed paths are distributed. Additional files in Kaynak are never bundled automatically.
const files=[
 ".gitignore",
 "Kaynak/AlmancaTest.cjs",
 "Kaynak/Arayuz.cs",
 "Kaynak/AutoTest.cjs",
 "Kaynak/Ayar.cs",
 "Kaynak/BaglamTest.cjs",
 "Kaynak/BakimTest.cjs",
 "Kaynak/Bildirim.cs",
 "Kaynak/Bridge.gs",
 "Kaynak/BridgeTest.cjs",
 "Kaynak/Demo.cs",
 "Kaynak/Demo/game/script.rpy",
 "Kaynak/DemoTest.cjs",
 "Kaynak/DemoUi.cs",
 "Kaynak/DenetimTest.cjs",
 "Kaynak/Derle.cmd",
 "Kaynak/DilTest.cjs",
 "Kaynak/Editor.cs",
 "Kaynak/Efekt.cs",
 "Kaynak/HibritTest.cjs",
 "Kaynak/Karakter.cs",
 "Kaynak/KarakterTest.cjs",
 "Kaynak/KarakterUi.cs",
 "Kaynak/KorumaTest.cjs",
 "Kaynak/Kurulum.cs",
 "Kaynak/Lang.cs",
 "Kaynak/Motor/scan.cjs",
 "Kaynak/NODE-LICENSE.txt",
 "Kaynak/PaketTest.cjs",
 "Kaynak/ProfilTest.cjs",
 "Kaynak/Puffy.cs",
 "Kaynak/Rapor.cs",
 "Kaynak/RuscaTest.cjs",
 "Kaynak/SahneTest.cjs",
 "Kaynak/SayiTest.cjs",
 "Kaynak/SiraTest.cjs",
 "Kaynak/Surum.cs",
 "Kaynak/Taslak.cs",
 "Kaynak/TaslakUi.cs",
 "Kaynak/Testler.cjs",
 "Kaynak/V2Test.cjs",
 "Kaynak/YamaTest.cjs",
 "Kaynak/almanca.cjs",
 "Kaynak/arayuz.txt",
 "Kaynak/arsiv.cjs",
 "Kaynak/baglam.cjs",
 "Kaynak/demo.cjs",
 "Kaynak/demoDe.cjs",
 "Kaynak/demoRu.cjs",
 "Kaynak/denetim.cjs",
 "Kaynak/dil.cjs",
 "Kaynak/game.cjs",
 "Kaynak/geri.cjs",
 "Kaynak/hibrit.cjs",
 "Kaynak/hitap.cjs",
 "Kaynak/icon.cjs",
 "Kaynak/kalite.cjs",
 "Kaynak/karakter.cjs",
 "Kaynak/karsilastir.cjs",
 "Kaynak/kontrol.cjs",
 "Kaynak/koruma.cjs",
 "Kaynak/menus.cjs",
 "Kaynak/otomatik.cjs",
 "Kaynak/paket.cjs",
 "Kaynak/panel.html",
 "Kaynak/paylas.cjs",
 "Kaynak/rusca.cjs",
 "Kaynak/sahne.cjs",
 "Kaynak/sayi.cjs",
 "Kaynak/sira.cjs",
 "Kaynak/surum.cjs",
 "Kaynak/surumKontrol.cjs",
 "Kaynak/yama.cjs",
 "Kaynak/yayin.cjs",
 "Kaynak/yerel.cjs",
 "Motor/node.exe",
 "Puffy.exe",
 "README.en.md",
 "README.md"
]
for(const f of files){
 const stat=fs.lstatSync(f)
 if(!stat.isFile()||stat.isSymbolicLink()||fs.realpathSync(f)!==path.resolve(f))throw Error('Unexpected file: '+f)
}
const bridge=fs.readFileSync('Kaynak/Bridge.gs','utf8')
if(!bridge.includes("getProperty('PUFFY_KEY')||'__KEY__'"))throw Error('Paket için özgün Bridge.gs şablonunu kullan')
for(const f of files.filter(x=>!x.endsWith('.exe'))){
 const src=fs.readFileSync(f,'utf8')
 if(/(?:^|[^A-Za-z0-9+/])[a-zA-Z0-9+/]{43}=(?:[^a-zA-Z0-9+/]|$)|https:\/\/script\.google\.com\/macros\/s\/[\w-]{25,}\/exec|sk-proj-[\w-]{20,}/.test(src))throw Error('Dosyada olası gizli bilgi: '+f)
}
const ps=cmd=>cp.execFileSync(path.join(process.env.SystemRoot,'System32/WindowsPowerShell/v1.0/powershell.exe'),['-NoProfile','-NonInteractive','-Command',cmd],{stdio:'inherit',windowsHide:true})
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