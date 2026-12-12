# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması

Kullanıcının girdiği metni bir çeviri web servisine (API) göndererek başka bir dile çeviren
Windows Forms uygulaması. İstekler `HttpClient` ile **asenkron** (`async/await`) gönderilir; çeviri
sürerken arayüz donmaz. Servisten dönen JSON cevabı `System.Text.Json` ile çözümlenir.

> Nesne Tabanlı Programlama (YMH 219) — Ek Uygulama Ödevi

**Öğrenci:** `Ad Soyad` — `Öğrenci No`

---

## Kullanılan teknolojiler

| Teknoloji | Kullanım amacı |
|---|---|
| C# / .NET 10 (`net10.0-windows`) | Uygulama dili ve çatısı |
| Windows Forms | Masaüstü arayüz (TextBox, ComboBox, Button, ListView, StatusStrip) |
| `System.Net.Http.HttpClient` | Çeviri API'sine HTTP isteği |
| `async` / `await`, `CancellationToken` | Arayüzü bloklamadan istek atma ve iptal |
| `System.Text.Json` | API'nin JSON cevabını çözümleme, geçmişi JSON olarak kaydetme |
| **NuGet:** `System.Speech` | Çevrilen metni sesli okuma |

### Kullanılan API: MyMemory

Projede **ücretsiz ve anahtarsız** [MyMemory Translation API](https://mymemory.translated.net/doc/spec.php)
kullanıldı:

```
GET https://api.mymemory.translated.net/get?q=<metin>&langpair=<kaynak>|<hedef>
```

API anahtarı gerekmediği için kaynak kodda ya da repoda gizli bir bilgi yoktur. İleride anahtar
gerektiren bir servise geçilirse anahtar `appsettings.local.json` gibi yerel bir dosyada tutulmalıdır.
Bu dosyalar `.gitignore` ile zaten hariç tutuluyor.

## Kurulum ve çalıştırma

**Gereksinimler:** Windows 10/11, [.NET 10 SDK](https://dotnet.microsoft.com/download) ve internet bağlantısı.
Visual Studio ile açmak için .NET 10'u destekleyen bir sürüm gerekir.

**Visual Studio ile:**
1. Depoyu klonlayın: `git clone https://github.com/ayhayat932-svg/YMH219-Translator.git`
2. `YMH219-Translator.sln` dosyasını açın.
3. **F5** ile çalıştırın. NuGet paketleri ilk derlemede otomatik olarak geri yüklenir.

**Komut satırı ile:**
```powershell
git clone https://github.com/ayhayat932-svg/YMH219-Translator.git
cd YMH219-Translator
dotnet run --project src/Translator
```

## Temel özellikler

- **Dil seçimi:** Hazır listeden (14 dil) kaynak ve hedef dil seçilir. **⇄** butonu iki dili ve metinleri yer değiştirir.
- **Asenkron çeviri:** Çeviri sürerken pencere donmaz. Durum çubuğunda ilerleme gösterilir ve buton **İptal**'e dönüşür.
- **Sözlük, diğer anlamlar:** Servisin çeviri belleğinden gelen alternatif çeviriler ayrı bir listede gösterilir.
- **Hata yönetimi:** Aşağıdaki durumların hepsinde anlaşılır bir mesaj gösterilir ve uygulama kapanmaz:
  - boş metin, 500 karakter sınırının aşılması, aynı dilin seçilmesi (istek atılmadan kontrol edilir)
  - internet bağlantısının olmaması, sunucuya ulaşılamaması, zaman aşımı (15 sn)
  - servisin hata kodu döndürmesi, günlük kotanın dolması, bozuk JSON cevabı
- **Çeviri geçmişi:** Her çeviri listeye eklenir. Bir kayda çift tıklanınca istek atılmadan yeniden yüklenir.
- **Geçmişi kaydetme:** Geçmiş `.txt` (okunabilir) ya da `.json` olarak dosyaya kaydedilebilir.
- **Sesli okuma ve kopyalama:** Çeviri hedef dilin sesiyle okunabilir ya da panoya kopyalanabilir.
- **Kısayol ve sayaç:** `Ctrl+Enter` ile çeviri yapılır. Karakter sayacı `x / 500` biçiminde gösterilir.

## Proje yapısı (nesne tabanlı tasarım)

```
src/Translator/
├── Program.cs                 Giriş noktası, yakalanmamış hata yönetimi
├── AnaForm.cs / .Designer.cs  Arayüz: sadece girdi alır, sonucu gösterir
├── Models/
│   ├── Dil.cs                 record: dil kodu + görünen ad
│   └── CeviriSonucu.cs        record: tek bir çevirinin sonucu
└── Services/
    ├── ICeviriServisi.cs      Çeviri servisi sözleşmesi (arayüz)
    ├── CeviriServisi.cs       MyMemory API'si: HttpClient + async + JSON çözümleme
    ├── CeviriHatasi.cs        Kullanıcıya gösterilecek mesajı taşıyan özel istisna
    ├── Diller.cs              Hazır dil listesi
    ├── GecmisYoneticisi.cs    Geçmişi tutma ve dosyaya kaydetme
    └── SesliOkuyucu.cs        System.Speech ile sesli okuma
```

- **Kapsülleme:** HTTP isteği, URL oluşturma ve JSON çözümleme tamamen `CeviriServisi` içindedir. Form bu ayrıntıları bilmez.
- **Soyutlama:** `ICeviriServisi` arayüzü sayesinde başka bir çeviri API'sine geçmek için yeni bir sınıf yazmak yeterlidir.
- **Hata modeli:** Teknik istisnalar (`HttpRequestException`, `TaskCanceledException`, `JsonException`) servis içinde yakalanır. Bunlar anlaşılır mesajlı `CeviriHatasi`'na çevrilir; asıl hata `InnerException` içinde saklanır.
- **Kaynak yönetimi:** `HttpClient` ve `SpeechSynthesizer` `IDisposable` olarak form kapanırken serbest bırakılır.

## Ekran görüntüleri

**1. Ana ekran:** çeviri, sözlük (diğer anlamlar) ve çeviri geçmişi

![Ana ekran](docs/ekran-goruntuleri/01-ana-ekran.png)

**2. Çeviri sürerken:** arayüz donmaz, ilerleme çubuğu görünür, buton "İptal" olur

![Çeviri sürüyor](docs/ekran-goruntuleri/02-ceviri-suruyor.png)

**3. Hata mesajı:** geçersiz girdide kullanıcı uyarılır, uygulama kapanmaz

![Hata mesajı](docs/ekran-goruntuleri/03-hata-mesaji.png)

## Bilinen sınırlamalar ve geliştirme notları

- MyMemory tek istekte **en fazla 500 karakter** kabul eder. Anonim kullanımda **günlük ücretsiz kota** vardır; kota dolunca uygulama bunu mesajla bildirir.
- "Diğer anlamlar" listesi MyMemory'nin kullanıcı katkılı çeviri belleğinden gelir. Bu yüzden zaman zaman alakasız ya da düşük kaliteli öneriler görünebilir.
- Otomatik dil algılama yoktur; kaynak dil elle seçilir.
- Sesli okuma, Windows'ta o dil için yüklü bir ses olmasına bağlıdır. Ses yoksa uygulama bunu bildirir; sesler *Ayarlar > Zaman ve dil > Konuşma* bölümünden eklenebilir.
- Çeviri geçmişi bellekte tutulur. Uygulama kapanınca silinir, kalıcı olması için "Dosyaya Kaydet" kullanılmalıdır.
- Çevrimdışı kontrol önce ağ bağdaştırıcısına bakar. Bağdaştırıcı bağlı olup internete çıkılamıyorsa hata, istek denendikten sonra (bağlantı hatası ya da zaman aşımı) gösterilir.
