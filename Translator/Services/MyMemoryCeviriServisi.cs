using System;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Translator.Models;

namespace Translator.Services
{
    /// <summary>
    /// MyMemory çeviri API'si (https://mymemory.translated.net) ile çeviri.
    /// Ücretsizdir ve anahtar gerektirmez; anonim kullanımda günlük kota vardır.
    /// Örnek istek: GET https://api.mymemory.translated.net/get?q=Merhaba&amp;langpair=tr|en
    /// </summary>
    public class MyMemoryCeviriServisi : ICeviriServisi
    {
        // HttpClient her istekte yeniden oluşturulmamalı (soket tükenmesi); tek örnek paylaşılır.
        private static readonly HttpClient Istemci = IstemciOlustur();

        public string Ad
        {
            get { return "MyMemory Translation API"; }
        }

        public int AzamiKarakter
        {
            get { return 500; }
        }

        private static HttpClient IstemciOlustur()
        {
            var istemci = new HttpClient
            {
                BaseAddress = new Uri("https://api.mymemory.translated.net/"),
                Timeout = TimeSpan.FromSeconds(15)
            };
            istemci.DefaultRequestHeaders.UserAgent.ParseAdd("YMH219-Translator/1.0");
            return istemci;
        }

        public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal)
        {
            GirdiyiDogrula(metin, kaynak, hedef);
            string temizMetin = metin.Trim();

            string adres = "get?q=" + Uri.EscapeDataString(temizMetin)
                         + "&langpair=" + Uri.EscapeDataString(kaynak.Kod + "|" + hedef.Kod);

            string json;
            try
            {
                using (HttpResponseMessage cevap = await Istemci.GetAsync(adres, iptal))
                {
                    if (cevap.StatusCode == (HttpStatusCode)429)
                    {
                        throw new CeviriHatasi("Servisin günlük ücretsiz çeviri kotası doldu. Daha sonra tekrar deneyin.");
                    }
                    if (!cevap.IsSuccessStatusCode)
                    {
                        throw new CeviriHatasi("Çeviri servisi hata döndürdü (HTTP " + (int)cevap.StatusCode + ").");
                    }
                    json = await cevap.Content.ReadAsStringAsync(iptal);
                }
            }
            catch (OperationCanceledException) when (iptal.IsCancellationRequested)
            {
                throw; // Kullanıcı "İptal"e bastı; form bunu ayrıca ele alır.
            }
            catch (TaskCanceledException ex)
            {
                // Kullanıcı iptal etmediyse TaskCanceledException zaman aşımı demektir.
                throw new CeviriHatasi("Çeviri servisi zamanında yanıt vermedi. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
            }
            catch (HttpRequestException ex)
            {
                throw new CeviriHatasi("Çeviri servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.", ex);
            }

            string ceviri = CevabiCozumle(json);
            return new CeviriSonucu(temizMetin, ceviri, kaynak, hedef);
        }

        private void GirdiyiDogrula(string metin, Dil kaynak, Dil hedef)
        {
            if (string.IsNullOrWhiteSpace(metin))
            {
                throw new CeviriHatasi("Çevrilecek bir metin girin.");
            }
            if (metin.Trim().Length > AzamiKarakter)
            {
                throw new CeviriHatasi("Metin en fazla " + AzamiKarakter + " karakter olabilir.");
            }
            if (kaynak == null || hedef == null)
            {
                throw new CeviriHatasi("Kaynak ve hedef dili seçin.");
            }
            if (kaynak.Kod == hedef.Kod)
            {
                throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz.");
            }
        }

        /// <summary>
        /// Örnek cevap:
        /// { "responseData": { "translatedText": "Hello", "match": 1 },
        ///   "responseStatus": 200, "responseDetails": "" }
        /// </summary>
        private static string CevabiCozumle(string json)
        {
            try
            {
                using (JsonDocument belge = JsonDocument.Parse(json))
                {
                    JsonElement kok = belge.RootElement;

                    // responseStatus bazen sayı (200), bazen metin ("403") olarak geliyor.
                    int durum = 200;
                    if (kok.TryGetProperty("responseStatus", out JsonElement durumOgesi))
                    {
                        if (durumOgesi.ValueKind == JsonValueKind.Number)
                        {
                            durum = durumOgesi.GetInt32();
                        }
                        else if (durumOgesi.ValueKind == JsonValueKind.String)
                        {
                            int.TryParse(durumOgesi.GetString(), out durum);
                        }
                    }

                    string ayrinti = kok.TryGetProperty("responseDetails", out JsonElement ayrintiOgesi)
                                     && ayrintiOgesi.ValueKind == JsonValueKind.String
                        ? ayrintiOgesi.GetString()
                        : null;

                    bool kotaBitti = kok.TryGetProperty("quotaFinished", out JsonElement kotaOgesi)
                                     && kotaOgesi.ValueKind == JsonValueKind.True;

                    if (durum == 429 || kotaBitti)
                    {
                        throw new CeviriHatasi("Servisin günlük ücretsiz çeviri kotası doldu. Daha sonra tekrar deneyin.");
                    }
                    if (durum != 200)
                    {
                        throw new CeviriHatasi("Çeviri yapılamadı: " + (string.IsNullOrEmpty(ayrinti) ? "servis hatası (" + durum + ")" : ayrinti));
                    }

                    string ceviri = kok.GetProperty("responseData").GetProperty("translatedText").GetString();
                    if (string.IsNullOrWhiteSpace(ceviri))
                    {
                        throw new CeviriHatasi("Servis boş bir çeviri döndürdü.");
                    }
                    if (ceviri.StartsWith("MYMEMORY WARNING", StringComparison.OrdinalIgnoreCase))
                    {
                        throw new CeviriHatasi("Servisin günlük ücretsiz çeviri kotası doldu. Daha sonra tekrar deneyin.");
                    }

                    // Servis bazı karakterleri HTML olarak kodluyor (ör. &#39; → ').
                    return WebUtility.HtmlDecode(ceviri);
                }
            }
            catch (JsonException ex)
            {
                throw new CeviriHatasi("Servisten beklenmeyen bir cevap geldi.", ex);
            }
            catch (InvalidOperationException ex)
            {
                // GetProperty/GetString beklenen alan yoksa veya tipi farklıysa.
                throw new CeviriHatasi("Servisten beklenmeyen bir cevap geldi.", ex);
            }
            catch (System.Collections.Generic.KeyNotFoundException ex)
            {
                throw new CeviriHatasi("Servisten beklenmeyen bir cevap geldi.", ex);
            }
        }
    }
}
