const fs=require('fs'),path=require('path'),root=process.argv[2]
const mode=process.argv[3]
const editing=['--edit','--google','--disable','--enable'].includes(mode)
if(!root||mode&&!editing&&!['--test','--tags','--preview','--backup','--restore'].includes(mode))throw Error('Geçersiz işlem')
if(mode==='--edit'&&!fs.existsSync('taslak.json'))throw Error('Taslak bulunamadı')
if(process.argv[3]==='--restore'){require('./geri.cjs')(root,process.argv[4]);process.exit(0)}
if(process.argv[3]==='--backup'){require('./koruma.cjs').snapshot();process.exit(0)}
if(['--edit','--google'].includes(process.argv[3])&&process.argv[4]!=='opus.pending.json')require('./koruma.cjs').snapshot()
const {info,files}=require('./Motor/scan.cjs').scan(root)
const target=process.env.PUFFY_TARGET||'tr'
if(!['tr','de','fr','ru','en'].includes(target))throw Error('Dil')
const turkish=target==='tr'

const special=files.has('story/episode1.rpy')&&files.has('scripts/memories.rpy')&&fs.existsSync(path.join(root,'season_1.rpa'))
if(!special&&path.resolve('.')===__dirname)throw Error('Ayrı oyun profili gerekli')
if(!fs.existsSync('tr.json'))fs.writeFileSync('tr.json','{}',{flag:'wx'})
function syncInfo(){
 const stage='oyun.json.'+require('node:crypto').randomUUID()+'.tmp'
 try{fs.writeFileSync(stage,JSON.stringify(info),{flag:'wx'});fs.renameSync(stage,'oyun.json')}
 finally{if(fs.existsSync(stage))fs.unlinkSync(stage)}
}
function scanOnly(){
 if(editing)throw Error('Bu oyun ve dil için düzenlenebilir metin yok')
 if(!process.argv.includes('--test'))syncInfo()
 process.exit(0)
}
if(info.lang)scanOnly()
const crypto=require('crypto')
const id=s=>crypto.createHash('sha256').update(s).digest('hex').slice(0,16)
const ui=new Map(fs.readFileSync(path.join(__dirname,'arayuz.txt'),'utf8').trim().split(/\r?\n/).map(x=>x.split('|')))
const {local,valid}=require('./kalite.cjs')
const menus=require('./menus.cjs')
const checkLanguage=require('./denetim.cjs')
const screens=new Set(),notices=new Set(),rows=[],counts={}
if(!turkish){
 // Default interface labels are not evidence of readable dialogue.
 // Keep known UI labels in the patch without fabricating rows in compiled-only games.
 if(special)for(const k of ui.keys())if(/[a-z]/i.test(k))screens.add(k)
 ui.clear()
 for(const [key,labels] of menus)if(labels[target])ui.set(key,labels[target])
}
for(const [name,s] of files){
 for(const t of s.matchAll(/^\s*(?:\$\s*\w+\s*=\s*renpy\.input|show\s+screen\s+ui_message)\s*\(\s*"([^"\\\r\n]+)"\s*[,)]/gm)){
 if(!ui.has(t[1])&&/\p{L}/u.test(t[1])&&!/[{}\[\]%]/.test(t[1]))screens.add(t[1])
 }
 for(const n of s.matchAll(/^\s*(?:\$\s*)?(?:renpy\.notify|Notify)\s*\(\s*(?:_\(\s*)?(["'])((?:\\.|(?!\1)[^\\\r\n])+)\1\s*\)/gm))notices.add(n[2].replace(/\\(["'\\n])/g,(_,x)=>x==='n'?'\n':x))
 if(!special)for(const x of s.matchAll(/^\s*(?:textbutton|text|label)\s+_\(\s*"([^"\\\r\n]+)"\s*\)/gm)){
 const src=x[1]
 if(!ui.has(src)&&/[a-z]/i.test(src)&&!/[{}\[\]%]/.test(src))screens.add(src)
 }
 if(special&&!/^story\/episode\d+\.rpy$/.test(name))continue
 if(!special&&/(^|\/)(?:options|gui|screens|styles|definitions)\.rpy$/i.test(name))continue
 let inStory=special,scene=0,branch=0,previousIndent=null
 const lines=s.split(/\r?\n/)
 counts[name]=0
 for(let j=0;j<lines.length;j++){
 let line=lines[j]
 if(/^\s*(?:label|scene|jump|return|call)\b/.test(line)){scene=j+1;branch=0;previousIndent=null}
 if(/^\s*(?:menu|if|elif|else|while)\b.*:\s*(?:#.*)?$/.test(line))branch=j+1
 if(!special){
 line=line.replace(/^(\s*)(?:(\w+)(?:\s+\w+)*\s+)?'((?:\\.|[^'\\])*)'(\s*(?:if [^:]+)?(?:\:|with \w+)?\s*(?:#.*)?)$/,(_,pad,w,t,tail)=>pad+(w?w+' ':'')+'"'+t.replace(/(?<!\\)"/g,'\\"')+'"'+tail)
 line=line.replace(/^(\s*\w+)(?:\s+[@\w]+)+\s+(".*")(\s*(?:with \w+)?\s*)$/,'$1 $2$3').replace(/"\s+with\s+\w+\s*$/,'"')
 if(/^label\s+/.test(line))inStory=true
 else if(/^\S/.test(line)&&!line.startsWith('#'))inStory=false
 if(!inStory)continue
 }
 line=line.replace(/^\s*call sms_\w+\("[^"]+",\s*("(?:[^"\\]|\\.)*").*$/, "sms $1")
 while((line.match(/(?<!\\)"/g)||[]).length%2 && j+1<lines.length && !line.trimStart().startsWith('#') && /^\s*(?:\w+\s+)?"/.test(line))line+=' '+lines[++j].trim()
 const m=line.replace(/\s*\(csq\s*=.*\)\s*:\s*$/,":").match(/^\s*(?:(\w+)\s+)?"((?:[^"\\]|\\.)*)"\s*(?:if [^:]+)?(:)?\s*(?:#.*)?$/)
 if(!m||/^(play|scene|show|voice|image|text|hide|pause|call|jump|return|stop|with|queue)$/.test(m[1]))continue
 const src=m[2].replace(/\\(["'\\n])/g,(_,x)=>x==='n'?'\n':x).replace(/ +/g,' ')
 if(!special&&!/[A-Za-z]/.test(src.replace(/\{[^}]+\}|\[[^\]]+\]/g,'')))continue
 const indent=line.length-line.trimStart().length
 if(m[3]||previousIndent!==null&&indent!==previousIndent)branch=j+1
 previousIndent=indent
 rows.push({file:name,line:j+1,scene,branch,who:m[1]|| (m[3]?'menu':'narrator'),id:id(src),src})
 counts[name]++
 }
}
for(const src of screens)rows.push({file:'UI',line:0,who:'screen',src,id:id(src)})
for(const src of notices)if(!ui.has(src))rows.push({file:'Bildirimler',line:0,who:'notify',src,id:id(src)})
info.lines=rows.length
 if(!rows.length)scanOnly()
 rows.sort((a,b)=>a.file.localeCompare(b.file)||a.line-b.line)

if(process.argv.includes('--preview'))console.log(rows.slice(0,18).map(r=>[r.id,r.src.replace(/\{[^}]*\}/g,'').slice(0,32)]))
if(process.argv.includes('--tags'))console.log(rows.slice(0,15).map(r=>r.src.replace(/\{i\}.*/,'{i}')))
const tr=JSON.parse(fs.readFileSync('tr.json','utf8'))
const additions=fs.existsSync('yeni.json')?JSON.parse(fs.readFileSync('yeni.json','utf8').replace(/^\uFEFF/,'')):{}
if(!additions||typeof additions!=='object'||Array.isArray(additions))throw Error('JSON nesnesi gerekli')
for(const [k,v] of Object.entries(additions)){
 if(!/^[0-9a-f]{16}$/.test(k)||typeof v!=='string'||!v.trim()||v.includes('\uFFFD'))throw Error('Geçersiz kayıt '+k)
 if(Object.hasOwn(tr,k)&&tr[k]!==v)throw Error('Mevcut çeviri korunuyor '+k)
 tr[k]=v
}
if(process.argv[3]==='--google'){
 const pack=require('./paylas.cjs')
 const raw=pack.read(process.argv[4])
 const portable=path.extname(process.argv[4]).toLowerCase()==='.puffypack'||raw?.format==='puffy-pack-1'
 const incoming=portable?pack.unpack(raw,rows,target):raw
 if(!incoming||typeof incoming!=='object'||Array.isArray(incoming))throw Error('Geçersiz çeviri dosyası')
 const before=portable&&fs.existsSync('katalog.json')?new Set(JSON.parse(fs.readFileSync('katalog.json','utf8')).filter(x=>x.tr).map(x=>x.id)):new Set()
 if(process.argv[5]){
 const packet=process.argv[5]
 if(!['Opus-Deneme.opus','Opus-Paket.opus'].includes(packet))throw Error('Paket geçersiz')
 const ids=new Set(JSON.parse(fs.readFileSync(packet,'utf8')).map(r=>r.id))
 if(Object.keys(incoming).some(k=>!ids.has(k)))throw Error('Farklı paket')
 }
 const lookup=new Map(rows.map(r=>[r.id,r.src]))
 let count=0
 for(const [key,value] of Object.entries(incoming)){
 const src=lookup.get(key)
 if(!src||before.has(key)||Object.hasOwn(tr,key)||typeof value!=='string'||!value.trim()||value===src||value.length>src.length*5+100||/[\r\x00-\x09\uFFFD]/.test(value))continue
 if(!pack.transferable(src,value))continue
 additions[key]=tr[key]=value;count++
 }
 if(!count&&!portable)throw Error('Yeni geçerli çeviri yok')
 if(portable)info.imported=count
}
const prefFile=process.argv[3]==='--edit'?'taslak.json':'duzen.json'
const prefs=fs.existsSync(prefFile)?JSON.parse(fs.readFileSync(prefFile,'utf8').replace(/^\uFEFF/,'')):{edits:{},terms:{}}
const profile=require('./dil.cjs')(prefs)
const scene=require('./sahne.cjs')(rows,target)
const entries=new Map()
const tokens=s=>JSON.stringify(s.match(/\[[^\]]+\]|\{[^}]+\}/g)||[])
for(const r of rows){
 let dest=profile(r.src,r.id,(target==='en'?r.src:undefined)??(r.who==='screen'?menus.get(r.src)?.[target]:undefined)??scene.suggest(r.src)??(special||r.who==='screen'?local(r.src,target):undefined)??tr[r.id])
 const timing=special&&/^(?:\{i\})?(?:Lauren|Lisa|Tris|Bea|LAUREN)(?:\{\/i\})?[!?.]*$/.test(r.src)||/^(?:[. ]|\{w\})+$/.test(r.src)&&r.src.includes('{w}')||/^(?:\d+|\[\w+(?:![cu])?\])[!?.,…]*$/.test(r.src)
 if(timing&&(!dest||(/^\[\w+(?:![cu])?\][!?.,…]*$/.test(r.src)&&!Object.hasOwn(prefs.edits,r.id)&&!Object.hasOwn(prefs.terms,r.src))))dest=r.src
 if(!dest)continue
 if(turkish&&special&&!dest.includes("{i}") && r.src.includes('* thinking *'))dest=r.src.replace('* thinking *','* iç ses *').replace(/(?<=\{i\}).*(?=\{\/i\})/s,()=>dest)
 if(special&&turkish&&!Object.hasOwn(prefs.edits,r.id)&&!Object.hasOwn(prefs.terms,r.src)){
 if(r.src.includes('{/size}{i}\n'))dest=dest.replace('{/size}\n{i}','{/size}{i}\n')
 if(r.src.includes('acting like she deserves everything.')&&r.src.split('\n').length===3)dest=dest.replace('Şimdi de öyle. Konuşuyorum','Şimdi de öyle.\nKonuşuyorum')
 if(r.src.includes('Have you ever worked as a real estate agent before?'))dest=dest.replace('hâlâ arıyoruz. Daha önce','hâlâ arıyoruz.\nDaha önce')
 }
 if(tokens(dest)!==tokens(r.src)||!dest||(turkish&&dest===r.src&&!timing&&!Object.hasOwn(prefs.edits,r.id)))throw Error(r.id)
 entries.set(r.src,dest)
}
const seenIds=new Set(rows.map(r=>r.id))
if(special&&Object.keys(tr).some(k=>!seenIds.has(k)))throw Error('Eşleşmeyen kayıt')
const literal=s=>'u'+JSON.stringify(s).replace(/[^\x00-\x7f]/g,c=>'\\u'+c.charCodeAt(0).toString(16).padStart(4,'0'))
const ep=rows.filter(r=>r.file==='story/episode1.rpy')
if(turkish&&special&&ep.length!==649)throw Error('Bölüm eksik')
const dict=m=>[...m].map(([s,v])=>'        '+literal(s)+': '+literal(v)+',').join('\n')
const rel={dad:'ev sahibi',father:'ev sahibi',mother:'ev sahibesi',mom:'ev sahibesi',mommy:'ev sahibesi',sister:'ev arkadaşı',brother:'ev arkadaşı',sis:'ev arkadaşı',kids:'kiracılar',son:'kiracı',daughter:'kiracı',children:'kiracı',parents:'ev sahipleri',family:'hane'}
if(!turkish){
 const [owner,host,mate,tenants,tenant,owners,home]={
 de:['Vermieter','Vermieterin','Mitbewohner','Mieter','Mieter','Vermieter','Haushalt'],
 fr:['propriétaire','propriétaire','colocataire','locataires','locataire','propriétaires','foyer'],
 ru:['хозяин','хозяйка','сосед','жильцы','жилец','хозяева','дом'],
 en:['landlord','landlady','roommate','tenants','tenant','landlords','household']}[target]
 Object.assign(rel,{dad:owner,father:owner,mother:host,mom:host,mommy:host,sister:target==='de'?'Mitbewohnerin':target==='ru'?'соседка':mate,brother:mate,sis:mate,kids:tenants,children:tenants,son:tenant,daughter:target==='de'?'Mieterin':target==='ru'?'жилица':tenant,parents:owners,family:home})
}
const gameLines=new Map()
for(let r of rows){
 if(!entries.has(r.src))continue
 const key=r.src.replaceAll('\\%','%%')
 const v=entries.get(r.src).replace(/\[(\w+)(![cu])?\]/g,(all,k,f)=>{
 if(!special||!Object.hasOwn(rel,k))return all
 let w=rel[k]
 if(['mom','dad','father','sis'].includes(k))w=['mom'].includes(k)?'Charlotte':k==='sis'?'Tris':'Erwin'
 if(target==='ru')w=({Charlotte:'Шарлотта',Erwin:'Эрвин',Tris:'Трис'})[w]||w
 if(turkish){
 if(k==='mom' && r.file==='story/episode1.rpy' && r.line===638)w='ev sahibesi'
 if(k==='sister' && r.file==='story/episode1.rpy' && r.line===42)w='ev arkadaşı'
 if(k==='children')w='kiracılar'
 if(k==='daughter' && r.file==='story/episode1.rpy' && r.line===354)w='kiracım'
 if(k==='sister' && r.file==='story/episode1.rpy' && [190,500].includes(r.line))w='Tris'
 if(k==='sister' && r.file==='story/episode1.rpy' && r.line===964)w='ev arkadaşın'
 if(k==='sister' && r.file==='story/episode1.rpy' && r.line===481)return 'ev arkadaşın'
 if(['sister','brother'].includes(k)&&/senin |yanında ya|itiraf/.test(entries.get(r.src)))w='ev arkadaşın'
 }
 if(f==='!u')return w.toLocaleUpperCase(target)
 return f||entries.get(r.src).replace(/^.*\n/,'').replace(/^\{i\}/,'').startsWith(all)?w[0].toLocaleUpperCase(target)+w.slice(1):w
 })
 gameLines.set(key,v.replaceAll('\\%','%%'))
 if(screens.has(r.src)||notices.has(r.src))ui.set(r.src,v)
 if(r.who==='sms'){
 const parts=v.split('\n')
 if(parts.length!==r.src.split('\n').length)throw Error('SMS satır sayısı '+r.id)
 ui.set(key,v)
 r.src.split('\n').forEach((line,i)=>{if(line.trim())ui.set(line.trim(),parts[i].trim())})
 }
}
const prefixes={de:['Seite','Episode','Staffel'],ru:['Страница','Эпизод','Сезон'],fr:['Page','Épisode','Saison'],tr:['Sayfa','Bölüm','Sezon'],en:['Page','Episode','Season']}[target]
const patch=`init 995 python:
    _opus2_before = config.say_menu_text_filter
    _opus2_text_before = config.replace_text
    _opus2_lines = {
${dict(gameLines)}
    }
    _opus2_ui = {
${dict(ui)}
    }
    def _opus2_say(value):
        if value in _opus2_lines:
            if value != _opus2_lines[value] and not getattr(_opus2_say, "puffy_matched", False):
                _opus2_say.puffy_matched = True
                _opus2_status("matched")
            return _opus2_lines[value]
        return _opus2_before(value) if _opus2_before else value
    def _opus2_text(value):
        if _opus2_text_before:
            value = _opus2_text_before(value)
        key = value.strip()
        if key in _opus2_ui:
            return value.replace(key, _opus2_ui[key])
        if key.startswith("Page ") and key[5:].isdigit():
            return ${literal(prefixes[0]+" ")} + key[5:]
        if key.startswith("Episode ") and key[8:].isdigit():
            return ${literal(prefixes[1]+" ")} + key[8:]
        if key.startswith("season ") and key[7:].isdigit():
            return ${literal(prefixes[2]+" ")} + key[7:]
        if ${special&&turkish?"True":"False"} and "Gallery Image" in key:
            return value.replace("Gallery Image", u"Galeri görseli").replace("Important for Tris' path", u"Tris için önemli")
        return value
    if hasattr(config, "notify") and callable(config.notify):
        _puffy_previous_notify = config.notify
        def _puffy_notify(message):
            return _puffy_previous_notify(_opus2_ui.get(message, message))
        config.notify = _puffy_notify
    config.say_menu_text_filter = _opus2_say
    config.replace_text = _opus2_text
    config.window_title = u"Puffy ${target.toUpperCase()} | " + (config.window_title or u"")
    def _opus2_status(state):
        import os
        folder = os.environ.get("OPUS_TEST_DIR")
        session = os.environ.get("PUFFY_SESSION")
        if folder and session and len(session) == 32 and session.isalnum():
            try:
                with open(os.path.join(folder, "durum.txt"), "w") as marker:
                    marker.write("PUFFY2 " + session + " ${target} " + state)
            except (IOError, OSError, UnicodeError):
                pass
    _opus2_status("loaded")
`
const {numericFlag}=require('./sayi.cjs')
function flags(src,tr){
 if(!tr)return ''
 const strip=s=>s.replace(/\[[^\]]+\]|\{[^}]+\}/g,'')
 const a=strip(src),b=strip(tr)
 const problem=numericFlag(src,tr,target)
 if(problem)return problem
 if(target==='de'&&require('./almanca.cjs').germanIssue(src,tr))return 'german'
 if(target==='ru'&&require('./rusca.cjs').russianIssue(src,tr))return 'russian'
 if(b.length>Math.max(80,2*a.length))return 'length'
 return scene.risk(src,tr)||checkLanguage(src,tr,target)
}
const catalog=rows.map(r=>{const tr=entries.get(r.src)||'';return {...r,tr,flag:flags(r.src,tr)}})
info.warnings=new Set(catalog.filter(r=>r.flag).map(r=>r.id)).size
const todo=[...new Map(catalog.filter(r=>!r.tr).reverse().map(r=>[r.id,r])).values()].reverse()
const missing=[...notices].filter(k=>!ui.get(k))
const totals=new Map(), pendingIds=new Set(todo.map(r=>r.id))
for(const {file,tr} of catalog){
 if(!totals.has(file))totals.set(file,{file,total:0,done:0})
 const g=totals.get(file);g.total++;if(tr)g.done++
}
const stats=[...totals.values()].sort((a,b)=>a.file.localeCompare(b.file))
const assert=require('node:assert/strict')
assert(!patch.includes('\uFFFD')&&!patch.includes('undefined'))
const built=new Map(patch.split('    _opus2_ui = {')[0].split('\n').filter(l=>l.startsWith('        u"')).map(l=>JSON.parse('['+l.trim().slice(1,-1).replace('": u"','","')+']')))
for(const [k,v] of gameLines){
 assert(v.trim()&&built.get(k)===v)
 const tags=x=>x.match(/\{[^}]+\}|\[toby!c\]/g)||[]
 assert.deepEqual(tags(v),tags(k))
}
if(turkish)for(const k of ['NEW GAME','OPTIONS','Music Volume',...notices])if(!missing.includes(k))assert(ui.get(k))
const report={title:path.basename(path.dirname(root)),stats,unique:entries.size,left:todo.length,notifications:notices.size,missing}
const json=x=>JSON.stringify(x,null,2)
const html=fs.readFileSync(path.join(__dirname,'panel.html'),'utf8').replace('/*DATA*/',()=>JSON.stringify({report,todo}).replaceAll('<','\\u003c'))
if(!process.argv.includes('--test')){
 info.review=fs.existsSync('inceleme.json')?Object.keys(JSON.parse(fs.readFileSync('inceleme.json','utf8'))).filter(k=>pendingIds.has(k)).length:0;info.done=entries.size;info.total=entries.size+todo.length
 function save(file,data){
 if(fs.existsSync(file)&&fs.readFileSync(file,'utf8')===data)return
 const stage=file+'.'+crypto.randomUUID()+'.tmp'
 try{fs.writeFileSync(stage,data,{flag:'wx'});fs.renameSync(stage,file)}
 finally{if(fs.existsSync(stage))fs.unlinkSync(stage)}
 }
 info.disabled=require('./yama.cjs').apply(patch,process.argv[3],save)
 save('katalog.json',json(catalog))
 save('rapor.json',json(report))
 save('CeviriPaneli.html',html)
 save('siradaki.json',json(todo.slice(0,40)))
 save('Opus-Paket.opus',json(todo.map(r=>({id:r.id,text:r.src}))))
 save('Opus-Deneme.opus',json(todo.slice(0,10).map(r=>({id:r.id,text:r.src}))))
 save('sayac.txt',entries.size+' / '+(entries.size+todo.length)+'   •   '+todo.length+' eksik metin')
 if(Object.keys(additions).length){
 const orig=fs.readFileSync('tr.json','utf8')
 if(json(tr)!==orig){save('tr.onceki.json',orig);save('tr.json',json(tr))}
 }

 if(prefFile==='taslak.json'){
 if(fs.existsSync('duzen.json'))save('duzen.onceki.json',fs.readFileSync('duzen.json','utf8'))
 save('duzen.json',json(prefs))
 }
 syncInfo()
}
console.log('Hazir:',entries.size,'Bekleyen:',todo.length,'Bildirim:',notices.size-missing.length,'/',notices.size)