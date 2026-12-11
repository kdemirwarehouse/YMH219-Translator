#nullable disable
namespace Translator.WinForms;

partial class AyarlarFormu
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        tlpAyar = new TableLayoutPanel();
        lblDeepL = new Label();
        txtDeepL = new TextBox();
        lblLibreAdres = new Label();
        txtLibreAdres = new TextBox();
        lblLibreAnahtar = new Label();
        txtLibreAnahtar = new TextBox();
        lblZaman = new Label();
        nudZaman = new NumericUpDown();
        chkGoster = new CheckBox();
        lblBilgi = new Label();
        lblHata = new Label();
        flowButonlar = new FlowLayoutPanel();
        btnKaydet = new Button();
        btnVazgec = new Button();
        tlpAyar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudZaman).BeginInit();
        flowButonlar.SuspendLayout();
        SuspendLayout();
        //
        // tlpAyar: solda etiketler, sağda giriş alanları
        //
        tlpAyar.ColumnCount = 2;
        tlpAyar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpAyar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpAyar.Controls.Add(lblDeepL, 0, 0);
        tlpAyar.Controls.Add(txtDeepL, 1, 0);
        tlpAyar.Controls.Add(lblLibreAdres, 0, 1);
        tlpAyar.Controls.Add(txtLibreAdres, 1, 1);
        tlpAyar.Controls.Add(lblLibreAnahtar, 0, 2);
        tlpAyar.Controls.Add(txtLibreAnahtar, 1, 2);
        tlpAyar.Controls.Add(lblZaman, 0, 3);
        tlpAyar.Controls.Add(nudZaman, 1, 3);
        tlpAyar.Controls.Add(chkGoster, 1, 4);
        tlpAyar.Controls.Add(lblBilgi, 0, 5);
        tlpAyar.Controls.Add(lblHata, 0, 6);
        tlpAyar.Controls.Add(flowButonlar, 0, 7);
        tlpAyar.Dock = DockStyle.Fill;
        tlpAyar.Name = "tlpAyar";
        tlpAyar.Padding = new Padding(14);
        tlpAyar.RowCount = 8;
        for (int i = 0; i < 8; i++)
            tlpAyar.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        //
        // lblDeepL / txtDeepL
        //
        lblDeepL.Anchor = AnchorStyles.Left;
        lblDeepL.AutoSize = true;
        lblDeepL.Name = "lblDeepL";
        lblDeepL.Text = "DeepL API anahtarı";
        txtDeepL.Dock = DockStyle.Fill;
        txtDeepL.Name = "txtDeepL";
        txtDeepL.TabIndex = 0;
        txtDeepL.UseSystemPasswordChar = true;
        //
        // lblLibreAdres / txtLibreAdres
        //
        lblLibreAdres.Anchor = AnchorStyles.Left;
        lblLibreAdres.AutoSize = true;
        lblLibreAdres.Name = "lblLibreAdres";
        lblLibreAdres.Text = "LibreTranslate adresi";
        txtLibreAdres.Dock = DockStyle.Fill;
        txtLibreAdres.Name = "txtLibreAdres";
        txtLibreAdres.PlaceholderText = "http://localhost:5000";
        txtLibreAdres.TabIndex = 1;
        //
        // lblLibreAnahtar / txtLibreAnahtar
        //
        lblLibreAnahtar.Anchor = AnchorStyles.Left;
        lblLibreAnahtar.AutoSize = true;
        lblLibreAnahtar.Name = "lblLibreAnahtar";
        lblLibreAnahtar.Text = "LibreTranslate anahtarı";
        txtLibreAnahtar.Dock = DockStyle.Fill;
        txtLibreAnahtar.Name = "txtLibreAnahtar";
        txtLibreAnahtar.PlaceholderText = "sunucu istemiyorsa boş bırakın";
        txtLibreAnahtar.TabIndex = 2;
        txtLibreAnahtar.UseSystemPasswordChar = true;
        //
        // lblZaman / nudZaman
        //
        lblZaman.Anchor = AnchorStyles.Left;
        lblZaman.AutoSize = true;
        lblZaman.Name = "lblZaman";
        lblZaman.Text = "Zaman aşımı (saniye)";
        nudZaman.Anchor = AnchorStyles.Left;
        nudZaman.Maximum = 120;
        nudZaman.Minimum = 5;
        nudZaman.Name = "nudZaman";
        nudZaman.Size = new Size(90, 29);
        nudZaman.TabIndex = 3;
        nudZaman.Value = 15;
        //
        // chkGoster
        //
        chkGoster.AutoSize = true;
        chkGoster.Name = "chkGoster";
        chkGoster.TabIndex = 4;
        chkGoster.Text = "Anahtarları göster";
        chkGoster.UseVisualStyleBackColor = true;
        //
        // lblBilgi
        //
        tlpAyar.SetColumnSpan(lblBilgi, 2);
        lblBilgi.AutoSize = true;
        lblBilgi.ForeColor = SystemColors.GrayText;
        lblBilgi.MaximumSize = new Size(500, 0);
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Padding = new Padding(0, 10, 0, 6);
        lblBilgi.Text = "Boş bırakılan servis kullanılmaz; MyMemory her zaman son çare olarak çalışır. " +
                        "Değişiklikler hemen geçerli olur ve uygulama klasöründeki ayarlar.local.json dosyasına yazılır.";
        //
        // lblHata
        //
        tlpAyar.SetColumnSpan(lblHata, 2);
        lblHata.AutoSize = true;
        lblHata.ForeColor = Color.Firebrick;
        lblHata.MaximumSize = new Size(500, 0);
        lblHata.Name = "lblHata";
        //
        // flowButonlar
        //
        tlpAyar.SetColumnSpan(flowButonlar, 2);
        flowButonlar.AutoSize = true;
        flowButonlar.Controls.Add(btnKaydet);
        flowButonlar.Controls.Add(btnVazgec);
        flowButonlar.Dock = DockStyle.Fill;
        flowButonlar.FlowDirection = FlowDirection.RightToLeft;
        flowButonlar.Name = "flowButonlar";
        //
        // btnKaydet
        //
        btnKaydet.AutoSize = true;
        btnKaydet.MinimumSize = new Size(100, 34);
        btnKaydet.Name = "btnKaydet";
        btnKaydet.TabIndex = 5;
        btnKaydet.Text = "Kaydet";
        btnKaydet.UseVisualStyleBackColor = true;
        //
        // btnVazgec
        //
        btnVazgec.AutoSize = true;
        btnVazgec.DialogResult = DialogResult.Cancel;
        btnVazgec.MinimumSize = new Size(100, 34);
        btnVazgec.Name = "btnVazgec";
        btnVazgec.TabIndex = 6;
        btnVazgec.Text = "Vazgeç";
        btnVazgec.UseVisualStyleBackColor = true;
        //
        // AyarlarFormu
        //
        AcceptButton = btnKaydet;
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        CancelButton = btnVazgec;
        ClientSize = new Size(540, 330);
        Controls.Add(tlpAyar);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AyarlarFormu";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Ayarlar";
        tlpAyar.ResumeLayout(false);
        tlpAyar.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudZaman).EndInit();
        flowButonlar.ResumeLayout(false);
        flowButonlar.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tlpAyar;
    private Label lblDeepL;
    private TextBox txtDeepL;
    private Label lblLibreAdres;
    private TextBox txtLibreAdres;
    private Label lblLibreAnahtar;
    private TextBox txtLibreAnahtar;
    private Label lblZaman;
    private NumericUpDown nudZaman;
    private CheckBox chkGoster;
    private Label lblBilgi;
    private Label lblHata;
    private FlowLayoutPanel flowButonlar;
    private Button btnKaydet;
    private Button btnVazgec;
}
