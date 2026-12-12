using System.Net.NetworkInformation;
using Translator.Models;
using Translator.Services;

namespace Translator;

/// <summary>
/// Uygulamanın ana penceresi. Çeviri işinin kendisini <see cref="ICeviriServisi"/> yapar;
/// form yalnızca kullanıcıdan girdiyi alır, kontrol eder ve sonucu gösterir.
/// </summary>
public partial class AnaForm : Form
{
    private readonly CeviriServisi _ceviriServisi = new();
    private readonly GecmisYoneticisi _gecmis = new();

    /// <summary>Sesli okuma ilk kullanıldığında oluşturulur (konuşma motoru yoksa uygulama yine açılır).</summary>
    private SesliOkuyucu? _sesliOkuyucu;

    /// <summary>Süren bir çeviri isteği varsa onu iptal etmek için kullanılır; yoksa null.</summary>
    private CancellationTokenSource? _iptalKaynagi;

    public AnaForm()
    {
        InitializeComponent();
        txtKaynak.MaxLength = CeviriServisi.MaksimumKarakter;
        DilleriYukle();
        KarakterSayaciniGuncelle();

        _gecmis.Degisti += (_, _) => GecmisListesiniYenile();
        GecmisListesiniYenile();
    }

    private void DilleriYukle()
    {
        foreach (Dil dil in Diller.Tumu)
        {
            cmbKaynakDil.Items.Add(dil);
            cmbHedefDil.Items.Add(dil);
        }

        cmbKaynakDil.SelectedItem = Diller.Bul("en");
        cmbHedefDil.SelectedItem = Diller.Bul("tr");
    }

    private async void btnCevir_Click(object? sender, EventArgs e)
    {
        // İstek sürerken buton "İptal" işlevi görür.
        if (_iptalKaynagi is not null)
        {
            _iptalKaynagi.Cancel();
            return;
        }

        await CeviriYapAsync();
    }

