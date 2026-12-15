// Keep full sentences intact when a name or a Ren'Py tag interrupts the text.
function sentence_(row,target){
  if(!row||row.includes('PUFFYMARK')||/\\%|\n|\* thinking \*/.test(row))return null
  const tokens=[]
  const masked=row.replace(/\{[^}]*\}|\[[^\]]*\]|%[sd]|\b(?:TOBY|EMMA|CHARLOTTE|DARLENE|KATRINA|ERWIN|TRIS|PATRICIA|LISA|SHEILA|LAUREN|BEATRICE|CINDY)\b/g,s=>{
    tokens.push(s)
    return 'PUFFYMARK'+tokens.length+'END'
  })
  if(!tokens.length||tokens.length>16||!/[a-z]/.test(masked)||masked.length>5000)return null
  const value=LanguageApp.translate(masked,'en',target)
  if(!value||/[\[\]{}\r\n]/.test(value))return null
  let index=0,valid=true
  const restored=value.replace(/PUFFYMARK(\d+)END/gi,(_,id)=>{
    if(Number(id)!==index+1)valid=false
    return tokens[index++]||''
  })
  if(!valid||index!==tokens.length||/PUFFYMARK/i.test(restored))return null
  return restored
}

function cevir_(rows,target) {
  target=target||'tr'
  if(!['tr','fr','ru','de','en'].includes(target))throw Error('Dil')
  if(!Array.isArray(rows)||rows.length>16)throw Error("Paket boyutu geçersiz")
  const out=[]
  for(const row of rows){
    if(typeof row!=="string"||row.length>5000)throw Error("Geçersiz metin")
    try{
      const complete=sentence_(row,target)
      if(complete){out.push(complete);continue}
      // Keep numeric percentages inside the same sentence.
      const numbers=[]
      const masked=row.replace(/(\d+(?:[.,]\d+)?)\\%/g,(_,n)=>{numbers.push(n);return n+'%'})
      let value=masked.split(/(\{[^}]*\}|\[[^\]]*\]|\n|\\%|%[sd]|\b(?:Toby|Emma|Charlotte|Darlene|Katrina|Erwin|Tris|Patricia|Lisa|Sheila|Lauren|Beatrice|Cindy)\b)/g).map((part,i)=>{
        if(i%2||!/[a-z]/i.test(part))return part
        const text=part.trim()
        if(target==="tr"&&text==="* thinking *")return part.replace(text,"* iç ses *")
        const v=LanguageApp.translate(text,"en",target)
        if(!v||/[\[\]{}\r\n]/.test(v))return part
        return part.replace(text,()=>v)
      }).join("")
      if(numbers.length){
        let i=0,bad=false
        value=value.replace(/(\d+(?:[.,]\d+)?)\s*%|%\s*(\d+(?:[.,]\d+)?)/g,(match,left,right)=>{
          const n=left||right
          if(n!==numbers[i++])bad=true
          return target==='tr'?'\\%'+n:n+'\\%'
        })
        if(bad||i!==numbers.length)value=row
      }
      out.push(value)
    }catch(e){return {out,stop:true}}
  }
  return {out,stop:false}
}

function doPost(e){
 function reply_(value){return ContentService.createTextOutput(JSON.stringify(value)).setMimeType(ContentService.MimeType.JSON)}
 try{
 const text=e.postData.contents
 if(text.length>80000)throw Error()
 const data=JSON.parse(text),body=data.body
 const key=PropertiesService.getScriptProperties().getProperty('PUFFY_KEY')||'__KEY__'
 if(!/^[a-zA-Z0-9+/]{43}=$/.test(key))throw Error()
 const sig=Utilities.base64Encode(Utilities.computeHmacSha256Signature(body,key,Utilities.Charset.UTF_8))
 if(typeof data.sig!=='string'||data.sig.length!==sig.length)throw Error()
 let diff=0
 for(let i=0;i<sig.length;i++)diff|=sig.charCodeAt(i)^data.sig.charCodeAt(i)
 if(diff)throw Error()
 const payload=JSON.parse(body)
 if(!Number.isSafeInteger(payload.time)||Math.abs(Date.now()-payload.time)>180000||!(/^[a-f0-9]{32}$/).test(payload.nonce))throw Error()
 const lock=LockService.getScriptLock()
 lock.waitLock(3000)
 try{
 const cache=CacheService.getScriptCache()
 if(cache.get(payload.nonce))throw Error()
 cache.put(payload.nonce,'1',420)
 }finally{lock.releaseLock()}
 const result=JSON.stringify({nonce:payload.nonce,target:payload.target||"tr",data:cevir_(payload.rows,payload.target)})
 return reply_({body:result,sig:Utilities.base64Encode(Utilities.computeHmacSha256Signature(result,key,Utilities.Charset.UTF_8))})
 }catch(err){return reply_({error:'denied'})}
}