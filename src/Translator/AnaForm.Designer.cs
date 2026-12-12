namespace Translator;

partial class AnaForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        lblKaynakDil = new Label();
        cmbKaynakDil = new ComboBox();
        btnDilDegistir = new Button();
        lblHedefDil = new Label();
        cmbHedefDil = new ComboBox();
        txtKaynak = new TextBox();
        txtSonuc = new TextBox();
        lblKarakter = new Label();
        btnCevir = new Button();
        grpSozluk = new GroupBox();
        lstAlternatifler = new ListBox();
        statusStrip = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        prgIstek = new ToolStripProgressBar();
        toolTip = new ToolTip(components);
        btnKopyala = new Button();
        btnSesliOku = new Button();
        grpGecmis = new GroupBox();
        lvGecmis = new ListView();
        colSaat = new ColumnHeader();
        colDiller = new ColumnHeader();
        colMetin = new ColumnHeader();
        colCeviri = new ColumnHeader();
        btnGecmisKaydet = new Button();
        btnGecmisTemizle = new Button();
        grpGecmis.SuspendLayout();
        grpSozluk.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();
        //
        // lblKaynakDil
        //
        lblKaynakDil.AutoSize = true;
        lblKaynakDil.Location = new Point(12, 12);
        lblKaynakDil.Name = "lblKaynakDil";
        lblKaynakDil.Size = new Size(66, 15);
        lblKaynakDil.Text = "Kaynak dil:";
        //
        // cmbKaynakDil
        //
        cmbKaynakDil.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynakDil.Location = new Point(12, 32);
        cmbKaynakDil.Name = "cmbKaynakDil";
        cmbKaynakDil.Size = new Size(410, 23);
        cmbKaynakDil.TabIndex = 0;
        //
        // btnDilDegistir
        //
        btnDilDegistir.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        btnDilDegistir.Location = new Point(430, 30);
        btnDilDegistir.Name = "btnDilDegistir";
        btnDilDegistir.Size = new Size(40, 27);
        btnDilDegistir.TabIndex = 1;
        btnDilDegistir.Text = "⇄";
        toolTip.SetToolTip(btnDilDegistir, "Kaynak ve hedef dili yer değiştir");
        btnDilDegistir.UseVisualStyleBackColor = true;
        btnDilDegistir.Click += btnDilDegistir_Click;
        //
        // lblHedefDil
        //
        lblHedefDil.AutoSize = true;
        lblHedefDil.Location = new Point(478, 12);
        lblHedefDil.Name = "lblHedefDil";
        lblHedefDil.Size = new Size(58, 15);
        lblHedefDil.Text = "Hedef dil:";
        //
        // cmbHedefDil
        //
        cmbHedefDil.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedefDil.Location = new Point(478, 32);
        cmbHedefDil.Name = "cmbHedefDil";
        cmbHedefDil.Size = new Size(410, 23);
        cmbHedefDil.TabIndex = 2;
        //
        // txtKaynak
        //
        txtKaynak.Font = new Font("Segoe UI", 11F);
        txtKaynak.Location = new Point(12, 65);
        txtKaynak.Multiline = true;
        txtKaynak.Name = "txtKaynak";
        txtKaynak.PlaceholderText = "Çevrilecek metni buraya yazın...";
        txtKaynak.ScrollBars = ScrollBars.Vertical;
        txtKaynak.Size = new Size(410, 160);
        txtKaynak.TabIndex = 3;
        toolTip.SetToolTip(txtKaynak, "Ctrl+Enter ile çevirebilirsiniz");
        txtKaynak.TextChanged += txtKaynak_TextChanged;
        txtKaynak.KeyDown += txtKaynak_KeyDown;
        //
        // txtSonuc
        //
        txtSonuc.BackColor = SystemColors.Window;
        txtSonuc.Font = new Font("Segoe UI", 11F);
        txtSonuc.Location = new Point(478, 65);
        txtSonuc.Multiline = true;
        txtSonuc.Name = "txtSonuc";
        txtSonuc.PlaceholderText = "Çeviri burada görünecek.";
        txtSonuc.ReadOnly = true;
        txtSonuc.ScrollBars = ScrollBars.Vertical;
        txtSonuc.Size = new Size(410, 160);
        txtSonuc.TabIndex = 6;
        //
        // lblKarakter
        //
        lblKarakter.AutoSize = true;
        lblKarakter.ForeColor = SystemColors.GrayText;
        lblKarakter.Location = new Point(12, 241);
        lblKarakter.Name = "lblKarakter";
        lblKarakter.Size = new Size(0, 15);
        //
        // btnCevir
        //
        btnCevir.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnCevir.Location = new Point(272, 233);
        btnCevir.Name = "btnCevir";
        btnCevir.Size = new Size(150, 32);
        btnCevir.TabIndex = 4;
        btnCevir.Text = "Çevir";
        btnCevir.UseVisualStyleBackColor = true;
        btnCevir.Click += btnCevir_Click;
        //
        // grpSozluk
        //
        grpSozluk.Controls.Add(lstAlternatifler);
        grpSozluk.Location = new Point(600, 275);
        grpSozluk.Name = "grpSozluk";
        grpSozluk.Padding = new Padding(8);
        grpSozluk.Size = new Size(288, 240);
        grpSozluk.TabIndex = 9;
        grpSozluk.TabStop = false;
        grpSozluk.Text = "Sözlük: diğer anlamlar";
        //
        // lstAlternatifler
        //
        lstAlternatifler.Dock = DockStyle.Fill;
        lstAlternatifler.HorizontalScrollbar = true;
        lstAlternatifler.IntegralHeight = false;
        lstAlternatifler.Name = "lstAlternatifler";
        lstAlternatifler.TabIndex = 0;
        //
        // btnKopyala
        //
        btnKopyala.Location = new Point(478, 233);
        btnKopyala.Name = "btnKopyala";
        btnKopyala.Size = new Size(110, 32);
        btnKopyala.TabIndex = 7;
        btnKopyala.Text = "📋 Kopyala";
        toolTip.SetToolTip(btnKopyala, "Çeviriyi panoya kopyala");
        btnKopyala.UseVisualStyleBackColor = true;
        btnKopyala.Click += btnKopyala_Click;
        //
        // btnSesliOku
        //
        btnSesliOku.Location = new Point(594, 233);
        btnSesliOku.Name = "btnSesliOku";
        btnSesliOku.Size = new Size(110, 32);
        btnSesliOku.TabIndex = 8;
        btnSesliOku.Text = "🔊 Sesli Oku";
        toolTip.SetToolTip(btnSesliOku, "Çeviriyi hedef dilin sesiyle oku");
        btnSesliOku.UseVisualStyleBackColor = true;
        btnSesliOku.Click += btnSesliOku_Click;
        //
        // grpGecmis
        //
        grpGecmis.Controls.Add(lvGecmis);
        grpGecmis.Controls.Add(btnGecmisKaydet);
        grpGecmis.Controls.Add(btnGecmisTemizle);
        grpGecmis.Location = new Point(12, 275);
        grpGecmis.Name = "grpGecmis";
        grpGecmis.Size = new Size(576, 240);
        grpGecmis.TabIndex = 8;
        grpGecmis.TabStop = false;
        grpGecmis.Text = "Çeviri geçmişi (yeniden yüklemek için çift tıklayın)";
        //
        // lvGecmis
        //
        lvGecmis.Columns.AddRange(new ColumnHeader[] { colSaat, colDiller, colMetin, colCeviri });
        lvGecmis.FullRowSelect = true;
        lvGecmis.GridLines = true;
        lvGecmis.Location = new Point(10, 22);
        lvGecmis.MultiSelect = false;
        lvGecmis.Name = "lvGecmis";
        lvGecmis.Size = new Size(556, 172);
        lvGecmis.TabIndex = 0;
        lvGecmis.UseCompatibleStateImageBehavior = false;
        lvGecmis.View = View.Details;
        lvGecmis.DoubleClick += lvGecmis_DoubleClick;
        //
        // colSaat
        //
        colSaat.Text = "Saat";
        colSaat.Width = 65;
        //
        // colDiller
        //
        colDiller.Text = "Diller";
        colDiller.Width = 70;
        //
        // colMetin
        //
        colMetin.Text = "Metin";
        colMetin.Width = 205;
        //
        // colCeviri
        //
        colCeviri.Text = "Çeviri";
        colCeviri.Width = 205;
        //
        // btnGecmisKaydet
        //
        btnGecmisKaydet.Location = new Point(10, 200);
        btnGecmisKaydet.Name = "btnGecmisKaydet";
        btnGecmisKaydet.Size = new Size(140, 30);
        btnGecmisKaydet.TabIndex = 1;
        btnGecmisKaydet.Text = "Dosyaya Kaydet...";
        btnGecmisKaydet.UseVisualStyleBackColor = true;
        btnGecmisKaydet.Click += btnGecmisKaydet_Click;
        //
        // btnGecmisTemizle
        //
        btnGecmisTemizle.Location = new Point(156, 200);
        btnGecmisTemizle.Name = "btnGecmisTemizle";
        btnGecmisTemizle.Size = new Size(100, 30);
        btnGecmisTemizle.TabIndex = 2;
        btnGecmisTemizle.Text = "Temizle";
        btnGecmisTemizle.UseVisualStyleBackColor = true;
        btnGecmisTemizle.Click += btnGecmisTemizle_Click;
        //
        // statusStrip
        //
        statusStrip.Items.AddRange(new ToolStripItem[] { lblDurum, prgIstek });
        statusStrip.Location = new Point(0, 528);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(900, 22);
        statusStrip.SizingGrip = false;
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır.";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // prgIstek
        //
        prgIstek.MarqueeAnimationSpeed = 30;
        prgIstek.Name = "prgIstek";
        prgIstek.Size = new Size(120, 16);
        prgIstek.Style = ProgressBarStyle.Marquee;
        prgIstek.Visible = false;
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 550);
        Controls.Add(lblKaynakDil);
        Controls.Add(cmbKaynakDil);
        Controls.Add(btnDilDegistir);
        Controls.Add(lblHedefDil);
        Controls.Add(cmbHedefDil);
        Controls.Add(txtKaynak);
        Controls.Add(txtSonuc);
        Controls.Add(lblKarakter);
        Controls.Add(btnCevir);
        Controls.Add(btnKopyala);
        Controls.Add(btnSesliOku);
        Controls.Add(grpGecmis);
        Controls.Add(grpSozluk);
        Controls.Add(statusStrip);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Çok Dilli Sözlük ve Çeviri";
        grpGecmis.ResumeLayout(false);
        grpSozluk.ResumeLayout(false);
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblKaynakDil;
    private ComboBox cmbKaynakDil;
    private Button btnDilDegistir;
    private Label lblHedefDil;
    private ComboBox cmbHedefDil;
    private TextBox txtKaynak;
    private TextBox txtSonuc;
    private Label lblKarakter;
    private Button btnCevir;
    private GroupBox grpSozluk;
    private ListBox lstAlternatifler;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel lblDurum;
    private ToolStripProgressBar prgIstek;
    private ToolTip toolTip;
    private Button btnKopyala;
    private Button btnSesliOku;
    private GroupBox grpGecmis;
    private ListView lvGecmis;
    private ColumnHeader colSaat;
    private ColumnHeader colDiller;
    private ColumnHeader colMetin;
    private ColumnHeader colCeviri;
    private Button btnGecmisKaydet;
    private Button btnGecmisTemizle;
}
