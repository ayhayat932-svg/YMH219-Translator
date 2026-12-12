namespace Translator.Models;

/// <summary>
/// Tek bir çeviri işleminin sonucunu tutar.
/// </summary>
/// <param name="KaynakMetin">Kullanıcının girdiği metin.</param>
/// <param name="CevrilenMetin">Servisin döndürdüğü en iyi çeviri.</param>
/// <param name="KaynakDil">Metnin dili.</param>
/// <param name="HedefDil">Çevrilen dil.</param>
/// <param name="Alternatifler">Servisin önerdiği diğer anlamlar / çeviriler (sözlük kısmı).</param>
/// <param name="Zaman">Çevirinin yapıldığı an.</param>
public sealed record CeviriSonucu(
    string KaynakMetin,
    string CevrilenMetin,
    Dil KaynakDil,
    Dil HedefDil,
    IReadOnlyList<string> Alternatifler,
    DateTime Zaman);
