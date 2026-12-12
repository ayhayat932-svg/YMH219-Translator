using Translator.Models;
using Translator.Services;

namespace Translator;

/// <summary>
/// Uygulamanın ana penceresi. Çeviri işinin kendisini <see cref="ICeviriServisi"/> yapar;
/// form yalnızca kullanıcıdan girdiyi alır ve sonucu gösterir.
/// </summary>
public partial class AnaForm : Form
{
    private readonly CeviriServisi _ceviriServisi = new();

    public AnaForm()
    {
        InitializeComponent();
        DilleriYukle();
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
        if (cmbKaynakDil.SelectedItem is not Dil kaynakDil || cmbHedefDil.SelectedItem is not Dil hedefDil)
            return;

        IstekDurumunuAyarla(suruyor: true);
        try
        {
            // await sayesinde istek sürerken arayüz iş parçacığı serbest kalır; pencere donmaz.
            CeviriSonucu sonuc = await _ceviriServisi.CevirAsync(txtKaynak.Text, kaynakDil, hedefDil);
            SonucuGoster(sonuc);
            DurumYaz($"Çeviri tamamlandı ({kaynakDil.Ad} → {hedefDil.Ad}).");
        }
        catch (CeviriHatasi ex)
        {
            DurumYaz(ex.Message, hata: true);
            MessageBox.Show(this, ex.Message, "Çeviri yapılamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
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

    private void IstekDurumunuAyarla(bool suruyor)
    {
        btnCevir.Enabled = !suruyor;
        prgIstek.Visible = suruyor;
        if (suruyor)
            DurumYaz("Çevriliyor...");
    }

    private void DurumYaz(string mesaj, bool hata = false)
    {
        lblDurum.Text = mesaj;
        lblDurum.ForeColor = hata ? Color.Firebrick : SystemColors.ControlText;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _ceviriServisi.Dispose();
        base.OnFormClosed(e);
    }
}
