# Puffy 2.8.2 RC3 · Kararlı sürüm adayı

**Türkçe** · [English](README.en.md) · [Kaynak arşivi](https://github.com/BaffGE2/Puffy/tree/arsiv)

Windows için Ren’Py oyun çeviri ve düzeltme aracı. Windows x64 ve .NET Framework 4.8 için hazırlanmıştır. Kurucu Node.js çalıştırıcısını ve özgün Son Vapur örneğini içerir. Node.js bildirimleri Kaynak/NODE-LICENSE.txt dosyasındadır. Test paketi imzasızdır. Bir güvenlik uyarısı görürsen çalıştırmayı durdur, korumayı açık tut ve kişisel bilgileri gizleyerek uyarıyı bildir.

## 2.8.2 RC3 ile gelenler

- Oyun metinleri okunamadığında veya yerleşik dil paketi devreye girdiğinde düzenleme kaydı durur ve taslak korunur. Geçersiz komutlar hata verir.
- Puffy, oluşturduğu çeviri betiğini oyun açılmadan hemen önce denetler. Çeviride %s ve %d gibi biçim alanlarının değişmesi engellenir. Kurucu hedef yollarını kontrol eder. Sadece paket listesine alınan dosyalar dağıtılır.
- Açılışta ve başarılı işlemlerde bulut kısa bir hareketle gülümser. İlerleme halkası ve çubuğu birlikte hareket eder. **Ayarlar → Efektleri kapat** seçimi hatırlanır. Yüksek karşıtlıkta, Windows menü hareketleri kapalıyken ve pencere simge durumundayken hareket durur.

## Sade ve gelişmiş görünüm

- **Sade** görünümle açılır. Oyunu soldan, oyun dilini sağ üstten seç. Sol alttaki **Arayüz dili** yalnızca menülerin dilini değiştirir.
- **Gelişmiş** görünümde düzenlenebilen oyunlarda çok dilli çeviri, yapay zekâ ve yedek kısayolları açılır. Demoda çok dilli çeviri yerine karakterler bulunur. Uygulama son görünümü hatırlar.
- **Araçlar** üzerinden rapor kopyalayabilir, çeviri paketi alıp verebilir ve yedek yönetebilirsin. **Ayarlar** üzerinden pencere boyutunu seçebilir, güncellemeleri denetleyebilir ve gerçek oyunlarda Google bağlantısını ayarlayabilirsin.
- Başarı mesajı 6,5 saniye sonra kapanır. Hatalar ve uyarılar kapatana veya başka bir işlem başlatana kadar görünür. Zil simgesi son 20 sonucu oturum süresince saklar. Geçmiş diske yazılmaz.
- Editörde otomatik taslak kaydı ayrıca gösterilir. Oyun dosyasına uygulanacak değişiklikler için **Kaydet ve uygula** düğmesini kullan. Sade görünümde rapor açma, yapıştırma ve listede olmayan metin bildirme seçenekleri **Raporlar** altında. Gelişmiş görünümde aynı işlemlerin düğmeleri doğrudan görünür.

## İlk deneme · Son Vapur

1. ZIP dosyasını çıkar. Kurucuyla ayrı ve boş bir **Puffy-Test** klasörüne kur. Günlük kullandığın Puffy klasörünü seçme.
2. **Demo · Son Vapur** seçiliyken sağ üstten **Türkçe**, **Deutsch** veya **Русский** seç. **Demo çevirisi** düğmesine bas. Oyun ve internet gerekmez. 51 kayıttan 50 benzersiz metin elde edilir. Deneme, gözden geçirilmiş Türkçe, Almanca ve Rusça karşılıkları ayrı profillerde tutar. Canlı yapay zekâ kalitesini ölçmez.
3. **Önizleme** penceresinde adını değiştir, dil kutusuyla özgün metne dön ve ikinci seçimde iki yolu da dene. Bu pencere Puffy içinde çalışır. Gerçek Ren’Py motorunda oynanış ayrıca doğrulanmalıdır.
4. **Düzenle ve sözlük** menüsünde **Tümü** filtresiyle “Check the date.” metnini ara. Düzeltmeni yaz. Otomatik kayıt yaklaşık 1,2 saniye sürer. Kapatırken taslağı korumayı onayla. Tekrar açınca taslağı yükle ve **Kaydet ve uygula** ile kalıcı yap. Aynı İngilizce satırın iki kullanımına da uygulanır.
5. Önce açık oyunu kapat. **Araçlar → Çeviriyi kaldır** ile bu dilin çeviri betiğini devreden çıkar. **Çeviriyi yeniden uygula** kayıtlı düzeltmelerinden yeni bir betik üretir. Kaldırma oyunun kendi dil paketlerine uygulanmaz.

Puffy betiği oyun klasörü dışında, ilgili dil profilinde tutar. puffy-manifest.json dosyasındaki sabit yol ve SHA-256 doğrulanır. Değiştirilen betik kaldırılmaz. Kaldırılan betiğin kopyası profilin içinde .rpy.bak uzantısıyla korunur. Çeviri belleği, karakterler ve düzenlemeler saklanır. Çeviri kaldırıldığında metin sayacı kayıtlı belleği gösterir. Önizleme İngilizceye döner ve gerçek oyun ek betik olmadan açılır.

## Almanca hızlı başlangıç

Yeni kurulumda sağ üstten **Deutsch** seçersen program Almanca açılır. Güncelleme mevcut arayüz tercihini korur. Arayüz dili ile oyun dili ayrı ayarlanır. Demo ve gerçek oyunlar son oyun dili seçimini ayrı hatırlar.

**Demo · Son Vapur → Spielsprache → Deutsch → Demo übersetzen → Vorschau** ile hikâyeyi aç. İlk cümle “Vor zwölf Jahren legte hier die letzte Fähre ab.” olmalı. Ad değişkenini, satır sonlarını ve her iki sonu dene. Çeviri daha önce yapıldıysa doğrudan **Vorschau** düğmesini kullan.

Gerçek oyunlarda **Oyun dili → Deutsch** seç. Puffy önce oyunun kendi dil paketine bakar. Bulursa oyun paketle açılır. Dosya bulunması, bütün sahnelerin Almanca olduğunu garanti etmez. Hazır paket bulunmazsa okunabilir İngilizce metinler için kendi çok dilli Google bağlantını veya izinli bir çeviri paketini kullan. Çok dilli çeviri sırasında yerleşik paketi olan dil atlanır.

## Dil kontrolü ve rapor paylaşımı

- Almanca hedefinde **Almanca anlatım** filtresi bazı sözcük tekrarlarını, kişi ve sayı hatalarını, soru sözcüklerinin sırasını ve ters çevrilmiş borç ilişkilerini işaretler. Bu uyarılar metni değiştirmez. Almanca arayüzde filtre **Deutsche Grammatik** adıyla görünür.

- Önizlemede **Sorun bildir** düğmesi o anda görünen repliği bulur. Karar ekranında açılan listeden seçenek satırını da seçebilirsin. Girdiğin takma ad yerine kaynak metindeki [player_name] değişkeni kullanılır.
- **Anlatım bozukluğu** kategorisini seç. İstersen hedef dilde bir öneri ve kısa bir not ekle. **Metni kopyala** ile raporu mesaja yapıştır veya **Raporu kaydet** ile UTF-8 TXT dosyası oluştur. Eski .puffyreport biçimini de seçebilirsin. Raporu göndermeden önce kişisel bilgileri kontrol et.
- Önceki dosyalar için **Araçlar → Kayıtlı raporu kopyala** yolunu kullan. Dosya yapısı kontrol edilir ve onayından sonra rapor panoya kopyalanır. Dosya yerinde kalır.
- Gelen raporu açmak için aynı oyunu ve hedef dili seç. **Düzenle ve sözlük → Raporlar → Rapor yapıştır** panodaki rapor metnini okur. **Rapor aç** ise TXT veya .puffyreport dosyasını kullanır. Öneri yalnızca onayınla taslağa eklenir. Çeviri değişmişse ya da bir düzeltme varsa önceki öneri otomatik uygulanmaz.
- Rusça hedefinde **Rusça anlatım** filtresi belirli kişi uyumu hatalarını, yanlış zaman birimlerini, sözcük tekrarlarını ve bazı ters çevrilmiş borç ilişkilerini gösterir. Denetim sınırlıdır. Bir satırın uyarısız olması anlamını doğrulamaz.
- Haricî oyun başlatıldığında Puffy iki dakika boyunca o oturumun yükleme ve ilk farklı metin eşleşmesi bildirimlerini bekler. Bildirimde replik, oyuncu adı veya kayıt bilgisi bulunmaz. Yerleşik oyun dil paketleri bu denetimin dışındadır. Ekrandaki çeviri ayrıca gözle doğrulanmalıdır.

## Görünüm ve düzenleme

Ana pencereyi ve editörü kenarlarından sürükleyerek boyutlandırabilir veya büyütebilirsin. **Ayarlar → Pencere boyutu** iki pencerenin başlangıç boyutunu birlikte ayarlar. Elle değiştirdiğin boyutlar kapanışta ayrı ayrı saklanır.

Editörde yazıyı 10–18 punto arasında ayarlayabilirsin. **Biçim etiketlerini gizle** yalnızca okuma görünümünü değiştirir. **Sahne bağlamı** ile komşu replikleri açabilirsin. Uzun bir repliği açmak için kaynak metne veya çeviriye çift tıkla. **Taslağa al** değişikliği tabloya taşır. Oyuna aktarmak için **Kaydet ve uygula** düğmesini kullan.

## Hızlı başlangıç

1. Puffy’yi kapatıp **Puffy-Kurulum-2.8.2.exe** dosyasını çalıştır. Varsayılan konum masaüstündeki Puffy-Test klasörüdür. Test sürümünü yalnızca kendi klasöründe güncelle.
2. **Kurulum dosyasını Puffy klasöründe sakla** seçeneği açıksa kurucu da aynı klasöre kopyalanır. Eski sürümlerin kurucuları ve Veri klasörü korunur.
3. **Steam’i tara** veya **Oyun ekle** ile oyunun kendi .exe dosyasını seç.
4. Sol alttaki arayüz dili menüleri değiştirir. Sağ üstteki oyun dili çevrilecek hedefi seçer. İngilizce seçeneği orijinal oyunu açar.
5. Hazır bir çeviri yoksa **Ayarlar → Google ayarları** bölümünde kendi imzalı bağlantını tanımla. **Bağlantıyı test et**, ardından **10 satır dene** ile sonucu kontrol et.
6. **Çeviriyi başlat** ile devam et. Eksik metinler yapılandırdığın Google Apps Script hizmetine gönderilir. Çeviriyi duraklatıp daha sonra sürdürebilirsin. Kota dolarsa bekle.
7. Oyun dilini gösteren oynat düğmesini kullan. Düzeltmeleri görmek için oyunu kapatıp Puffy’den yeniden başlat.

## Çok dilli otomasyon

**Gelişmiş → Çok dilli çeviri** ile Türkçe, Almanca, Fransızca ve Rusçadan istediğin dilleri işaretle. İngilizce orijinal oyundur. Varsayılan deneme her dilde en fazla 10 eksik satır işler. Tam çeviri için deneme kutusunu kaldır. Seçilen diller sırayla, ayrı çeviri hafızalarıyla işlenir. Üstteki göstergeler etkin dilin o anki işini, bitiş satırı dil profillerinin toplamlarını gösterir.

Duraklatma mevcut paketin ardından geçerli olur. Kota veya bağlantı hatası sırayı durdurur. Tekrar aynı dilleri seçip başlattığında kayıtlı karşılıklar korunur. İnceleme bekleyen satırlar otomatik yeniden gönderilmez. Tamamlanan profili görmek için sağ üstten oyun dilini seç. Menü ve özel isimlerin yerleşik karşılıkları toplam sayıya dahildir.

## Google hesabı olmadan çevrimdışı test

Bir testçi aynı oyuna ve aynı oyun sürümüne sahipse bir bağlantı anahtarı paylaşmadan test yapabilir.

1. Çevirisi hazır olan bilgisayarda oyunu ve hedef dili seç. **Araçlar → Test paketi oluştur** ile yeni bir .puffypack dosyası kaydet.
2. Yalnızca paylaşma iznin olan içerikleri paylaş. Paket okunabilir çeviriler ve özel düzeltmeler içerir. Kişisel bağlantı anahtarı, oyun arşivi, kayıt dosyası ve özgün metin listesi pakete eklenmez. Dosya otomatik gönderilmez.
3. Testçi aynı sürümün kurucusunu çalıştırır, aynı oyunu ve hedef dili seçer. **Araçlar → Çeviri içe aktar** ile paketi açar. **Çeviriyi başlat** düğmesine basması gerekmez.
4. Paket yalnızca boş satırları doldurur. Var olan yerel çeviriler ve kişisel düzenlemeler korunur. Tüm satırlar aynı olsun istenirse ayrı, boş bir kurulum klasörü kullan. Sonuçları görmek için oyunu Puffy’den yeniden başlat.

Paket dili, metin kimlikleri ve dosya özeti kontrol edilir. Dosya özeti, gönderenin kimliğini doğrulamaz. Yalnızca güvenilir kişilerden gelen paketleri aç. Etiket uyumsuzluğu, eksik çeviri ve kaynakla aynı metinler aktarım dışında kalabilir. Farklı sürümler aynı metin kümesine sahipse sistem bunları ayırt edemez.

## Test ekibi için

- Kurucuyu ve gerekiyorsa izinli test paketini paylaş. Kişisel Veri ve Yedek klasörlerini, oyun arşivlerini veya bağlantı anahtarlarını gönderme. Temiz kurulumda başka bir kullanıcının bağlantısı ya da tam çeviri kataloğu bulunmaz.
- **Düzenle ve sözlük** ekranında repliğin İngilizce veya çevrilmiş bir parçasını ara. **Kalite kontrolü** yalnızca uyarılı ya da eksik kayıtlarla başlar. Gerekirse filtreyi **Tümü** yap.
- Repliğe tıkla. **Sahne bağlamı** kutusunu aç. Alttaki bölümde konuşmacıyı, dosya adını, satırı ve komşu diyalogları incele. Aynı replik birden fazla yerde geçiyorsa rapor ekranında doğru sahneyi seç.
- **Rapor yaz** ile anlam, üslup, çevrilmemiş metin, biçim veya diğer kategorilerinden birini seç. Öneri isteğe bağlıdır. Sahneyi ve sorunu kısa bir notla anlat.
- Yazı hiç bulunmuyorsa **Listede yok** ile ekranda gördüğün metni elle yaz. Görselin içine gömülü yazılar için de bunu kullan.
- **Raporu kaydet** yerel bir .txt veya .puffyreport dosyası oluşturur. Dosyada seçilen metin, mevcut çeviri, oyun çalıştırılabilir dosyasının adı, sürüm, dil, sahne bilgisi ve girdiğin notlar yer alır. Rapor otomatik gönderilmez. Göndermeden önce kişisel bilgileri kontrol et. Ekran görüntüleri otomatik eklenmez.

## Raporları inceleme

Aynı oyunu ve dili seçip **Düzenle ve sözlük → Raporlar → Rapor aç** yolunu izle. Rapor kimliği ve kaynak metni yerel kayıtla eşleşmelidir. Çeviri değiştiyse veya yerel düzeltme varsa öneri üzerine yazılmaz. Listede olmayan metinler yalnızca gösterilir.

Öneriyi onaylamak taslağa ekler. Kalıcı olması için **Kaydet ve uygula** gerekir. Aynı kaynak metin birden çok yerde geçiyorsa değişiklik hepsini etkiler. [name], {i}, {/i}, satır sonları ve yüzde işaretlerini koru. **Araçlar → Yedeği geri yükle** ile uygun bir profil yedeğine dönebilirsin.

## Kapsam ve sınırlamalar

- İngilizce kaynaklı, okunabilir .rpy içeren Ren’Py oyunları, desteklenen RPA 2 ve 3 arşivleri ile yerleşik Almanca, Türkçe, Rusça ve Fransızca paketler taranır. Uygun yerleşik paketi olmadan yalnızca .rpyc içeren oyunlar, görsele gömülü yazılar ve bazı dinamik ekranlar kapsam dışındadır.
- Türkçe, Almanca, Fransızca ve Rusça için ayrı profiller bulunur. Bu hedeflerde tam otomasyon çok dilli Google dağıtımını gerektirir. Eski Türkçe hizmetinden gelen yanıtlar başka dile kaydedilmez.
- %100, taranan kayıtların dolu olduğunu gösterir. Her sahnenin çevrildiğini veya anlamın doğru olduğunu garanti etmez. Sayı ve dil denetimi yanlış uyarı verebilir.
- Ücretli yapay zekâ masaüstü uygulamasında otomatik çalışmaz. Deneysel baglam.cjs aracı yalnızca açıkça --send ile çağrıldığında tanımlı API’yi kullanır. Bu işlem maliyet doğurabilir.

## Google bağlantısı

Kaynak/Bridge.gs şablonunu kendi özel Google Apps Script projen için kullan. Proje ayarlarında PUFFY_KEY adlı komut dosyası özelliğine 32 rastgele baytın Base64 karşılığını kaydet. Aynı anahtarı Puffy’de gir. Anahtarı koda, GitHub’a veya raporlara yazma.

Mevcut bağlantıyı yükseltirken eski projendeki aynı anahtarı önce PUFFY_KEY özelliğine aktar. Ardından şablonu güncelle ve mevcut web uygulaması dağıtımını yeni sürümle yayımla. Yalnızca kaynak kaydetmek çalışan dağıtımı güncellemez. Puffy’ye /exec ile biten dağıtım adresini gir. Her hedef dilde bağlantı testini tekrarla. Herkese erişim verilen web uygulamalarında geçersiz istekler de çalıştırma kotası tüketebilir.

## Geliştirme

Windows, .NET Framework 4.8 ve ICU destekli Node.js 24 kullanılır. Node çalıştırıcısını Motor/node.exe olarak yerleştir. Proje kökünde PowerShell ile çalıştır.

```powershell
.\Kaynak\Derle.cmd
.\Motor\node.exe Kaynak\Testler.cjs
.\Motor\node.exe Kaynak\paket.cjs
.\Motor\node.exe Kaynak\yayin.cjs
```

Kaynak klasöründeki şablonları kişisel bilgilerle değiştirme. Paketleme aracı derlenmiş uygulamayı, Node çalıştırıcısını ve kaynakları kullanır. Veri, Yedek, .git ve kişisel dosyalar kurucuya alınmamalıdır.

Güncelleme testi için paket.cjs komutuna önceki güvenilir test kurulumunun klasörünü parametre olarak ekleyebilirsin. Her komutu bir önceki başarılı olduktan sonra çalıştır. Sürüm ve RC etiketi Kaynak/Surum.cs dosyasından okunur. Test bitince geliştirme klasörünü Puffy-<sürüm>-<RC> biçiminde adlandır. Türkçe ve İngilizce kılavuzları ve dosya özetlerini güncelle. Kaynakları özel GitHub deposunda sürüm dalına aktar ve doğrula. Önceki sürümün kaynaklarını arşivle. Günlük kurulum yerinde kalır.

## Sürüm notları

| Sürüm | Değişiklik |
|---|---|
| 2.8.2 RC3 | Taslak koruması, komut ve dosya kontrolleri, kapatılabilir bulut ve ilerleme efektleri |
| 2.8.1 RC2 | Sade ve gelişmiş görünüm, simgeler, bildirim geçmişi, taslak durumu ve işlem sonucu kontrolü |
| 2.8.0 RC1 | Almanca demo, dil denetimi, çok dilli kurulum ve yerleşik paket tespiti, hedef dil hafızası |
| 2.7.2 | Rusça demo ve anlatım uyarıları, mesajla paylaşılabilen raporlar, önizlemeden bildirim, oyun oturumu kontrolü |
| 2.7.1 | Son Vapur çevrimdışı denemesi, ayrı test kurulumu, doğrulamalı kaldırma ve yeniden uygulama, Türkçe sayı ve saat kontrolü |
| 2.7.0 | Boyutlandırılabilir pencereler, satır düzenleyicisi ve okunabilirlik seçenekleri |
| 2.6.1 | Karakter ve muhatap profilleri, sahne sınırları, dört dilde hitap taraması, modelsiz öneriler |
| 2.5.0 | İsteğe bağlı yerel öneriler, hitap sınıflandırıcısı, imzalı yerel arşiv denemesi |
| 2.4.0 | Çoklu dil sırası, deneme ve tam çeviri, Rusça değişken koruması, Türkçe konuşma düzeltmeleri |
| 2.3.1 | Çevrimdışı test paketi paylaşımı, biçim düzeltmeleri ve güvenli birleştirme testleri |
| 2.3.0 | Sahne seçmeli yerel test raporları, öneri önizleme, kurucu arşivleme, imzalı bağlantı için şablon ve testler |
| 2.2.1 | Arayüz yenilemesi, dil kontrolü ve üç dilde menü karşılıkları |
| 2.2.0 | Oyun dili seçimi ve ayrı çeviri profilleri |
| 2.1.0 | Sahne bağlamı ve konuşmacı görünümü |
| 2.0.1 | Zaman geçişleri, giriş istemleri ve ek seçenekler |
| 2.0.0 | Google ayarları, kurulum ve geri yükleme |
| 1.4.0 | Yerel yedek, kota yönetimi ve güncelleme kontrolü |

## 2.6 • Karakter ve hitap

1. Oyunu ve hedef dili seç. **Gelişmiş → Yapay zekâ → Hitap ve anlam taraması** ile yerel inceleme yap. Uyarılar hataya işaret edebilir. Yazıyla verilen sayılar ayrıca gösterilir. Editörün altındaki soru işareti muhatabın tahmin edildiğini belirtir.
2. **Gelişmiş → Yapay zekâ → Karakter ve hitap** bölümünde konuşmacı seç. Muhatabı boş bırakırsan genel bir kural tanımlarsın. Bir muhatap seçersen kural yalnızca o muhatabın tahmin edildiği satırlarda uygulanır. “Otomatik” ile açık hitap ipuçları ve yakın geçmişteki iki tutarlı kullanıcı düzeltmesi değerlendirilir. “Samimi” veya “Resmî” seçimi önceliklidir.
3. Üslup notu örneği olarak “Kısa konuşur, hafif alaycıdır” yazabilirsin. Notu yerel dil modeli kullanır. İlişkinin değiştiği sahneler için dosya ve ilk/son satır ekle. 0 değeri açık sınırdır. Muhataba özgü kurallar önce, ardından dosyaya özgü ve başlangıç satırı daha geç olan kurallar değerlendirilir. **Kaydet ve tara** profili saklar ve inceleme listesini açar. Bu işlem oyun metnini değiştirmez.
4. **Hızlı öneriler • modelsiz** sözlük ve seçim kurallarıyla çalışır. 16 kısa İngilizce soru için dil ve hitap uyarlamaları içerir. Cinsiyet bilgisi gerektiren bazı karşılıklar atlanır. **Yerel yapay zekâ önerileri (10)** ek olarak Qwen3 8B kullanabilir. Model dosyaları yoksa hızlı yöntem kullanılır. Ücretli API gerekmez. Yalnızca öneri üretir. Sonucu kullanıcı onaylar.
5. Aynı İngilizce repliği birden fazla yerde değiştirebilecek öneriler otomatik sıradan çıkarılır. Düzeltme, profil ya da katalog değişirse önceki önerilerin görünmesi engellenir. Yeniden tarama yapabilirsin. Sahne sınırları yeni taramada kaynak betikten okunur. Tüm dallar ve dinamik yönlendirmeler çözülemez.

### 2.6.1 • Yerel model kontrolü

Dört dilde resmî ve samimi hitap örnekleri modele açıkça verilir. Kaynakta bulunmayan Çince, Korece ve Japonca yazılar ile Rusça dışındaki hedeflerde beklenmedik Kiril harfleri incelemeye alınır. Yerel modelin yanlış anlam ve iyelik hataları yapabildiği görüldü. Önerileri onaylamadan önce kaynak cümleyi kontrol et.

## Yerel öneriler ve yol haritası

1. Normal çeviriyi hazırla. İngilizce kaynak dilidir. Türkçe, Almanca, Fransızca ve Rusça hedeflerinde **Gelişmiş → Yapay zekâ → Yerel yapay zekâ önerileri (10)** seç. Bu deneysel işlem ilk çeviriyi değiştirmez. En fazla 10 eksik veya şüpheli satırı inceler. Önce yerel sözlük, sonra gerekirse model çalışır. Tekrarlanan kimlikler ve kayıtlı kullanıcı düzeltmeleri atlanır.
2. Editörde **Puffy AI** filtresini seç. Öneriye çift tıklamak boş düzeltme hücresine kopyalar. Anlamı kontrol et, ardından normal kaydet ve uygula işlemini kullan. Sıfır yeni öneri çıkabilir. Aynı taslaklar ve biçim denetimini geçemeyen yanıtlar gösterilmez. Profilde ai-status.json son işlem bilgisini, ai-seen.json kontrol sırasını, ai-oneri.json önerileri tutar. Baştan denemek için uygulama kapalıyken bu iki dosyayı profil dışına taşı.
3. Model ayrı ve isteğe bağlıdır. Varsayılan olarak C:\workspace\PuffyAI altında 8.gguf (Qwen3-8B-Q4_K_M) ve runtime\llama-server.exe (llama.cpp b13335 Windows Vulkan x64 ve beraberindeki DLL dosyaları) kullanılır. Başka bir güvenilir klasör için PUFFY_AI_HOME ayarlanabilir. Kurulum dosyası bu büyük dosyaları taşımaz. Standart çeviri ve paket içe aktarma yerel model gerektirmez.
4. Hitap sınıflandırıcısı her çalıştırmada 24 özgün İngilizce örnekle eğitilir. Profilde ai-hitap.json ağırlıkları tutulur. Model yakın replikleri ve aynı konuşmacının önceki düzeltmelerinden en fazla ikisini görür. Aynı dosyada yakınlık, hikâye dalını ya da muhatabı kesin olarak belirleyemez. Qwen ağırlıkları değiştirilmedi. Oyun metinleri eğitim derlemine eklenmedi.
5. İmzalı test yalnızca 127.0.0.1 kabul eder. Motor\node.exe Kaynak\HibritTest.cjs geçici anahtarla yerel örneği çalıştırır. Özel Ed25519 PEM anahtarını depo ve sunucu dışında tut. Motor\node.exe Kaynak\arsiv.cjs sign ANAHTAR.pem YENI_KLASOR DEMO.puffypack ile 30 günlük dizin üret. Yalnızca çıktı klasörünü yerel HTTP üzerinden sun. Veri\arsiv.json dosyasındaki base alanına sonu / ile biten yerel adresi, publicKey alanına güvenilir SPKI PEM açık anahtarını koy. İmzalı arşivden al menüsü doğrulanmış paketi standart içe aktarmaya gönderir. Eşleşme satır kimlikleri ve hedef dile dayanır. İmza dil kalitesi ya da yayın hakkı garantisi vermez.

### Sonraki aşamalar

- Bağımsız Türkçe ve diğer dil test setleri, dallara göre karakter ilişkileri, yanlış anlam ve kişi değişimi denetimi. Motor\node.exe Kaynak\karsilastir.cjs özgün kısa örnekleri 4B ve 8B üzerinde karşılaştırır. Biçim puanından ayrı olarak insan değerlendirmesi gerekir.
- Eğitim için izinli, gözden geçirilmiş paralel replikler topla. Oyunlara göre eğitim ve test kümelerini ayır. Mevcut çeviriye karşı kör değerlendirmede iyileşme görülürse ince ayarı dağıtıma al.
- Çevrimiçi arşiv için ayrıca yayın onayı, dağıtım izni, HTTPS barındırma, anahtar yenileme ve geri çekme süreci gerekir. Bu sürüm dış sunuculara arşiv isteği göndermez.