'use strict'
// English source, then informal and formal alternatives per language.
// Limited to full utterances. No global suffix substitution.
const lexicon=[
 ['How are you?', 'Nasılsın?', 'Nasılsınız?', 'Wie geht es dir?', 'Wie geht es Ihnen?', 'Comment vas-tu ?', 'Comment allez-vous ?', 'Как ты?', 'Как вы?'],
 ['Are you okay?', 'İyi misin?', 'İyi misiniz?', 'Geht es dir gut?', 'Geht es Ihnen gut?', 'Tu vas bien ?', 'Vous allez bien ?', 'Ты в порядке?', 'Вы в порядке?'],
 ['What do you think?', 'Ne düşünüyorsun?', 'Ne düşünüyorsunuz?', 'Was denkst du?', 'Was denken Sie?', 'Qu’en penses-tu ?', 'Qu’en pensez-vous ?', 'Что ты думаешь?', 'Что вы думаете?'],
 ['Where are you?', 'Neredesin?', 'Neredesiniz?', 'Wo bist du?', 'Wo sind Sie?', 'Où es-tu ?', 'Où êtes-vous ?', 'Ты где?', 'Вы где?'],
 ['Can you help me?', 'Bana yardım eder misin?', 'Bana yardım eder misiniz?', 'Kannst du mir helfen?', 'Können Sie mir helfen?', 'Tu peux m’aider ?', 'Pouvez-vous m’aider ?', 'Можешь мне помочь?', 'Можете мне помочь?'],
 ['Do you understand?', 'Anlıyor musun?', 'Anlıyor musunuz?', 'Verstehst du?', 'Verstehen Sie?', 'Tu comprends ?', 'Vous comprenez ?', 'Ты понимаешь?', 'Вы понимаете?'],
 ['Can you hear me?', 'Beni duyuyor musun?', 'Beni duyuyor musunuz?', 'Hörst du mich?', 'Hören Sie mich?', 'Tu m’entends ?', 'Vous m’entendez ?', 'Ты меня слышишь?', 'Вы меня слышите?'],
 ['Do you trust me?', 'Bana güveniyor musun?', 'Bana güveniyor musunuz?', 'Vertraust du mir?', 'Vertrauen Sie mir?', 'Tu me fais confiance ?', 'Vous me faites confiance ?', 'Ты мне доверяешь?', 'Вы мне доверяете?'],
 ['Do you remember me?', 'Beni hatırlıyor musun?', 'Beni hatırlıyor musunuz?', 'Erinnerst du dich an mich?', 'Erinnern Sie sich an mich?', 'Tu te souviens de moi ?', 'Vous vous souvenez de moi ?', 'Ты меня помнишь?', 'Вы меня помните?'],
 ['What do you want?', 'Ne istiyorsun?', 'Ne istiyorsunuz?', 'Was willst du?', 'Was möchten Sie?', 'Qu’est-ce que tu veux ?', 'Que voulez-vous ?', 'Чего ты хочешь?', 'Чего вы хотите?'],
 ['Where are you going?', 'Nereye gidiyorsun?', 'Nereye gidiyorsunuz?', 'Wohin gehst du?', 'Wohin gehen Sie?', 'Où vas-tu ?', 'Où allez-vous ?', 'Куда ты идёшь?', 'Куда вы идёте?'],
 ['Can I help you?', 'Sana yardımcı olabilir miyim?', 'Size yardımcı olabilir miyim?', 'Kann ich dir helfen?', 'Kann ich Ihnen helfen?', 'Je peux t’aider ?', 'Puis-je vous aider ?', 'Я могу тебе помочь?', 'Я могу вам помочь?'],
 ['What is your name?', 'Adın ne?', 'Adınız ne?', 'Wie heißt du?', 'Wie heißen Sie?', 'Comment t’appelles-tu ?', 'Comment vous appelez-vous ?', 'Как тебя зовут?', 'Как вас зовут?'],
 ['What are you doing?', 'Ne yapıyorsun?', 'Ne yapıyorsunuz?', 'Was machst du?', 'Was machen Sie?', 'Que fais-tu ?', 'Que faites-vous ?', 'Что ты делаешь?', 'Что вы делаете?'],
 ['Are you coming?', 'Geliyor musun?', 'Geliyor musunuz?', 'Kommst du mit?', 'Kommen Sie mit?', 'Tu viens ?', 'Vous venez ?', 'Ты идёшь?', 'Вы идёте?'],
 ['Are you sure?', 'Emin misin?', 'Emin misiniz?', 'Bist du sicher?', 'Sind Sie sicher?', 'Tu en es sûr ?', 'Vous en êtes sûr ?', 'Ты уверен?', 'Вы уверены?']
]
const entries=new Map(lexicon.map(row=>[row[0].toLowerCase(),row]))
function alternative(r,lang,info){
 if(!['profile','edits'].includes(info?.origin)||!['formal','informal'].includes(info.register))return
 const offset=['tr','de','fr','ru'].indexOf(lang)
 if(offset===-1)return
 const source=r.src.replace(/^(\{i\})(.*)\{\/i\}$/,'$2')
 const pair=entries.get(source.toLowerCase())
 if(!pair||pair[0]==='Are you sure?'&&['fr','ru'].includes(lang))return
 const v=pair[offset*2+(info.register==='formal'?2:1)]
 return source===r.src?v:'{i}'+v+'{/i}'
}
module.exports={alternative,lexicon}