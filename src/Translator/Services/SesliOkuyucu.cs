using System.Speech.Synthesis;
using Translator.Models;

namespace Translator.Services;

/// <summary>
/// Windows'un konuşma motorunu (System.Speech) kullanarak metni sesli okur.
/// Hangi dillerin okunabileceği, bilgisayarda yüklü seslere bağlıdır.
/// </summary>
public sealed class SesliOkuyucu : IDisposable
{
    private readonly SpeechSynthesizer _sentezleyici = new();

    public SesliOkuyucu()
    {
        _sentezleyici.SetOutputToDefaultAudioDevice();
    }

    /// <summary>Verilen dil için bilgisayarda yüklü bir ses olup olmadığını döndürür.</summary>
    public bool DilDestekleniyorMu(Dil dil) => SesBul(dil) is not null;

    /// <summary>
    /// Metni, dile uygun sesle arka planda (asenkron) okur. Önceki okuma varsa durdurulur.
    /// </summary>
    /// <returns>Dile uygun ses bulunup okuma başladıysa true; bulunamadıysa false.</returns>
    public bool Oku(string metin, Dil dil)
    {
        if (string.IsNullOrWhiteSpace(metin))
            return false;

        string? sesAdi = SesBul(dil);
        if (sesAdi is null)
            return false;

        Durdur();
        _sentezleyici.SelectVoice(sesAdi);
        _sentezleyici.SpeakAsync(metin);
        return true;
    }

    public void Durdur() => _sentezleyici.SpeakAsyncCancelAll();

    /// <summary>
    /// Dil kodunun ilk kısmı ("zh-CN" → "zh") ile sesin kültürünü eşleştirir;
    /// uygun sesin adını, yoksa null döndürür.
    /// </summary>
    private string? SesBul(Dil dil)
    {
        string dilKodu = dil.Kod.Split('-')[0];
        return _sentezleyici.GetInstalledVoices()
            .Where(v => v.Enabled)
            .Select(v => v.VoiceInfo)
            .FirstOrDefault(bilgi => string.Equals(bilgi?.Culture?.TwoLetterISOLanguageName, dilKodu,
                                                   StringComparison.OrdinalIgnoreCase))
            ?.Name;
    }

    public void Dispose() => _sentezleyici.Dispose();
}
