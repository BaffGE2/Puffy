# Original offline test project. English source and Turkish mock responses.
define config.name = "Last Ferry"
define config.window_title = "Last Ferry"
define config.save_directory = "Puffy-LastFerry-1"
define mira = Character("Mira", color="#7ce6d7")
define efe = Character("Efe", color="#ffe591")
define ada = Character("Ada", color="#ffb49c")
default player_name = "Deniz"
image midnight = Solid("#10233a")

label start:
    scene midnight
    "The last ferry left twelve years ago." # Son vapur on iki yıl önce kalktı.
    "At midnight, the ticket machine printed a ticket." # Gece yarısı bilet makinesi bir bilet bastı.
    mira "It's for you, [player_name]." # Bu senin, [player_name].
    efe "Check the date." # Tarihine bak.
    ada "It says {b}tomorrow{/b}." # Üzerinde {b}yarın{/b} yazıyor.
    mira "Tomorrow starts in 7 minutes." # Yarının başlamasına yedi dakika var.
    efe "And there's no boat." # Ortada vapur da yok.
    ada "Then why can I hear an engine?" # O zaman bu motor sesi nereden geliyor?
    "A bell rings twice.\nSomewhere below, a lock clicks." # Çan iki kez çalıyor.\nAşağıda bir yerde kilit açılıyor.
    menu:
        "Follow the sound": # Sesin peşinden git
            jump stairs
        "Read the back of the ticket": # Biletin arkasını oku
            jump paper

label stairs:
    mira "Hold the rail." # Korkuluğa tutun.
    efe "There's a room under the pier." # İskelenin altında bir oda var.
    ada "I drew this room when I was little." # Küçükken bu odanın resmini çizmiştim.
    mira "Even the little green light?" # Şu küçük yeşil ışığı bile mi?
    ada "Especially the light." # Özellikle o ışığı.
    efe "Look. A tape recorder." # Bakın, bir kasetçalar.
    jump radio

label paper:
    efe "There's a map in the watermark." # Filigranın içinde bir harita var.
    ada "Tilt it toward the lamp." # Lambaya doğru eğ.
    mira "This line goes right under our feet." # Bu çizgi tam ayağımızın altından geçiyor.
    efe "It's a staircase." # Bu bir merdiven.
    ada "I know where it ends." # Nereye çıktığını biliyorum.
    "At the bottom, a tape recorder glows green." # Merdivenin dibinde bir kasetçalar yeşil yeşil parlıyor.
    jump radio

label radio:
    efe "Check the date." # Tarihine bak.
    mira "The tape is from the last crossing." # Bu kaset son seferden kalma.
    ada "That's my mother's handwriting." # Bu annemin el yazısı.
    efe "Do you want us to wait outside?" # Dışarıda beklememizi ister misin?
    ada "No. Stay." # Hayır. Kalın.
    mira "All right. We're here." # Tamam. Yanındayız.
    "The tape turns. A familiar voice fills the room." # Kaset dönüyor. Odayı tanıdık bir ses dolduruyor.
    "{i}If you hear this, the tide is turning.{/i}" # {i}Bunu duyuyorsanız gelgit yön değiştiriyor demektir.{/i}
    "{i}Give the town its morning back.{/i}" # {i}Kasabaya sabahını geri verin.{/i}
    efe "The red button goes to the loudspeakers." # Kırmızı düğme hoparlörlere bağlı.
    mira "The blue one calls the harbor." # Mavi olan limanı arıyor.
    ada "You choose, [player_name]." # Sen seç, [player_name].
    menu:
        "Wake the town": # Kasabayı uyandır
            jump town
        "Call the harbor": # Limanı ara
            jump harbor

label town:
    mira "The bakery lights just came on." # Fırının ışıkları yandı.
    efe "So did the school lights." # Okulunkiler de yandı.
    ada "They're all coming down to the pier." # Hepsi iskeleye geliyor.
    mira "I haven't seen this many people here in years." # Yıllardır burada bu kadar insan görmemiştim.
    "The first ferry arrives to a crowd." # İlk vapuru bir kalabalık karşılıyor.
    jump dawn

label harbor:
    efe "Someone picked up." # Biri açtı.
    mira "What did they say?" # Ne dediler?
    ada "They asked how many tickets we need." # Kaç bilete ihtiyacımız olduğunu sordular.
    efe "Tell them to bring the whole roll." # Bütün ruloyu getirsinler.
    "A white bow cuts through the mist." # Beyaz bir pruva sisi yarıyor.
    jump dawn

label dawn:
    mira "The sun is coming up." # Güneş doğuyor.
    efe "We still have a minute." # Hâlâ bir dakikamız var.
    ada "Then let's watch it together." # Öyleyse birlikte izleyelim.
    "On the ticket, the word tomorrow fades into today." # Biletteki yarın sözcüğü silinip bugüne dönüşüyor.
    return
