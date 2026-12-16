'use strict'
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),crypto=require('node:crypto')
const {version,candidate,verify}=require('./surumKontrol.cjs')
const {scenario}=require('./demo.cjs')
const root=path.resolve(__dirname,'..'),dist=path.join(root,'Dagitim')
const installer='Puffy-Kurulum-'+version+'.exe',src=path.join(root,installer)
const label='Puffy-'+version+'-'+candidate,output=path.join(dist,label+'.zip')
verify()
if(fs.existsSync(output))throw Error('Existing distribution preserved / Mevcut ZIP korunuyor')
if(fs.lstatSync(src).isSymbolicLink())throw Error('Unexpected installer path')
const ps=path.join(process.env.SystemRoot,'System32/WindowsPowerShell/v1.0/powershell.exe')
function run(command,env={}){
 return cp.execFileSync(ps,['-NoProfile','-NonInteractive','-Command',"$ErrorActionPreference='Stop';"+command],{encoding:'utf8',windowsHide:true,env:{...process.env,...env}}).trim()
}
if(run('[Reflection.AssemblyName]::GetAssemblyName($env:PUFFY_SETUP).Version.ToString()',{PUFFY_SETUP:src})!==version+'.0')throw Error('Installer version mismatch')
const tmp=fs.mkdtempSync(path.join(require('node:os').tmpdir(),'puffy-dist-')),stage=path.join(tmp,'files')
try{
 fs.mkdirSync(stage)
 const put=(name,text)=>fs.writeFileSync(path.join(stage,name),text.trim().replace(/\r?\n/g,'\r\n')+'\r\n','utf8')
 fs.copyFileSync(src,path.join(stage,installer))
 const sha=f=>crypto.createHash('sha256').update(fs.readFileSync(f)).digest('hex').toUpperCase()
 put('SHA256.txt',sha(path.join(stage,installer))+'  '+installer)
 const guide=(file,text)=>put(file,'Puffy '+version+' '+candidate+'   /   Windows x64   /   '+installer+'\n\n'+text)
 guide('BASLA.txt',[
  '1. ZIP’i çıkar. İmzasız test kurucusunu ayrı bir Puffy-Test klasöründe kullan. Güvenlik uyarısı alırsan dur ve korumayı açık tut.',
  '2. Demo · Son Vapur’u seç. Oyun dilini sağ üstten seç ve Demo çevirisi düğmesine bas. Bu örnek internetsiz çalışır.',
  '3. Önizlemede iki yolu da dene. Sorun bildir ile bir satırı kopyalayabilir veya TXT kaydedebilirsin. Paylaşmadan önce özel bilgileri çıkar.',
  '4. Ayarlar menüsünden efektleri kapatıp aç. Zil son 20 sonucu gösterir. Hata bildirimleri ekranda kalır.',
  '5. Gerçek oyunlar için izinli bir test kopyası kullan. Günlük kurulum ve profil klasörlerini paylaşma.'
 ].join('\n'))
 guide('START-EN.txt',[
  'Extract the ZIP. Use a separate Puffy-Test folder. This test installer is unsigned. Stop if Windows or antivirus software warns you. Keep protection enabled.',
  'Choose English at the bottom left after setup. Select the ferry demo. Pick Turkish, German or Russian at the top right, then translate the demo offline.',
  'Try both branches in Preview. Report a line by copying the text or saving it as TXT. Remove personal information before sharing.',
  'Turn effects off and on under Settings. The bell keeps the last 20 results until exit. Use only authorized test copies of games.'
 ].join('\n'))
 guide('START-DE.txt','ZIP entpacken und separat in Puffy-Test installieren. Das Testprogramm ist nicht signiert. Bei einer Sicherheitswarnung abbrechen und den Schutz aktiviert lassen.\nUnten links Deutsch als Sprache der Oberfläche auswählen. In der Demo oben rechts Deutsch wählen und die Demo offline übersetzen. Beide Wege in der Vorschau testen. Einen Bericht kopieren oder als TXT speichern. Persönliche Daten vor dem Teilen entfernen. Effekte unter Einstellungen ein- und ausschalten.')
 guide('TEST-RU.txt','Распакуйте ZIP и установите программу в отдельную папку Puffy-Test. Установщик без цифровой подписи. При предупреждении остановите установку и оставьте защиту включённой.\nВнизу слева выберите русский язык интерфейса, вверху справа — русский язык демоверсии. Запустите перевод без интернета и проверьте оба пути в предпросмотре. Скопируйте отчёт или сохраните его в TXT. Удалите личные данные перед отправкой. Проверьте переключатель эффектов в настройках.')
 for(const language of ['ru','de']){
  const source='The last ferry left twelve years ago.',translation=scenario(language).translations.get(source)
  if(!translation)throw Error('Demo sample missing')
  put('ORNEK-'+language.toUpperCase()+'.txt',JSON.stringify({format:'puffy-feedback-1',version:version+'.0',game:'LastFerry',language,id:'b2c1524fbc6f1d8d',source,translation,category:'fluency',scene:'script.rpy  ·  13  ·  narrator',note:language==='de'?'Beispielbericht zur ersten Zeile der Demo.':'Пример отчёта о первой строке демоверсии.',suggestion:''}))
 }
 const zip=path.join(tmp,label+'.zip')
 run('Add-Type -AssemblyName System.IO.Compression.FileSystem;[IO.Compression.ZipFile]::CreateFromDirectory($env:PUFFY_STAGE,$env:PUFFY_ZIP)',{PUFFY_STAGE:stage,PUFFY_ZIP:zip})
 fs.mkdirSync(dist,{recursive:true})
 if(fs.realpathSync(dist)!==dist)throw Error('Unexpected output path')
 fs.copyFileSync(zip,output,fs.constants.COPYFILE_EXCL)
 console.log(label,sha(output))
}finally{fs.rmSync(tmp,{force:true,recursive:true})}
