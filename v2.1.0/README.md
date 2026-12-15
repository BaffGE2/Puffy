# Puffy 2.0.0

## İlk test

Mevcut 1.4 dizinine kurulumda kayıtlı bağlantı korunur. Yeni bir dizinde Diğer işlemler → Google ayarları bölümüne kendi Apps Script adresini ve imzalama anahtarını gir. Anahtar Windows kullanıcı hesabına bağlı biçimde şifrelenir.

Düzenle ve sözlük bölümünde Sayı farkı ve Uzun metin filtrelerini kullan. Rakamların yazıyla verilmesi de uyarı üretebilir. Tamamlandı durumu taranan kayıtların işlendiğini gösterir. Ekran içine gömülmüş resimler, dinamik içerik ve sadece derlenmiş kaynaklar kapsam dışındadır.

## Kurulum ve güncelleme

Puffy kapalıyken Puffy-Kurulum-2.0.0.exe dosyasını çalıştır. Mevcut Puffy klasörünü veya boş bir klasör seç. Uygulama, motor ve kaynaklar yenilenir. Veri dizini korunur. Önceki uygulama dosyaları Yedek altında tutulur. Yerel kaynak değişikliklerini kurulumdan önce kaydet. Yeni kurulum kişisel Google bağlantısı içermez.

Tam çeviride Google hizmeti durma sinyali verirse Puffy açık kaldığı sürece 30 ve 60 dakika arayla en fazla iki kez yeniden dener. Bu süreler kota yenilenme tahmini değildir. Duraklat ile beklemeyi kesebilirsin. Deneme modu otomatik tekrar yapmaz.

Diğer işlemler → Yedekler ile etkin profilin yedeğini alıp klasörü aç. Çeviri başında ve sonunda, düzeltme ve içe aktarma öncesinde de yedek alınır. Profil başına son 10 farklı JSON yedeği saklanır. Diğer işlemler → Yedeği geri yükle ile tarih seç. Dosya bütünlüğü denetlenir ve mevcut profil yedeklenir. Geri yükledikten sonra oyunu yeniden başlat. Yedekler oyun metni içerir, paylaşma.

Standart Program Files klasöründe kurulu ve BaffGE2/Puffy erişimine sahip GitHub CLI varsa açılışta son kararlı GitHub Release kontrol edilir. Uygun SHA-256 bilgisi taşıyan daha yeni Puffy-Kurulum-X.Y.Z.exe paketi Guncelleme dizinine indirilir ve doğrulanır. Kurulumu kullanıcı başlatır. Sadece kaynak kodu göndermek bir Release oluşturmaz.

Paket üretmek için derleme sonrası proje kökünde Motor\node.exe Kaynak\paket.cjs çalıştır. Kurulumun temiz kurulum ve güncelleme testi geçici klasörde yürütülür.

Sağ üstteki dil listesi Türkçe, İngilizce, Almanca, Fransızca ve Rusça arayüz sunar. Tercih Veri/ui.txt içinde saklanır. Oyun çevirisi İngilizceden Türkçeye yapılır. Deneme, içe aktarma ve bağlantı testi Diğer işlemler menüsündedir.

Windows üzerinde Ren’Py oyunlarını İngilizceden Türkçeye çevirmek için kişisel masaüstü uygulaması.

## Kullanım

Puffy.exe dosyasını aç. Steam listesinden oyun seç veya Oyun ekle ile ana oyun dosyasını göster. Hazır Türkçe paket varsa Türkçe oyna seçeneği görünür. Diğer desteklenen oyunlarda önce 10 satır dene ile sonucu kontrol et. Çeviriyi başlattığında yalnızca eksik metinler Google Apps Script hizmetine gönderilir. Kota ya da bağlantı sorunu oluşursa son paketten devam edebilirsin. Duraklat düğmesi mevcut paketin bitmesini bekler.

Steam’i tara, Steam kütüphanelerindeki Ren’Py oyunlarını yeniden arar. Düzenle ve sözlük ekranında İncele veya Eksik filtresini seç. Düzeltmem sütunu mevcut çevirinin önüne geçer. Özel adları aynen onaylamak için kaynağı buraya kopyala. Etiketleri ve satır sonlarını koru. Düzeltmeyi temizleyerek eski çeviriye dön. Oyun sözlüğü tam İngilizce satırları veya Türkçe çevirideki tam sözcükleri büyük küçük harfe duyarlı değiştirir. Kaydet ve uygula ile oyun profiline kaydet. Açık oyunu yeniden başlat. Steam bildirimleri kapsam dışıdır.

## Dosyalar

- Kaynak dizininde Windows arayüzü, arşiv okuyucu, otomasyon, testler ve Apps Script şablonu yer alır.
- Motor dizini bu bilgisayarda kullanılan Node.js çalışma ortamını içerir.
- Veri dizini oyun profillerini, kişisel bağlantı ayarlarını ve çevirileri içerir. İmzalama anahtarı mevcut Windows kullanıcısına bağlıdır.
- Yedek dizini güncelleme öncesi yerel kopyayı tutar.

## Geliştirme

Windows .NET Framework 4.8 ile Kaynak/Derle.cmd dosyasını çalıştır. Motor/node.exe olarak Node.js 24 gerekir. Google hizmeti için Bridge.gs içindeki yer tutucuyu kendi özel projen üzerinde yapılandır. Kaynak şablonuna gerçek anahtar yazma. Veri/google.txt dağıtım adresini, Veri/opus.key ise Windows DPAPI ile korunan eşleşen anahtarı içerir. Git yalnızca kaynakları izler. Gizli bilgileri, oyun içeriklerini ve yerel yedekleri depoya koyma.

Basit .rpy diyalogları, desteklenen RPA-2.0 ve RPA-3.0 arşivleri ve yerleşik Türkçe paketler taranır. Sadece derlenmiş .rpyc dosyalarından yeni çeviri oluşturulamaz. Otomatik çeviriler bağlam hataları içerebilir.
