const fs=require('fs')
const sizes=[16,32,48,64,128]
const header=Buffer.alloc(6+16*sizes.length)
header.writeUInt16LE(1,2);header.writeUInt16LE(sizes.length,4)
let offset=header.length
const images=sizes.map((n,i)=>{
 const buf=Buffer.alloc(40+n*n*4+Math.ceil(n/32)*4*n)
 buf.writeUInt32LE(40);buf.writeUInt32LE(n,4);buf.writeUInt32LE(n*2,8);buf.writeUInt16LE(1,12);buf.writeUInt16LE(32,14)
 const h=6+16*i;header[h]=header[h+1]=n;header.writeUInt16LE(1,h+4);header.writeUInt16LE(32,h+6);header.writeUInt32LE(buf.length,h+8);header.writeUInt32LE(offset,h+12);offset+=buf.length
 for(let y=0;y<n;y++)for(let x=0;x<n;x++){
 let rgb=[0,0,0],alpha=0
 for(let a=0;a<4;a++)for(let b=0;b<4;b++){
 const u=(x+(a+.5)/4)*100/n,v=(y+(b+.5)/4)*100/n
 const circle=(cx,cy,r)=>Math.hypot(u-cx,v-cy)<r
 if(Math.hypot(Math.max(0,Math.abs(u-50)-25),Math.max(0,Math.abs(v-50)-25))>23)continue
 let color=[32,31,60]
 if(circle(31,55,15)||circle(49,42,21)||circle(68,53,17)||(u>31&&u<68&&v>45&&v<70))color=[194,176,255]
 if(circle(41,51,2.9)||circle(59,51,2.9)||(v>56&&circle(50,54,9)&&!circle(50,54,6)))color=[32,31,60]
 if(Math.abs(76-u)+Math.abs(25-v)<6)color=[118,244,205]
 alpha++;for(let k=0;k<3;k++)rgb[k]+=color[k]
 }
 let p=40+4*((n-1-y)*n+x)
 if(alpha)for(let k=0;k<3;k++)buf[p+k]=Math.round(rgb[2-k]/alpha)
 buf[p+3]=Math.round(alpha*255/16)
 }
 return buf
})
fs.writeFileSync('Puffy.ico',Buffer.concat([header,...images]))
