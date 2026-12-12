namespace Translator.Services;

/// <summary>
/// Çeviri sırasında oluşan ve kullanıcıya gösterilebilecek anlaşılır mesaj taşıyan hata.
/// Teknik ayrıntı (asıl istisna) <see cref="Exception.InnerException"/> içinde saklanır.
/// </summary>
public class CeviriHatasi : Exception
{
    public CeviriHatasi(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
    {
    }
}
