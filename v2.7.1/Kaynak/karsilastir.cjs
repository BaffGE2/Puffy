'use strict'
const {model}=require('./yerel.cjs'),{valid}=require('./kalite.cjs')
const {predict,train}=require('./hibrit.cjs')
const cases=[
 ['Could you wait outside, sir?', 'Dışarıda bekler misin efendim?', 'formal'],
 ['Hey buddy, wait up!', 'Hey dostum, bekleyin!', 'informal'],
 ['Do I owe you [amount] coins?', 'Bana [amount] altın borçlu musun?', 'unknown'],
 ['I need 7 more minutes.', '7 dakika daha lazım.', 'unknown'],
 ['Did you tell her the truth?', 'Ona gerçeği söylediniz mi?', 'informal'],
 ['Thank you, professor.', 'Sağ ol hocam.', 'formal'],
 ['Do you still trust me?', 'Hâlâ bana güveniyor musunuz?', 'informal'],
 ['It was a joke, dude.', 'Şakaydı dostum.', 'informal']
]
async function main(){
 const home=process.env.PUFFY_AI_HOME||'C:\\workspace\\PuffyAI',w=train()
 for(const n of [4,8])await model(home,n,async ask=>{
 for(const [translate,draft,expected] of cases){
 const register=predict(translate,w)
 const v=await ask({single:{speaker:'Alex',before:expected==='informal'?['Sam','We have been friends for years.']:null,translate,draft}},'Turkish',{register})
 console.log(n,register,valid(translate,v),v.slice(0,130))
 }
 })
}
main().catch(e=>{console.error(e.message);process.exitCode=1})