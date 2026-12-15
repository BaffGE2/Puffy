function cevir_(rows) {
  if(!Array.isArray(rows)||rows.length>16)throw Error("Paket boyutu geçersiz")
  const out=[]
  for(const row of rows){
    if(typeof row!=="string"||row.length>5000)throw Error("Geçersiz metin")
    try{
      const value=row.split(/(\{[^}]*\}|\[[^\]]*\]|\n|\\%|%[sd]|\b(?:Toby|Emma|Charlotte|Darlene|Katrina|Erwin|Tris|Patricia|Lisa|Sheila|Lauren|Beatrice|Cindy)\b)/g).map((part,i)=>{
        if(i%2||!/[a-z]/i.test(part))return part
        const text=part.trim()
        if(text==="* thinking *")return part.replace(text,"* iç ses *")
        const v=LanguageApp.translate(text,"en","tr")
        if(!v||/[\[\]{}\r\n]/.test(v))return part
        return part.replace(text,()=>v)
      }).join("")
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
 const key='__KEY__'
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
 const result=JSON.stringify({nonce:payload.nonce,data:cevir_(payload.rows)})
 return reply_({body:result,sig:Utilities.base64Encode(Utilities.computeHmacSha256Signature(result,key,Utilities.Charset.UTF_8))})
 }catch(err){return reply_({error:'denied'})}
}
