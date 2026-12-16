'use strict'
const languages=['tr','de','en','fr','ru']
const phrases=[
['No worries.','Sorun değil.','Kein Problem.','No worries.','Pas de souci.','Без проблем.'],
['Thank you!','Teşekkürler!','Danke!','Thank you!','Merci !','Спасибо!'],
['Love you!','Seni seviyorum!','Ich liebe dich!','Love you!','Je t’aime !','Люблю тебя!'],
['Of course not.','Tabii ki hayır.','Natürlich nicht.','Of course not.','Bien sûr que non.','Конечно нет.'],
['Deal!','Anlaştık!','Abgemacht!','Deal!','Marché conclu !','Договорились!'],
['Okay.','Tamam.','Okay.','Okay.','D’accord.','Хорошо.'],
['Okay!','Tamam!','Okay!','Okay!','D’accord !','Хорошо!'],
['Sunday','Pazar','Sonntag','Sunday','Dimanche','Воскресенье'],
['A few hours later','Birkaç saat sonra','Ein paar Stunden später','A few hours later','Quelques heures plus tard','Несколько часов спустя'],
['{i}rock{/i}','Taş','Stein','Rock','Pierre','Камень'],
['{i}paper{/i}','Kâğıt','Papier','Paper','Feuille','Бумага'],
['{i}scissors{/i}','Makas','Schere','Scissors','Ciseaux','Ножницы'],
['{i}ask for proof{/i}','Kanıt iste','Beweise verlangen','Ask for proof','Demander une preuve','Попросить доказательства'],
['{i}say nothing{/i}','Hiçbir şey söyleme','Nichts sagen','Say nothing','Ne rien dire','Промолчать'],
['{i}look while she changes{/i}','Üstünü değiştirirken ona bak','Ihr beim Umziehen zusehen','Watch her change','La regarder se changer','Смотреть, как она переодевается'],
['{i}be a good boy{/i}','Uslu dur','Brav sein','Be a good boy','Rester sage','Вести себя хорошо'],
["You're the hottest of them all!",'İçlerinde en çekici sensin!','Du bist die Heißeste von allen!',"You're the hottest of them all!",'C’est toi la plus sexy !','Ты самая горячая!'],
["Your age? What's that supposed to mean?",'Yaşın mı? Ne demek istiyorsun?','Dein Alter? Was soll das heißen?',"Your age? What's that supposed to mean?",'Ton âge ? Qu’est-ce que tu veux dire ?','Твой возраст? Что ты имеешь в виду?'],
['But I thought you said my cut is 20\\% of the profit.','Ama kârdan payımın \\%20 olduğunu söylemiştin diye hatırlıyorum.','Ich dachte, ich bekomme 20\\% vom Gewinn.','But I thought you said my cut is 20\\% of the profit.','Mais tu m’avais dit que j’aurais 20\\% des bénéfices, non ?','Но мы же договорились, что я получу 20\\% прибыли.'],
['Hi. My name is Toby, but if you feel like another name will suit me better, feel free to change it.','Selam, ben Toby. Bana başka bir isim daha çok yakışır diyorsan değiştirebilirsin.','Hi, ich bin Toby. Wenn ein anderer Name besser zu mir passt, kannst du ihn gern ändern.',null,'Salut, moi c’est Toby. Si tu trouves qu’un autre prénom m’irait mieux, tu peux le changer.','Привет, я Тоби. Если тебе кажется, что мне больше подойдёт другое имя, можешь его изменить.'],
['Umm... Well my dad and his dad were best friends in college. They got rich together and we kinda grew up together.','Şey… Benim babamla onun babası üniversitede çok yakın arkadaşmış. Birlikte zengin olmuşlar. Biz de neredeyse birlikte büyüdük.'],
['My problem is the fact that you made her out to be a whore in front of your business partners!','Benim derdim, onu iş ortaklarının gözünde bir fahişe gibi göstermen!'],
["Oh please. Look at him. He's no older than us, yet he fucks his boss who is 20 years older than he is. He must be a great lay.",'Hadi oradan! Şuna bak, bizim yaşımızda ama kendinden 20 yaş büyük patronuyla yatıyor. Yatakta bayağı iyi olmalı.']
]
for(const row of `Monday|Pazartesi|Montag|Lundi|Понедельник
Tuesday|Salı|Dienstag|Mardi|Вторник
Wednesday|Çarşamba|Mittwoch|Mercredi|Среда
Thursday|Perşembe|Donnerstag|Jeudi|Четверг
Friday|Cuma|Freitag|Vendredi|Пятница
Saturday|Cumartesi|Samstag|Samedi|Суббота
A few minutes later|Birkaç dakika sonra|Ein paar Minuten später|Quelques minutes plus tard|Несколько минут спустя
Later that day|Aynı gün biraz sonra|Später am selben Tag|Plus tard dans la journée|Позже в тот же день
The next morning|Ertesi sabah|Am nächsten Morgen|Le lendemain matin|На следующее утро
A short time later|Kısa bir süre sonra|Kurz darauf|Peu après|Вскоре
One hour later|Bir saat sonra|Eine Stunde später|Une heure plus tard|Час спустя
Two hours later|İki saat sonra|Zwei Stunden später|Deux heures plus tard|Два часа спустя
Five minutes later|Beş dakika sonra|Fünf Minuten später|Cinq minutes plus tard|Пять минут спустя
During the next 7 weeks|Sonraki 7 hafta boyunca|In den folgenden 7 Wochen|Au cours des 7 semaines suivantes|В течение следующих 7 недель
Some time later|Bir süre sonra|Einige Zeit später|Quelque temps plus tard|Некоторое время спустя
Half an hour later|Yarım saat sonra|Eine halbe Stunde später|Une demi-heure plus tard|Полчаса спустя`.split('\n')){
 const [s,t,d,f,r]=row.split('|');phrases.push([s,t,d,s,f,r])
}
for(const n of [2,10,20])phrases.push([n+' minutes later',n+' dakika sonra',n+' Minuten später',null,n+' minutes plus tard',n+(n===2?' минуты':' минут')+' спустя'])
for(const n of [1,2])phrases.push([n+(n===1?' hour':' hours')+' later',n+' saat sonra',n+(n===1?' Stunde':' Stunden')+' später',null,n+(n===1?' heure':' heures')+' plus tard',n+(n===1?' час':' часа')+' спустя'])
for(const p of phrases){
 if(p[0].startsWith('But I thought you said'))p[5]='Но ты же говорила, что моя доля — 20\\% прибыли.'
 if(p[0].startsWith('Umm... Well my dad'))p.push('Ähm… Unsere Väter waren schon im Studium beste Freunde. Sie sind zusammen reich geworden, und wir beide sind praktisch miteinander aufgewachsen.',null,'Euh… Mon père et le sien étaient meilleurs amis à la fac. Ils ont fait fortune ensemble, et nous, on a quasiment grandi ensemble.','Ну… Наши отцы были лучшими друзьями ещё в колледже. Они вместе разбогатели, а мы с ним, можно сказать, выросли бок о бок.')
 if(p[0].startsWith('My problem is the fact'))p.push('Mich stört, dass du sie vor deinen Geschäftspartnern wie eine Hure hast dastehen lassen!',null,'Ce qui me dérange, c’est que tu l’as fait passer pour une pute devant tes associés !','Меня бесит, что ты выставил её шлюхой перед своими деловыми партнёрами!')
 if(p[0].startsWith('Oh please. Look'))p.push('Ach komm! Schau ihn dir an. Er ist nicht älter als wir und schläft mit seiner 20 Jahre älteren Chefin. Der muss echt gut im Bett sein.',null,'Oh, arrête ! Regarde-le. Il n’est pas plus vieux que nous et il couche avec sa patronne qui a 20 ans de plus que lui. Il doit être sacrément doué au lit.','Да ладно! Ты только посмотри на него. Он не старше нас, а спит с начальницей, которая на 20 лет его старше. Видимо, в постели он очень хорош.')
}
phrases.push(
 ["Umm... Nah! \nI'm comfortable.","Hımm… Yok!\nBöyle rahatım.","Ähm… Nein!\nSo ist es bequem.",null,"Euh… Non !\nJe suis bien comme ça.","Эм… Нет!\nМне и так удобно."],
 ["Whatever!\nI'll go grab something to drink from the bar. Want anything?","Neyse!\nBardan içecek bir şeyler alacağım. Bir şey ister misin?","Wie auch immer!\nIch hole mir was zu trinken. Willst du auch was?",null,"Bref !\nJe vais chercher un verre au bar. Tu veux quelque chose ?","Ладно!\nСхожу за выпивкой в бар. Тебе что-нибудь взять?"],
 ["So I'll give you a chance. If you manage to sell the apartment, you get 20\\% of the profit.","Sana bir şans vereceğim. Daireyi satarsan kârın \\%20’si senin.","Ich gebe dir eine Chance. Wenn du die Wohnung verkaufst, bekommst du 20\\% vom Gewinn.",null,"Je vais te donner ta chance. Si tu vends l’appartement, tu touches 20\\% des bénéfices.","Дам тебе шанс. Если продашь квартиру, получишь 20\\% прибыли."],
 ["You're in a relationship with another woman even though you're not 100\\% sure you're a lesbian. Most likely you had some failed relationships and your heart got broken so badly, that you lost trust in men.","Lezbiyen olduğundan \\%100 emin değilsin ama bir kadınla birliktesin. Herhâlde birkaç ilişkin kötü bitti ve kalbin öyle kırıldı ki erkeklere güvenini kaybettin.","Du bist mit einer Frau zusammen, obwohl du dir nicht zu 100\\% sicher bist, ob du lesbisch bist. Vermutlich haben dich ein paar gescheiterte Beziehungen so verletzt, dass du Männern nicht mehr vertraust.",null,"Tu sors avec une femme alors que tu n’es pas sûre à 100\\% d’être lesbienne. Tu as sans doute vécu des ruptures si douloureuses que tu as perdu confiance en les hommes.","Ты встречаешься с женщиной, хотя не уверена на 100\\%, что ты лесбиянка. Наверное, после нескольких неудачных отношений тебе было так больно, что ты перестала доверять мужчинам."]
)
const conversation=new Map([
 ["Do you know how to give hand massages?","El masajı yapmayı biliyor musun?"],
 ["Even if I do, why do you think I'd give you one?","Bilsem bile sana niye masaj yapayım ki?"],
 ["Because I'm your little [sister] and my hand hurts from too much writing.","Çünkü biz [sister]yız. O kadar çok yazdım ki elim ağrıyor."],
 ["Thank you! You're the best big [brother] I could have ever asked for.","Sağ ol! Senin gibi bir [brother] daha bulamam."],
 ["Wait for my call. I'll be in touch when I need you here!","Benden haber bekle. Sana burada ihtiyacım olunca ararım!"],
 ["Can't wait for your call. I love hearing your voice.","Aramanı iple çekiyorum. Sesini duymak çok hoşuma gidiyor."],
 ["Be good and take good care of your [sister]. Okay?","Uslu dur, [sister]na da iyi bak. Tamam mı?"],
 ["See you tonight or hopefully tomorrow morning!","Akşam görüşürüz! Hatta umarım yarın sabah görüşürüz!"],
 ["Umm... Do you have something in your pocket?","Şey… Cebinde bir şey mi var?"],
 ["Of course not! Let me tell you a secret.","Tabii ki hayır! Sana bir sır vereyim."],
 ["You know [toby!c]? I'm glad that you broke up with your girlfriend. I was going to feel bad for fucking you while you're in a relationship.","Biliyor musun [toby!c]? Kız arkadaşından ayrıldığına sevindim. Senin biriyle ilişkin varken birlikte olsaydık kendimi kötü hissederdim."],
 ["Maybe, but I was horny all week, so sooner or later I would have called.","Belki ama bütün hafta canım seni çekti. Er ya da geç arardım zaten."],
 ["The fact that I didn't let you fuck me on the beach. I was horny the whole week after that.","Sahilde seninle birlikte olmayı reddetmem. Sonrasında bir hafta boyunca canım seni çekti."],
 ["She's my girlfriend.","O benim kız arkadaşım."],
 ["She cares too much about me, but she hates to admit it.","Beni çok önemsiyor ama bunu bir türlü kabul etmek istemiyor."],
 ["{size=12}{color=#FDCA6E}* thinking *{/color}{/size}\n{i}Someone's in trouble.{/i}","{size=12}{color=#FDCA6E}* iç ses *{/color}{/size}\n{i}Birilerinin başı dertte.{/i}"]
])
const thoughts=[
 ["I used to be in the same class as her [sister], Cindy. That's how we met.","Emma’nın [sister] olan Cindy’yle aynı sınıftaydık. Emma’yla böyle tanıştık.","Ich war früher mit ihrer [sister] Cindy in einer Klasse. So habe ich Emma kennengelernt.","J’étais dans la même classe que Cindy, sa [sister]. C’est comme ça que j’ai rencontré Emma.","Её [sister] Синди училась со мной в одном классе. Так я и познакомился с Эммой."],
 ["I was paying Cindy to help me with my homework. By help, I mean she was doing it all for me.","Ödevlerime yardım etsin diye Cindy’ye para veriyordum. Yardım dediğim de hepsini benim yerime yapmasıydı.","Ich hab Cindy dafür bezahlt, mir bei den Hausaufgaben zu helfen. Und mit „helfen“ meine ich, dass sie alles für mich gemacht hat.","Je payais Cindy pour m’aider à faire mes devoirs. Enfin, quand je dis m’aider, elle faisait tout à ma place.","Я платил Синди, чтобы она помогала мне с домашкой. Под «помогала» я имею в виду, что она всё делала за меня."]
]
for(const [src,tr,de,fr,ru] of thoughts){
 const line=(caption,value)=>'{size=12}{color=#FDCA6E}* '+caption+' *{/color}{/size}\n{i}'+value+'{/i}'
 phrases.push([line('thinking',src),line('iç ses',tr),line('Gedanken',de),null,line('pensée',fr),line('про себя',ru)])
}
const table=new Map(phrases.map(p=>[p[0],p]))
function local(src,lang){
 const i=languages.indexOf(lang)
 if(i<0)throw Error('Hedef dil geçersiz')
 if(lang==='en')return src
 if(lang==='ru'&&src.endsWith("I can't believe that my [dad]'s company went bankrupt and now we have to move.{/i}"))return src.replace('* thinking *','* про себя *').replace("I can't believe that my [dad]'s company went bankrupt and now we have to move.","До сих пор не верится, что компания, которой владел [dad], обанкротилась. Теперь нам придётся переехать.")
 if(lang==='tr'&&conversation.has(src))return conversation.get(src)
 const v=table.get(src)?.[i+1]
 return v&&src.startsWith('{i}')?'{i}'+v+'{/i}':v
}
function valid(src,v){
 const marks=x=>JSON.stringify(x.match(/\[[^\]]*\]|\{[^}]*\}|\\%|%[sd]?|[\n\\{}\[\]]/g)||[])
 const nums=x=>JSON.stringify(x.match(/\d+/g)||[])
 return typeof v==='string'&&!!v.trim()&&v.length<=src.length*5+100&&!/[\x00-\x09\x0b-\x1f\uFFFD]/.test(v)&&marks(src)===marks(v)&&nums(src)===nums(v)
}
module.exports={languages,local,valid,phrases}