    private async Task CeviriYapAsync()
    {
        if (cmbKaynakDil.SelectedItem is not Dil kaynakDil || cmbHedefDil.SelectedItem is not Dil hedefDil)
        {
            UyariGoster("Lütfen kaynak ve hedef dili seçin.");
            return;
        }

        // 1) Girdi kontrolü: hatalı girdi için servise hiç istek atılmaz.
        try
        {
            CeviriServisi.GirdiyiDogrula(txtKaynak.Text.Trim(), kaynakDil, hedefDil);
        }
        catch (CeviriHatasi ex)
        {
            UyariGoster(ex.Message);
            txtKaynak.Focus();
            return;
        }

        // 2) Bağlantı kontrolü: hiçbir ağ bağdaştırıcısı bağlı değilse beklemeden haber ver.
        if (!NetworkInterface.GetIsNetworkAvailable())
        {
            UyariGoster("İnternet bağlantısı bulunamadı. Çeviri için internete bağlı olmanız gerekiyor.");
            return;
        }

        // 3) Asenkron istek.
        _iptalKaynagi = new CancellationTokenSource();
        IstekDurumunuAyarla(suruyor: true);
        try
        {
            // await sayesinde istek sürerken arayüz iş parçacığı serbest kalır; pencere donmaz.
            CeviriSonucu sonuc = await _ceviriServisi.CevirAsync(txtKaynak.Text, kaynakDil, hedefDil, _iptalKaynagi.Token);
            SonucuGoster(sonuc);
            _gecmis.Ekle(sonuc);
            DurumYaz($"Çeviri tamamlandı ({kaynakDil.Ad} → {hedefDil.Ad}).");
        }
        catch (OperationCanceledException)
        {
            DurumYaz("Çeviri iptal edildi.");
        }
        catch (CeviriHatasi ex)
        {
            UyariGoster(ex.Message);
        }
        catch (Exception ex)
        {
            // Beklenmeyen her türlü hata: uygulama kapanmaz, kullanıcı bilgilendirilir.
            DurumYaz("Beklenmeyen bir hata oluştu.", hata: true);
            MessageBox.Show(this, $"Beklenmeyen bir hata oluştu:\n{ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _iptalKaynagi.Dispose();
            _iptalKaynagi = null;
            IstekDurumunuAyarla(suruyor: false);
        }
    }

    private void btnDilDegistir_Click(object? sender, EventArgs e)
    {
        (cmbKaynakDil.SelectedItem, cmbHedefDil.SelectedItem) = (cmbHedefDil.SelectedItem, cmbKaynakDil.SelectedItem);

        // Bir çeviri varsa metinleri de yer değiştir; böylece ters yönde hemen çeviri yapılabilir.
        if (txtSonuc.TextLength > 0)
        {
            (txtKaynak.Text, txtSonuc.Text) = (txtSonuc.Text, txtKaynak.Text);
            lstAlternatifler.Items.Clear();
        }
    }

    private void txtKaynak_TextChanged(object? sender, EventArgs e) => KarakterSayaciniGuncelle();

    /// <summary>Ctrl+Enter kısayolu ile çeviri.</summary>
    private void txtKaynak_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            btnCevir.PerformClick();
        }
    }

    private void KarakterSayaciniGuncelle()
    {
        int uzunluk = txtKaynak.TextLength;
        lblKarakter.Text = $"{uzunluk} / {CeviriServisi.MaksimumKarakter} karakter";
        lblKarakter.ForeColor = uzunluk >= CeviriServisi.MaksimumKarakter ? Color.Firebrick : SystemColors.GrayText;
    }

    private void SonucuGoster(CeviriSonucu sonuc)
    {
        txtSonuc.Text = sonuc.CevrilenMetin;

        lstAlternatifler.Items.Clear();
        if (sonuc.Alternatifler.Count == 0)
            lstAlternatifler.Items.Add("(başka anlam bulunamadı)");
        else
            foreach (string alternatif in sonuc.Alternatifler)
                lstAlternatifler.Items.Add(alternatif);
    }

    // ---------------- Kopyalama ve sesli okuma ----------------

    private void btnKopyala_Click(object? sender, EventArgs e)
    {
        if (txtSonuc.TextLength == 0)
        {
            DurumYaz("Kopyalanacak bir çeviri yok.", hata: true);
            return;
        }

        try
        {
            Clipboard.SetText(txtSonuc.Text);
            DurumYaz("Çeviri panoya kopyalandı.");
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            // Pano o an başka bir uygulama tarafından kilitlenmiş olabilir.
            DurumYaz("Pano şu an kullanılamıyor, lütfen tekrar deneyin.", hata: true);
        }
    }

    private void btnSesliOku_Click(object? sender, EventArgs e)
    {
        if (txtSonuc.TextLength == 0 || cmbHedefDil.SelectedItem is not Dil hedefDil)
        {
            DurumYaz("Sesli okunacak bir çeviri yok.", hata: true);
            return;
        }

        try
        {
            _sesliOkuyucu ??= new SesliOkuyucu();

            if (_sesliOkuyucu.Oku(txtSonuc.Text, hedefDil))
            {
                DurumYaz($"Sesli okunuyor ({hedefDil.Ad})...");
            }
            else
            {
                UyariGoster(
                    $"Bilgisayarınızda {hedefDil.Ad} için yüklü bir ses bulunamadı.\n" +
                    "Windows Ayarlar > Zaman ve dil > Konuşma bölümünden bu dil için ses ekleyebilirsiniz.");
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or PlatformNotSupportedException
                                       or System.Runtime.InteropServices.COMException)
        {
            UyariGoster($"Sesli okuma başlatılamadı: {ex.Message}");
        }
    }

    // ---------------- Çeviri geçmişi ----------------

    private void GecmisListesiniYenile()
    {
        lvGecmis.BeginUpdate();
        lvGecmis.Items.Clear();
        foreach (CeviriSonucu kayit in _gecmis.Kayitlar)
        {
            var satir = new ListViewItem(kayit.Zaman.ToString("HH:mm:ss"));
            satir.SubItems.Add($"{kayit.KaynakDil.Kod} → {kayit.HedefDil.Kod}");
            satir.SubItems.Add(kayit.KaynakMetin);
            satir.SubItems.Add(kayit.CevrilenMetin);
            satir.Tag = kayit;
            lvGecmis.Items.Add(satir);
        }
        lvGecmis.EndUpdate();

        bool kayitVar = _gecmis.Kayitlar.Count > 0;
        btnGecmisKaydet.Enabled = btnGecmisTemizle.Enabled = kayitVar;
    }

    /// <summary>Geçmişteki bir kayda çift tıklanınca o çeviriyi tekrar ekrana getirir (istek atmadan).</summary>
    private void lvGecmis_DoubleClick(object? sender, EventArgs e)
    {
        if (_iptalKaynagi is not null || lvGecmis.SelectedItems.Count == 0 ||
            lvGecmis.SelectedItems[0].Tag is not CeviriSonucu kayit)
            return;

        cmbKaynakDil.SelectedItem = kayit.KaynakDil;
        cmbHedefDil.SelectedItem = kayit.HedefDil;
        txtKaynak.Text = kayit.KaynakMetin;
        SonucuGoster(kayit);
        DurumYaz("Geçmişteki çeviri yüklendi.");
    }

    private async void btnGecmisKaydet_Click(object? sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Çeviri geçmişini kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt|JSON dosyası (*.json)|*.json",
            FileName = $"ceviri-gecmisi-{DateTime.Now:yyyyMMdd-HHmm}",
        };
        if (dialog.ShowDialog(this) != DialogResult.OK)
            return;

        try
        {
            await _gecmis.DosyayaKaydetAsync(dialog.FileName);
            DurumYaz($"Geçmiş kaydedildi: {dialog.FileName}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            DurumYaz("Geçmiş kaydedilemedi.", hata: true);
            MessageBox.Show(this, $"Dosya kaydedilemedi:\n{ex.Message}", "Kaydetme hatası",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnGecmisTemizle_Click(object? sender, EventArgs e)
    {
        var cevap = MessageBox.Show(this, "Tüm çeviri geçmişi silinsin mi?", "Geçmişi temizle",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (cevap == DialogResult.Yes)
        {
            _gecmis.Temizle();
            DurumYaz("Geçmiş temizlendi.");
        }
    }

    // ---------------- Yardımcılar ----------------

    private void IstekDurumunuAyarla(bool suruyor)
    {
        btnCevir.Text = suruyor ? "İptal" : "Çevir";
        prgIstek.Visible = suruyor;
        cmbKaynakDil.Enabled = cmbHedefDil.Enabled = btnDilDegistir.Enabled = !suruyor;
        txtKaynak.ReadOnly = suruyor;
        if (suruyor)
            DurumYaz("Çevriliyor... (iptal etmek için İptal'e basın)");
    }

    private void UyariGoster(string mesaj)
    {
        DurumYaz(mesaj, hata: true);
        MessageBox.Show(this, mesaj, "Çeviri yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void DurumYaz(string mesaj, bool hata = false)
    {
        lblDurum.Text = mesaj;
        lblDurum.ForeColor = hata ? Color.Firebrick : SystemColors.ControlText;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _iptalKaynagi?.Cancel();
        _ceviriServisi.Dispose();
        _sesliOkuyucu?.Dispose();
        base.OnFormClosed(e);
    }
}
