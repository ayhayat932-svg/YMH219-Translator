using Translator.Models;

namespace Translator.Services;

/// <summary>
/// Uygulamada seçilebilen hazır dil listesi.
/// </summary>
public static class Diller
{
    public static IReadOnlyList<Dil> Tumu { get; } =
    [
        new("tr", "Türkçe"),
        new("en", "İngilizce"),
        new("de", "Almanca"),
        new("fr", "Fransızca"),
        new("es", "İspanyolca"),
        new("it", "İtalyanca"),
        new("pt", "Portekizce"),
        new("nl", "Felemenkçe"),
        new("ru", "Rusça"),
        new("ar", "Arapça"),
        new("el", "Yunanca"),
        new("ja", "Japonca"),
        new("ko", "Korece"),
        new("zh-CN", "Çince (Basitleştirilmiş)"),
    ];

    /// <summary>Koda göre dili bulur; bulamazsa listedeki ilk dili döndürür.</summary>
    public static Dil Bul(string kod) =>
        Tumu.FirstOrDefault(d => d.Kod.Equals(kod, StringComparison.OrdinalIgnoreCase)) ?? Tumu[0];
}
