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
    "The last ferry left twelve years ago." # Son vapur bu iskeleden on iki yıl önce kalktı.
    "Just before midnight, a ticket slid out of the machine." # Gece yarısına doğru makineden bir bilet çıktı.
    mira "It's for you, [player_name]." # Bu bilet senin, [player_name].
    efe "Check the date." # Tarihine bak.
    ada "It says {b}tomorrow{/b}." # Üzerinde {b}yarın{/b} yazıyor.
    mira "Tomorrow starts in 7 minutes." # Gece yarısına daha yedi dakika var.
    efe "And there's no boat." # İyi de ortada vapur yok.
    ada "Then why can I hear an engine?" # Peki bu motor sesi nereden geliyor?
    "A bell rings twice.\nSomewhere below, a lock clicks." # Bir çan iki kez çalıyor.\nAşağıda bir kilit tık diye açılıyor.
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
    efe "Look. A tape recorder." # Bakın, şurada bir kasetçalar var.
    jump radio

label paper:
    efe "There's a map in the watermark." # Filigrana bakın. Bu bir harita!
    ada "Tilt it toward the lamp." # Bileti ışığa tut.
    mira "This line goes right under our feet." # Bu çizgi tam da durduğumuz yerin altından geçiyor.
    efe "It's a staircase." # Bunlar merdiven basamakları.
    ada "I know where it ends." # Nereye çıktığını biliyorum.
    "At the bottom, a tape recorder glows green." # Merdivenin dibinde bir kasetçaların yeşil ışığı yanıyor.
    jump radio

label radio:
    efe "Check the date." # Tarihine bak.
    mira "The tape is from the last crossing." # Bu kaset son seferden kalma.
    ada "That's my mother's handwriting." # Bu, annemin el yazısı.
    efe "Do you want us to wait outside?" # Dışarıda beklememizi ister misin?
    ada "No. Stay." # Hayır, burada kalın.
    mira "All right. We're here." # Tamam. Yanındayız.
    "The tape turns. A familiar voice fills the room." # Bant dönmeye başlıyor. Tanıdık bir ses odayı dolduruyor.
    "{i}If you hear this, the tide is turning.{/i}" # {i}Sesimi duyuyorsanız akıntı tersine dönüyor demektir.{/i}
    "{i}Give the town its morning back.{/i}" # {i}Kasabaya sabahını geri verin.{/i}
    efe "The red button goes to the loudspeakers." # Kırmızı düğmeyle anons yapabilirsin.
    mira "The blue one calls the harbor." # Maviye basarsan da limana bağlanırsın.
    ada "You choose, [player_name]." # Sen seç, [player_name].
    menu:
        "Wake the town": # Kasabayı uyandır
            jump town
        "Call the harbor": # Limanı ara
            jump harbor

label town:
    mira "The bakery lights just came on." # Fırının ışıkları yandı.
    efe "So did the school lights." # Okulun ışıkları da yandı.
    ada "They're all coming down to the pier." # Herkes iskeleye iniyor.
    mira "I haven't seen this many people here in years." # İskeleyi yıllardır böyle kalabalık görmemiştim.
    "The first ferry arrives to a crowd." # Kalabalık, iskelede ilk vapuru karşılıyor.
    jump dawn

label harbor:
    efe "Someone picked up." # Telefonu açtılar.
    mira "What did they say?" # Ne dediler?
    ada "They asked how many tickets we need." # Kaç bilet istediğimizi sordular.
    efe "Tell them to bring the whole roll." # Söyle, bütün ruloyu getirsinler!
    "A white bow cuts through the mist." # Sisin içinden bir vapurun beyaz pruvası beliriyor.
    jump dawn

label dawn:
    mira "The sun is coming up." # Güneş doğuyor.
    efe "We still have a minute." # Hâlâ bir dakikamız var.
    ada "Then let's watch it together." # O zaman gün doğumunu birlikte izleyelim.
    "On the ticket, the word tomorrow fades into today." # Biletteki “yarın” yazısı siliniyor. Yerinde “bugün” beliriyor.
    return
