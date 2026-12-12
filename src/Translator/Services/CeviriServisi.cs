using System.Net;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services;

/// <summary>
/// MyMemory (https://mymemory.translated.net) çeviri API'sini kullanan servis.
/// API ücretsizdir ve anahtar gerektirmez; anonim kullanımda günlük kota ve
/// istek başına 500 karakter sınırı vardır.
/// </summary>
public sealed class CeviriServisi : ICeviriServisi, IDisposable
{
    /// <summary>MyMemory'nin tek istekte kabul ettiği en fazla karakter sayısı.</summary>
    public const int MaksimumKarakter = 500;

    private const string ApiAdresi = "https://api.mymemory.translated.net/get";

    private readonly HttpClient _http;

    public CeviriServisi()
        : this(new HttpClient { Timeout = TimeSpan.FromSeconds(15) })
    {
    }

    /// <summary>Dışarıdan HttpClient verilebilmesi (ör. test için) amacıyla ek kurucu.</summary>
    public CeviriServisi(HttpClient http)
    {
        _http = http ?? throw new ArgumentNullException(nameof(http));
    }

    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynakDil, Dil hedefDil, CancellationToken iptal = default)
    {
        ArgumentNullException.ThrowIfNull(kaynakDil);
        ArgumentNullException.ThrowIfNull(hedefDil);

        metin = metin?.Trim() ?? string.Empty;
        GirdiyiDogrula(metin, kaynakDil, hedefDil);

        string adres = $"{ApiAdresi}?q={Uri.EscapeDataString(metin)}" +
                       $"&langpair={Uri.EscapeDataString($"{kaynakDil.Kod}|{hedefDil.Kod}")}";

        string json;
        try
        {
            using HttpResponseMessage cevap = await _http.GetAsync(adres, iptal);

            if (!cevap.IsSuccessStatusCode)
            {
                throw new CeviriHatasi(
                    $"Çeviri servisi hata döndürdü (HTTP {(int)cevap.StatusCode}). Lütfen biraz sonra tekrar deneyin.");
            }

            json = await cevap.Content.ReadAsStringAsync(iptal);
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested)
        {
            // Kullanıcı iptal etti: hatayı olduğu gibi yukarı ilet.
            throw;
        }
        catch (TaskCanceledException ex)
        {
            // İptal istenmediği hâlde iptal edildiyse sebep HttpClient zaman aşımıdır.
            throw new CeviriHatasi(
                "Çeviri servisi zamanında cevap vermedi (zaman aşımı). İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi(
                "Çeviri servisine bağlanılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.", ex);
        }

        return Cozumle(json, metin, kaynakDil, hedefDil);
    }

    /// <summary>İstek atmadan önce girdinin geçerli olup olmadığını kontrol eder.</summary>
    public static void GirdiyiDogrula(string metin, Dil kaynakDil, Dil hedefDil)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new CeviriHatasi("Lütfen çevrilecek bir metin girin.");

        if (metin.Length > MaksimumKarakter)
            throw new CeviriHatasi($"Metin en fazla {MaksimumKarakter} karakter olabilir (şu an {metin.Length}).");

        if (kaynakDil.Kod == hedefDil.Kod)
            throw new CeviriHatasi("Kaynak ve hedef dil aynı olamaz. Lütfen farklı iki dil seçin.");
    }

    /// <summary>
    /// MyMemory'nin JSON cevabını çözümler. Örnek cevap:
    /// <code>
    /// {
    ///   "responseData": { "translatedText": "Merhaba dünya", "match": 1 },
    ///   "responseStatus": 200,
    ///   "responseDetails": "",
    ///   "quotaFinished": false,
    ///   "matches": [ { "translation": "Merhaba dünya", ... }, ... ]
    /// }
    /// </code>
    /// </summary>
    private static CeviriSonucu Cozumle(string json, string metin, Dil kaynakDil, Dil hedefDil)
    {
        try
        {
            using JsonDocument belge = JsonDocument.Parse(json);
            JsonElement kok = belge.RootElement;

            int durum = DurumKodunuOku(kok);
            if (durum != 200)
            {
                string detay = kok.TryGetProperty("responseDetails", out JsonElement d) && d.ValueKind == JsonValueKind.String
                    ? d.GetString() ?? string.Empty
                    : string.Empty;
                throw new CeviriHatasi($"Çeviri servisi isteği kabul etmedi (kod {durum}). {detay}".Trim());
            }

            if (kok.TryGetProperty("quotaFinished", out JsonElement kota) && kota.ValueKind == JsonValueKind.True)
                throw new CeviriHatasi("Çeviri servisinin günlük ücretsiz kotası doldu. Lütfen daha sonra tekrar deneyin.");

            string ceviri = kok.GetProperty("responseData").GetProperty("translatedText").GetString() ?? string.Empty;
            ceviri = WebUtility.HtmlDecode(ceviri).Trim();

            if (ceviri.Length == 0)
                throw new CeviriHatasi("Çeviri servisi boş bir sonuç döndürdü.");

            return new CeviriSonucu(metin, ceviri, kaynakDil, hedefDil, AlternatifleriOku(kok, ceviri), DateTime.Now);
        }
        catch (Exception ex) when (ex is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new CeviriHatasi("Çeviri servisinden beklenmeyen biçimde bir cevap alındı.", ex);
        }
    }

    /// <summary>"responseStatus" bazen sayı (200), bazen metin ("403") olarak gelir; ikisini de okur.</summary>
    private static int DurumKodunuOku(JsonElement kok)
    {
        if (!kok.TryGetProperty("responseStatus", out JsonElement durum))
            return 200;

        return durum.ValueKind switch
        {
            JsonValueKind.Number when durum.TryGetInt32(out int sayi) => sayi,
            JsonValueKind.String when int.TryParse(durum.GetString(), out int sayi) => sayi,
            _ => 0,
        };
    }

    /// <summary>"matches" dizisindeki, ana çeviriden farklı olan çevirileri (diğer anlamlar) toplar.</summary>
    private static List<string> AlternatifleriOku(JsonElement kok, string anaCeviri)
    {
        var alternatifler = new List<string>();

        if (!kok.TryGetProperty("matches", out JsonElement eslesmeler) || eslesmeler.ValueKind != JsonValueKind.Array)
            return alternatifler;

        foreach (JsonElement eslesme in eslesmeler.EnumerateArray())
        {
            if (!eslesme.TryGetProperty("translation", out JsonElement t) || t.ValueKind != JsonValueKind.String)
                continue;

            string aday = WebUtility.HtmlDecode(t.GetString() ?? string.Empty).Trim();
            bool yeni = aday.Length > 0
                        && !aday.Equals(anaCeviri, StringComparison.CurrentCultureIgnoreCase)
                        && !alternatifler.Contains(aday, StringComparer.CurrentCultureIgnoreCase);
            if (yeni)
                alternatifler.Add(aday);
        }

        return alternatifler;
    }

    public void Dispose() => _http.Dispose();
}
