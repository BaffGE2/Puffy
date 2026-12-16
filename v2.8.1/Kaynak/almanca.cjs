'use strict'
// Narrow review hints. No text is rewritten, and an uncertain case stays with the reviewer.
function germanIssue(source,translation){
 if(!translation)return ''
 const s=translation.replace(/\{[^}]*\}/g,'').replace(/\[[^\]]*\]/g,' … ').normalize('NFC')
 if(/\b(?:years?|months?|weeks?|days?|hours?|minutes?|seconds?) ago\b/i.test(source)&&/\bago\b/i.test(s))return 'english'
 if(/(?:^|[.!?]\s+)Dann (?:warum|wieso|weshalb) (?:bin|bist|ist|sind|war|habe|hat|höre|kann|will|muss)\b/iu.test(s))return 'deOrder'
 if(/(?<!\p{L})(?:ein|das|der|dieses|mein|dein|kein) (?:Glocken|Straßen|Fahrkarten|Häuser|Städte|Kinder|Minuten|Stunden|Wochen|Monate|Jahre) (?:ist|war|hat|schlägt|steht|kommt|bleibt|geht)(?!\p{L})/iu.test(s))return 'deCount'
 if(/(?<!\p{L})(ich|du|wir|und|aber|oder|nicht|auch|dass|weil)[ \t]+\1(?!\p{L})/iu.test(s))return 'deRepeat'
 if(/(?<!\p{L})(?:du\s+(?:sind|haben|habe|hat|ist|können|kann|wollen|möchten)|ich\s+(?:bist|sind|hast|kannst|möchtest|willst|ist)|wir\s+(?:bin|bist|ist|hat|hast|kannst|kann|will|willst)|ihr\s+(?:bist|hast|kannst|möchtest|willst))(?!\p{L})/iu.test(s))return 'dePerson'
 if(/(?<!\p{L})Sie\s+(?:bist|hast|willst|kannst|möchtest|weißt)(?!\p{L})/u.test(s))return 'dePerson'
 if(/(?<![\p{L}\d.,–-])(?:1\s+(?:Minuten|Stunden|Sekunden|Tagen|Tage|Jahren|Jahre|Wochen)|(?:[2-9]|\d{2,})\s+(?:Minute|Stunde|Sekunde|Tag|Jahr|Woche))(?![\p{L}-])/u.test(s))return 'deCount'
 if(/\bi owe you\b/i.test(source)&&/\b(?:du schuldest mir|Sie schulden mir)\b/i.test(s))return 'direction'
 if(/\byou owe me\b/i.test(source)&&/\bich schulde (?:dir|Ihnen)\b/i.test(s))return 'direction'
 return ''
}
module.exports={germanIssue}
