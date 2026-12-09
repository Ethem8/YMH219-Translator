# YMH219 - Çok Dilli Sözlük ve Çeviri Uygulaması

Kullanıcının yazdığı metni seçilen dile çeviren bir Windows Forms uygulaması. Çeviri, bir web servisine (API) `HttpClient` ile asenkron istek gönderilerek yapılır. İstek sürerken arayüz donmaz. Servisten dönen JSON cevabı `System.Text.Json` ile çözümlenir.

> YMH 219 Nesne Tabanlı Programlama dersi, Ek Uygulama Ödevi 8

## Kullanılan teknolojiler

- C# / .NET 10 (`net10.0-windows`), Windows Forms
- `System.Net.Http.HttpClient`: web API çağrısı
- `async` / `await`, `CancellationToken`: asenkron istek ve iptal
- `System.Text.Json` (`JsonDocument`): JSON cevabını çözümleme
- **Ek NuGet paketi yok.** Kullanılan kütüphanelerin hepsi .NET 10 ile birlikte gelir.

### Çeviri servisi: MyMemory

[MyMemory Translation API](https://mymemory.translated.net/doc/spec.php) kullanıldı.

- Ücretsizdir ve **API anahtarı gerektirmez**. Bu yüzden repoda saklanması gereken bir gizli bilgi yok.
- Örnek istek: `GET https://api.mymemory.translated.net/get?q=Merhaba&langpair=tr|en`
- Örnek cevap:

  ```json
  { "responseData": { "translatedText": "Hello", "match": 1 },
    "quotaFinished": false, "responseStatus": 200, "responseDetails": "" }
  ```

## Kurulum ve çalıştırma

1. `git clone https://github.com/Ethem8/YMH219-Translator.git`
2. `YMH219-Translator.sln` dosyasını Visual Studio 2026 ile (.NET 10 SDK gerekir) açın.
3. **F5** ile çalıştırın. İnternet bağlantısı gerekir.

Komut satırından: `dotnet run --project Translator`

## Özellikler

- Hazır dil listesinden **kaynak ve hedef dil** seçimi. Diller: Türkçe, İngilizce, Almanca, Fransızca, İspanyolca, İtalyanca, Rusça, Arapça, Japonca, Çince.
- **⇄** butonu dilleri ve metinleri yer değiştirir.
- **Çevir** butonu veya **Ctrl+Enter** ile çeviri.
- İstek sürerken ilerleme çubuğu döner ve arayüz donmaz. **İptal** butonu isteği durdurur.
- Karakter sayacı gösterilir; servis sınırı 500 karakterdir.
- **Çeviriyi Kopyala** butonu sonucu panoya kopyalar.
- *(İsteğe bağlı)* **Çeviri geçmişi:** en yeni çeviri en üstte listelenir. Bir satıra çift tıklanınca metinler ve diller geri yüklenir.
- *(İsteğe bağlı)* Geçmiş **`.txt` dosyasına kaydedilebilir** ve temizlenebilir.

**Hata yönetimi ve kullanıcı geri bildirimi**

Aşağıdaki durumlarda uygulama kapanmaz. Kullanıcıya anlaşılır bir mesaj gösterilir ve hata durum çubuğuna yazılır.

| Durum | Mesaj |
|---|---|
| İnternet yok / servise ulaşılamıyor (`HttpRequestException`) | "Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edin." |
| 15 saniyede cevap gelmedi (zaman aşımı) | "Çeviri servisi zamanında yanıt vermedi..." |
| Günlük ücretsiz kota doldu (HTTP 429 / `quotaFinished`) | "Servisin günlük ücretsiz çeviri kotası doldu..." |
| Bozuk veya beklenmeyen JSON (`JsonException`) | "Servisten beklenmeyen bir cevap geldi." |
| Boş metin, 500 karakteri aşan metin, aynı kaynak ve hedef dil | Girdi doğrulama mesajları |
| Kullanıcı **İptal**'e bastı | Durum çubuğunda "Çeviri iptal edildi." |

## Sınıf yapısı

| Sınıf | Görevi |
|---|---|
| `Services/ICeviriServisi` | Çeviri servislerinin ortak arayüzü: `CevirAsync(metin, kaynak, hedef, iptal)` |
| `Services/MyMemoryCeviriServisi` | MyMemory API'ye istek atar, JSON'u çözümler, hataları `CeviriHatasi`'na çevirir. Tek bir `HttpClient` örneği paylaşılır. |
| `Services/CeviriHatasi` | Kullanıcıya gösterilebilecek çeviri hatası (özel exception) |
| `Services/CeviriGecmisi` | Yapılan çevirileri tutar ve `.txt` dosyasına kaydeder |
| `Models/Dil` | Dil kodu ve adı. Hazır dil listesi bu sınıfta tutulur. |
| `Models/CeviriSonucu` | Kaynak metin, çeviri, diller ve zaman |
| `MainForm` | Arayüz. Servisi `ICeviriServisi` olarak kullanır, başka bir API ile değiştirilebilir. |

## Ekran görüntüleri

| Çeviri ve geçmiş | İnternet yokken hata mesajı |
|---|---|
| ![Çeviri](screenshots/ceviri.png) | ![Hata](screenshots/cevrimdisi.png) |

## Bilinen sınırlamalar / geliştirme notları

- MyMemory'nin anonim kullanımında günlük bir karakter kotası vardır. İstek başına en fazla 500 karakter çevrilebilir.
- Çeviri kalitesi servisin çeviri belleğine bağlıdır; uzun ve özel metinlerde sonuç kusurlu olabilir.
- Otomatik dil algılama yoktur; kaynak dil elle seçilir.
- Geçmiş yalnızca uygulama açıkken bellekte tutulur. Kalıcı olması için dosyaya kaydedilmelidir.

## Öğrenci

**İbrahim Ethem Erkan** · 240541010
