using System;
using System.IO;
using System.Linq;
partial class Opus {
 static int lang=readLanguage();
 static int readLanguage(){
 try{int i=int.Parse(File.ReadAllText(H("Veri/ui.txt")));return i>=0&&i<5?i:0;}catch{return 0;}
 }
 static readonly string[][] labels={
 new[]{"Güncelleme hazır","Update ready","Update verfügbar","Mise à jour prête","Обновление готово"},
 new[]{"Yedekler","Backups","Sicherungen","Sauvegardes","Резервные копии"},
 new[]{"Kota sınırı. Yeniden deneme bekleniyor.","Limit reached. Waiting to retry.","Limit erreicht. Warte auf neuen Versuch.","Limite atteinte. Nouvelle tentative en attente.","Лимит достигнут. Ожидание повтора."},
 new[]{"OYUNLARIM","My games","Meine Spiele","Mes jeux","Мои игры"},
 new[]{"+   Oyun ekle","+ Add game","+ Spiel hinzufügen","+ Ajouter un jeu","+ Добавить игру"},
 new[]{"Steam’i tara","Scan Steam","Steam durchsuchen","Analyser Steam","Поиск в Steam"},
 new[]{"ÇEVİRİ DURUMU","Translation progress","Fortschritt","Progression","Ход перевода"},
 new[]{"Çeviriyi başlat","Translate","Übersetzen","Traduire","Перевести"},
 new[]{"Çeviriye devam et","Resume","Fortsetzen","Reprendre","Продолжить"},
 new[]{"Duraklat","Pause","Pausieren","Pause","Пауза"},
 new[]{"Türkçe oyna   ›","Play in Turkish","Auf Türkisch spielen","Jouer en turc","Играть на турецком"},
 new[]{"Düzenle ve sözlük","Editor & glossary","Editor & Glossar","Éditeur et glossaire","Редактор и словарь"},
 new[]{"Diğer işlemler","More actions","Weitere Aktionen","Autres actions","Другие действия"},
 new[]{"10 satır dene","Test 10 lines","10 Zeilen testen","Tester 10 lignes","Проверить 10 строк"},
 new[]{"Çeviri içe aktar","Import translation","Übersetzung importieren","Importer une traduction","Импорт перевода"},
 new[]{"Bağlantıyı test et","Test connection","Verbindung testen","Tester la connexion","Проверка связи"},
 new[]{"Oyun ekleyerek başla","Add a game","Spiel hinzufügen","Ajouter un jeu","Добавьте игру"},
 new[]{"Steam oyunlarını otomatik bulurum. Diğer oyunlar için Oyun ekle’ye tıkla.","Choose a game or add one manually.","Spiel wählen oder manuell hinzufügen.","Sélectionnez un jeu ou ajoutez-en un.","Выберите игру или добавьте её вручную."},
 new[]{"REN’PY     /     İNGİLİZCE → TÜRKÇE","English → Turkish","Englisch → Türkisch","Anglais → Turc","Английский → Турецкий"},
 new[]{"REN’PY     /     YERLEŞİK TÜRKÇE","Built-in Turkish","Türkisch integriert","Turc intégré","Встроенный турецкий"},
 new[]{"Türkçe hazır","Ready","Bereit","Prêt","Готово"},
 new[]{"Yerleşik dil paketi","Built-in translation","Sprachpaket","Traduction intégrée","Встроенный перевод"},
 new[]{"Çevrimdışı","Offline","Offline","Hors ligne","Без сети"},
 new[]{"Türkçe oyna ile oyunun kendi çevirisini açabilirsin.","Play using the game's Turkish translation.","Mit der türkischen Spielübersetzung starten.","Jouez avec la traduction turque intégrée.","Можно играть со встроенным турецким переводом."},
 new[]{"Bu sürüm yalnızca okunabilir .rpy kaynakları veya hazır Türkçe dil paketi olan oyunları destekler.","Requires readable .rpy files or a Turkish language pack.","Lesbare .rpy-Dateien oder türkisches Sprachpaket erforderlich.","Fichiers .rpy lisibles ou pack turc requis.","Нужны доступные файлы .rpy или турецкий языковой пакет."},
 new[]{"Başlatınca eksik metinler Google’a gider. Oyun dosyaları değişmez.","Missing lines go to Google. Game files stay unchanged.","Fehlende Texte gehen an Google. Spieldateien bleiben unverändert.","Les textes manquants sont envoyés à Google. Les fichiers du jeu restent intacts.","Тексты без перевода отправляются в Google. Файлы игры не меняются."},
 new[]{"{0:N0} / {1:N0} metin","{0:N0} / {1:N0}","{0:N0} / {1:N0}","{0:N0} / {1:N0}","{0:N0} / {1:N0}"},
 new[]{"{0:N0} kaldı","{0:N0} left","{0:N0} übrig","{0:N0} restants","Осталось {0:N0}"},
 new[]{"{0:N0} inceleme bekliyor","{0:N0} to review","{0:N0} zu prüfen","{0:N0} à vérifier","На проверке {0:N0}"},
 new[]{"Okunabilir diyalog bulunamadı","No readable dialogue","Keine lesbaren Dialoge","Aucun dialogue lisible","Нет доступных диалогов"},
 new[]{"Taranıyor…","Scanning…","Suche läuft…","Analyse…","Поиск…"},
 new[]{"Kaynaklar taranıyor…","Reading files…","Dateien werden gelesen…","Lecture des fichiers…","Чтение файлов…"},
 new[]{"Google bağlantısı kuruluyor…","Connecting to Google…","Verbindung zu Google…","Connexion à Google…","Подключение к Google…"},
 new[]{"Çeviri devam ediyor","Translating…","Übersetzung läuft…","Traduction en cours…","Идёт перевод…"},
 new[]{"Google kotası veya hizmet sınırı","Google limit reached. Try again later.","Google-Limit erreicht. Später erneut versuchen.","Limite Google atteinte. Réessayez plus tard.","Достигнут лимит Google. Повторите позже."},
 new[]{"Duraklatıldı","Paused","Pausiert","En pause","Приостановлено"},
 new[]{"İşlem tamamlandı","Done","Fertig","Terminé","Готово"},
 new[]{"Bağlantı hatası","Connection error","Verbindungsfehler","Erreur de connexion","Ошибка соединения"},
 new[]{"Bağlantı başarılı","Connected","Verbunden","Connexion établie","Подключено"},
 new[]{"Mevcut paket tamamlanıyor…","Finishing batch…","Paket wird abgeschlossen…","Fin du lot en cours…","Завершение пакета…"},
 new[]{"Başlatma isteği gönderildi.","Launching game…","Spiel startet…","Lancement du jeu…","Запуск игры…"},
 new[]{"Düzenlemeler kaydedildi. Açık oyunu yeniden başlat.","Saved. Restart the game to apply.","Gespeichert. Spiel neu starten.","Enregistré. Relancez le jeu.","Сохранено. Перезапустите игру."},
 new[]{"Kaydedilemedi. Etiketleri, satır sonlarını ve sözlüğü kontrol et.","Check tags, line breaks and glossary.","Tags, Zeilenumbrüche und Glossar prüfen.","Vérifiez les balises, les sauts de ligne et le glossaire.","Проверьте теги, переносы строк и словарь."},
 new[]{"İşlem durdu. Oyun dosyalarını veya içe aktarılan çevirileri kontrol et.","Check game files or imported translations.","Spieldateien oder Import prüfen.","Vérifiez les fichiers du jeu ou les traductions importées.","Проверьте файлы игры или импорт."},
 new[]{"Ren’Py oyun klasörü doğrulanamadı. Ana .exe dosyasını seç.","Choose the main Ren’Py .exe file.","Ren’Py-Hauptdatei (.exe) auswählen.","Sélectionnez le fichier .exe principal de Ren’Py.","Выберите основной файл .exe игры Ren’Py."},
 new[]{"Ren’Py oyunu bulunamadı. Oyun ekle ile seçebilirsin.","No Ren’Py games found. Add one manually.","Kein Ren’Py-Spiel gefunden. Manuell hinzufügen.","Aucun jeu Ren’Py trouvé. Ajoutez-en un.","Игры Ren’Py не найдены. Добавьте игру вручную."},
 new[]{"Çeviriler","Translations","Übersetzungen","Traductions","Переводы"},
 new[]{"Oyun sözlüğü","Game glossary","Spielglossar","Glossaire du jeu","Словарь игры"},
 new[]{"İngilizce","English","Englisch","Anglais","Английский"},
 new[]{"Mevcut çeviri","Translation","Übersetzung","Traduction","Перевод"},
 new[]{"Düzeltmem","My edit","Meine Änderung","Ma correction","Моя правка"},
 new[]{"Durum","Status","Status","État","Статус"},
 new[]{"Tümü","All","Alle","Tout","Все"},
 new[]{"İncele","Review","Prüfen","À vérifier","Проверить"},
 new[]{"Eksik","Missing","Fehlt","Manquant","Нет"},
 new[]{"Hazır","Ready","Fertig","Prêt","Готово"},
 new[]{"Ara","Search","Suche","Recherche","Поиск"},
 new[]{"Kaydet ve uygula","Save and apply","Übernehmen","Enregistrer","Применить"},
 new[]{"İngilizce tam metin veya Türkçe terim","English line or Turkish term","Englischer Satz oder türkischer Begriff","Phrase anglaise ou terme turc","Английская строка или турецкий термин"},
 new[]{"Tercih edilen Türkçe","Preferred Turkish","Türkische Übersetzung","Traduction turque","Перевод на турецкий"},
 new[]{"Eksik, aynı veya tekrarlanan terim var.","Missing, identical or duplicate terms.","Fehlende, gleiche oder doppelte Begriffe.","Termes manquants, identiques ou en double.","Пустые или повторяющиеся термины."},
 new[]{"Düzeltmem sütununa yaz. Etiketleri koru. Düzeltmeyi silersen önceki çeviriye dönersin.","Keep tags in your edits. Clear an edit to restore the translation.","Tags beibehalten. Änderung löschen, um die Übersetzung wiederherzustellen.","Conservez les balises. Effacez la correction pour revenir à la traduction.","Сохраняйте теги. Удалите правку, чтобы вернуть перевод."},
 new[]{"Büyük ve küçük harfler önemlidir. Türkçe terimler tam sözcük olarak değişir. Satırı seçip Delete ile silebilirsin.","Case sensitive. Whole words only. Select a row and press Delete to remove it.","Großschreibung beachten. Nur ganze Wörter. Zeile mit Entf löschen.","Respectez la casse. Mots entiers uniquement. Suppr efface la ligne.","Учитывается регистр. Только целые слова. Delete удаляет строку."},
 new[]{"Oyun çevirisi","Game translation","Spielübersetzung","Traduction de jeux","Перевод игр"},
 new[]{"Puffy zaten açık.","Puffy is already open.","Puffy läuft bereits.","Puffy est déjà ouvert.","Puffy уже запущен."},
 new[]{"Çeviri dosyası","Translation file","Übersetzungsdatei","Fichier de traduction","Файл перевода"},
 new[]{"Oyun dosyası","Game file","Spieldatei","Fichier du jeu","Файл игры"},
 new[]{"Yaklaşık {0} dk","About {0} min","Etwa {0} Min.","Environ {0} min","Около {0} мин"},
 };
 static string T(string key){if(lang==0)return key;foreach(var row in labels)if(row[0]==key)return row[lang];return key;}
 static string message(string s){
 if(lang==0||String.IsNullOrEmpty(s))return s;
 foreach(string key in new[]{"Google kotası veya hizmet sınırı","Duraklatıldı","İşlem tamamlandı","Çeviri devam ediyor"})if(s.StartsWith(key))return T(key);
 if(s.StartsWith("İmza"))return T("Bağlantı başarılı");
 if(s.Contains("taranıyor"))return T("Taranıyor…");
 return T("Bağlantı hatası");
 }
}
