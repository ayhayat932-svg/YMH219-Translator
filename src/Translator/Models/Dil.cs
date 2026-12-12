namespace Translator.Models;

/// <summary>
/// Çeviride kullanılabilecek bir dili temsil eder.
/// <para><see cref="Kod"/>: API'ye gönderilen ISO dil kodu (ör. "tr", "en").</para>
/// <para><see cref="Ad"/>: Arayüzde kullanıcıya gösterilen ad (ör. "Türkçe").</para>
/// </summary>
public sealed record Dil(string Kod, string Ad)
{
    /// <summary>ComboBox gibi kontroller nesneyi listelerken bu metni gösterir.</summary>
    public override string ToString() => Ad;
}
