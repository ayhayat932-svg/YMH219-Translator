using Translator.Models;

namespace Translator.Services;

/// <summary>
/// Çeviri yapan servislerin ortak sözleşmesi.
/// Arayüz (form) yalnızca bu sözleşmeyi bilir; böylece farklı bir çeviri API'sine
/// geçmek için formu değiştirmeden yeni bir sınıf yazmak yeterli olur.
/// </summary>
public interface ICeviriServisi
{
    /// <summary>Metni kaynak dilden hedef dile asenkron olarak çevirir.</summary>
    /// <exception cref="CeviriHatasi">Girdi geçersizse veya servis/ağ hatası oluşursa.</exception>
    /// <exception cref="OperationCanceledException">İşlem kullanıcı tarafından iptal edilirse.</exception>
    Task<CeviriSonucu> CevirAsync(string metin, Dil kaynakDil, Dil hedefDil, CancellationToken iptal = default);
}
