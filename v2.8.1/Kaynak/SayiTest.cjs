'use strict'
const assert=require('node:assert/strict')
const {numericFlag:f}=require('./sayi.cjs')
const tr=(a,b)=>f(a,b,'tr')
for(const [a,b] of [['7 days','Yedi gün'],['{i}10 rooms, 8 bathrooms{/i}','{i}On oda, sekiz banyo{/i}'],['$1,000','1000 dolar'],['100k','100.000'],['11 AM','11.00'],['6PM','18:00'],['12AM','00:00'],['03:30PM','15:30'],['12 PM','12:00']])assert.equal(tr(a,b),'',a)
for(const [a,b] of [['7 days','Sekiz gün'],['$1,000','1000 TL'],['$100','100 TL'],['2k','2.000 dolar'],['100k','10.000'],['12AM','12:00'],['03:30PM','03:30'],['07','Yedi'],['7','yedi bin'],['7','on yedi'],['20%','yirmi'],['18th','on'],['[name] 7','Yedi'],['$1,000','1.001 dolar'],['$1,000','10.00 dolar']])assert(tr(a,b),a+' '+b)
assert.equal(f('7 days','Yedi gün','de'),'number')
assert.equal(tr('{i}Hello{/i}','Merhaba'),'format')
console.log('PASS QA amounts, markup, Turkish numerals and times')
