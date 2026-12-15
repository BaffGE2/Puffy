# Puffy 2.3.0

Windows için Ren’Py oyun çeviri ve düzeltme aracı. Bu depo kaynak kodunu içerir. Oyunlar, kullanıcı profilleri, bağlantı anahtarları, Node.js ve kurulum dosyaları depoya dahil değildir.

## Hızlı başlangıç

1. Puffy’yi kapatıp **Puffy-Kurulum-2.3.0.exe** dosyasını çalıştır. Güncelleme için mevcut Puffy klasörünü seç. Varsayılan konum Windows masaüstündeki Puffy klasörüdür.
2. **Kurulum dosyasını Puffy klasöründe sakla** seçeneği açıksa kurucu da aynı klasöre kopyalanır. Eski sürümlerin kurucuları ve Veri klasörü korunur.
3. **Steam’i tara** veya **Oyun ekle** ile oyunun kendi .exe dosyasını seç.
4. Üstteki arayüz dili menüleri değiştirir. Alttaki oyun dili çevrilecek hedefi seçer. İngilizce seçeneği orijinal oyunu açar.
5. Hazır bir çeviri yoksa **Diğer işlemler → Google ayarları** bölümünde kendi imzalı bağlantını tanımla. **Bağlantıyı test et**, ardından **10 satır dene** ile sonucu kontrol et.
6. **Çeviriyi başlat** ile devam et. Eksik metinler yapılandırdığın Google Apps Script hizmetine gönderilir. Çeviriyi duraklatıp daha sonra sürdürebilirsin. Kota dolarsa bekle.
7. Oyun dilini gösteren oynat düğmesini kullan. Düzeltmeleri görmek için oyunu kapatıp Puffy’den yeniden başlat.

## Test ekibi için

- Yalnızca kurucuyu paylaş. Kişisel Veri ve Yedek klasörlerini, oyun arşivlerini veya bağlantı anahtarlarını gönderme. Temiz kurulumda başka bir kullanıcının bağlantısı ya da tam çeviri kataloğu bulunmaz.
- **Düzenle ve sözlük** ekranında repliğin İngilizce veya çevrilmiş bir parçasını ara. **Kalite kontrolü** yalnızca uyarılı ya da eksik kayıtlarla başlar. Gerekirse filtreyi **Tümü** yap.
- Repliğe tıkla. Alttaki bölümde konuşmacıyı, dosya adını, satırı ve komşu diyalogları incele. Aynı replik birden fazla yerde geçiyorsa rapor ekranında doğru sahneyi seç.
- **Rapor yaz** ile anlam, üslup, çevrilmemiş metin, biçim veya diğer kategorilerinden birini seç. Öneri isteğe bağlıdır. Sahneyi ve sorunu kısa bir notla anlat.
- Yazı hiç bulunmuyorsa **Listede yok** ile ekranda gördüğün metni elle yaz. Görselin içine gömülü yazılar için de bunu kullan.
- **Raporu kaydet** yerel bir .puffyreport dosyası oluşturur. Dosyada seçilen metin, mevcut çeviri, oyun çalıştırılabilir dosyasının adı, sürüm, dil, sahne bilgisi ve girdiğin notlar yer alır. Rapor otomatik gönderilmez. Göndermeden önce kişisel bilgileri kontrol et. Ekran görüntüleri otomatik eklenmez.

## Raporları inceleme

Aynı oyunu ve dili seçip **Düzenle ve sözlük → Rapor aç** yolunu izle. Rapor kimliği ve kaynak metni yerel kayıtla eşleşmelidir. Çeviri değiştiyse veya yerel düzeltme varsa öneri üzerine yazılmaz. Listede olmayan metinler yalnızca gösterilir.

Öneriyi onaylamak taslağa ekler. Kalıcı olması için **Kaydet ve uygula** gerekir. Aynı kaynak metin birden çok yerde geçiyorsa değişiklik hepsini etkiler. [name], {i}, {/i}, satır sonları ve yüzde işaretlerini koru. **Diğer işlemler → Yedeği geri yükle** ile uygun bir profil yedeğine dönebilirsin.

## Kapsam ve sınırlamalar

- İngilizce kaynaklı, okunabilir .rpy içeren Ren’Py oyunları, desteklenen RPA 2 ve 3 arşivleri ile yerleşik Türkçe paketler taranır. Sadece .rpyc içeren oyunlar, görsele gömülü yazılar ve bazı dinamik ekranlar kapsam dışındadır.
- Türkçe varsayılan hedeftir. Almanca, Fransızca ve Rusça için ayrı profiller bulunur. Bu hedeflerde tam otomasyon çok dilli Google dağıtımını gerektirir. Eski Türkçe hizmetinden gelen yanıtlar başka dile kaydedilmez.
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
```

Kaynak klasöründeki şablonları kişisel bilgilerle değiştirme. Paketleme aracı derlenmiş uygulamayı, Node çalıştırıcısını ve kaynakları kullanır. Veri, Yedek, .git ve kişisel dosyalar kurucuya alınmamalıdır.

## Sürüm notları

| Sürüm | Değişiklik |
|---|---|
| 2.3.0 | Sahne seçmeli yerel test raporları, öneri önizleme, kurucu arşivleme, imzalı bağlantı için şablon ve testler |
| 2.2.1 | Arayüz yenilemesi, dil kontrolü ve üç dilde menü karşılıkları |
| 2.2.0 | Oyun dili seçimi ve ayrı çeviri profilleri |
| 2.1.0 | Sahne bağlamı ve konuşmacı görünümü |
| 2.0.1 | Zaman geçişleri, giriş istemleri ve ek seçenekler |
| 2.0.0 | Google ayarları, kurulum ve geri yükleme |
| 1.4.0 | Yerel yedek, kota yönetimi ve güncelleme kontrolü |
