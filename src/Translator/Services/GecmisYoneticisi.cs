using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Translator.Models;

namespace Translator.Services;

/// <summary>
/// Yapılan çevirilerin geçmişini bellekte tutar ve istenirse dosyaya kaydeder.
/// </summary>
public sealed class GecmisYoneticisi
{
    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        WriteIndented = true,
        // Türkçe karakterler (ç, ğ, ş...) ç gibi kaçışlarla değil, okunur biçimde yazılsın.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly List<CeviriSonucu> _kayitlar = [];

    /// <summary>Geçmiş her değiştiğinde tetiklenir; form listeyi bu olayla yeniler.</summary>
    public event EventHandler? Degisti;

    /// <summary>Kayıtlar, en yenisi başta olacak şekilde.</summary>
    public IReadOnlyList<CeviriSonucu> Kayitlar => _kayitlar;

    public void Ekle(CeviriSonucu sonuc)
    {
        ArgumentNullException.ThrowIfNull(sonuc);
        _kayitlar.Insert(0, sonuc);
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    public void Temizle()
    {
        _kayitlar.Clear();
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Geçmişi dosyaya kaydeder. Uzantı ".json" ise JSON, değilse okunabilir düz metin olarak yazar.
    /// </summary>
    public async Task DosyayaKaydetAsync(string dosyaYolu)
    {
        string icerik = Path.GetExtension(dosyaYolu).Equals(".json", StringComparison.OrdinalIgnoreCase)
            ? JsonSerializer.Serialize(_kayitlar, JsonAyarlari)
            : DuzMetneCevir();

        await File.WriteAllTextAsync(dosyaYolu, icerik, Encoding.UTF8);
    }

    private string DuzMetneCevir()
    {
        var sb = new StringBuilder();
        sb.AppendLine("ÇEVİRİ GEÇMİŞİ");
        sb.AppendLine(new string('=', 40));

        foreach (CeviriSonucu k in _kayitlar)
        {
            sb.AppendLine($"[{k.Zaman:dd.MM.yyyy HH:mm:ss}] {k.KaynakDil.Ad} → {k.HedefDil.Ad}");
            sb.AppendLine($"  Metin : {k.KaynakMetin}");
            sb.AppendLine($"  Çeviri: {k.CevrilenMetin}");
            if (k.Alternatifler.Count > 0)
                sb.AppendLine($"  Diğer : {string.Join(", ", k.Alternatifler)}");
            sb.AppendLine();
        }

        return sb.ToString();
    }
}
