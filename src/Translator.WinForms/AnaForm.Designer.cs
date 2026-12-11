#nullable disable
namespace Translator.WinForms;

partial class AnaForm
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
        tlpAna = new TableLayoutPanel();
        tlpUst = new TableLayoutPanel();
        cmbKaynak = new ComboBox();
        btnTersle = new Button();
        cmbHedef = new ComboBox();
        btnAyarlar = new Button();
        tlpOrta = new TableLayoutPanel();
        tlpKaynak = new TableLayoutPanel();
        txtKaynak = new TextBox();
        lblSayac = new Label();
        flowKaynakButonlar = new FlowLayoutPanel();
        btnCevir = new Button();
        btnIptal = new Button();
        btnTemizle = new Button();
        tlpSonuc = new TableLayoutPanel();
        pnlHata = new TableLayoutPanel();
        lblHata = new Label();
        btnTekrarDene = new Button();
        txtSonuc = new TextBox();
        lblBilgi = new Label();
        flowSonucButonlar = new FlowLayoutPanel();
        btnKopyala = new Button();
        btnSesliOku = new Button();
        grpAlternatifler = new GroupBox();
        lstAlternatifler = new ListBox();
        grpGecmis = new GroupBox();
        tlpGecmis = new TableLayoutPanel();
        lvGecmis = new ListView();
        colTarih = new ColumnHeader();
        colDiller = new ColumnHeader();
        colMetin = new ColumnHeader();
        flowGecmisButonlar = new FlowLayoutPanel();
        btnGecmisSil = new Button();
        btnGecmisiTemizle = new Button();
        btnDisaAktar = new Button();
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        progressDurum = new ToolStripProgressBar();
        tlpAna.SuspendLayout();
        tlpUst.SuspendLayout();
        tlpOrta.SuspendLayout();
        tlpKaynak.SuspendLayout();
        flowKaynakButonlar.SuspendLayout();
        tlpSonuc.SuspendLayout();
        pnlHata.SuspendLayout();
        flowSonucButonlar.SuspendLayout();
        grpAlternatifler.SuspendLayout();
        grpGecmis.SuspendLayout();
        tlpGecmis.SuspendLayout();
        flowGecmisButonlar.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();
        //
        // tlpAna: üst (diller), orta (metinler), alt (geçmiş)
        //
        tlpAna.ColumnCount = 1;
        tlpAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpAna.Controls.Add(tlpUst, 0, 0);
        tlpAna.Controls.Add(tlpOrta, 0, 1);
        tlpAna.Controls.Add(grpGecmis, 0, 2);
        tlpAna.Dock = DockStyle.Fill;
        tlpAna.Name = "tlpAna";
        tlpAna.Padding = new Padding(10);
        tlpAna.RowCount = 3;
        tlpAna.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
        tlpAna.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
        //
        // tlpUst: [kaynak dil] [⇄] [hedef dil]
        //
        tlpUst.AutoSize = true;
        tlpUst.ColumnCount = 4;
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpUst.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpUst.Controls.Add(cmbKaynak, 0, 0);
        tlpUst.Controls.Add(btnTersle, 1, 0);
        tlpUst.Controls.Add(cmbHedef, 2, 0);
        tlpUst.Controls.Add(btnAyarlar, 3, 0);
        tlpUst.Dock = DockStyle.Fill;
        tlpUst.Name = "tlpUst";
        tlpUst.RowCount = 1;
        tlpUst.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        //
        // cmbKaynak
        //
        cmbKaynak.Dock = DockStyle.Fill;
        cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynak.Name = "cmbKaynak";
        cmbKaynak.TabIndex = 0;
        //
        // btnTersle
        //
        btnTersle.Anchor = AnchorStyles.None;
        btnTersle.Name = "btnTersle";
        btnTersle.Size = new Size(48, 32);
        btnTersle.TabIndex = 1;
        btnTersle.Text = "⇄";
        btnTersle.UseVisualStyleBackColor = true;
        //
        // cmbHedef
        //
        cmbHedef.Dock = DockStyle.Fill;
        cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedef.Name = "cmbHedef";
        cmbHedef.TabIndex = 2;
        //
        // btnAyarlar
        //
        btnAyarlar.Anchor = AnchorStyles.None;
        btnAyarlar.AutoSize = true;
        btnAyarlar.MinimumSize = new Size(110, 32);
        btnAyarlar.Name = "btnAyarlar";
        btnAyarlar.TabIndex = 15;
        btnAyarlar.Text = "⚙ Ayarlar";
        btnAyarlar.UseVisualStyleBackColor = true;
        //
        // tlpOrta: sol kaynak metin, sağ sonuç
        //
        tlpOrta.ColumnCount = 2;
        tlpOrta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpOrta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpOrta.Controls.Add(tlpKaynak, 0, 0);
        tlpOrta.Controls.Add(tlpSonuc, 1, 0);
        tlpOrta.Dock = DockStyle.Fill;
        tlpOrta.Name = "tlpOrta";
        tlpOrta.RowCount = 1;
        tlpOrta.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        //
        // tlpKaynak: metin kutusu, sayaç, butonlar
        //
        tlpKaynak.ColumnCount = 1;
        tlpKaynak.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpKaynak.Controls.Add(txtKaynak, 0, 0);
        tlpKaynak.Controls.Add(lblSayac, 0, 1);
        tlpKaynak.Controls.Add(flowKaynakButonlar, 0, 2);
        tlpKaynak.Dock = DockStyle.Fill;
        tlpKaynak.Name = "tlpKaynak";
        tlpKaynak.RowCount = 3;
        tlpKaynak.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpKaynak.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpKaynak.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        //
        // txtKaynak
        //
        txtKaynak.AcceptsReturn = true;
        txtKaynak.Dock = DockStyle.Fill;
        txtKaynak.Multiline = true;
        txtKaynak.Name = "txtKaynak";
        txtKaynak.ScrollBars = ScrollBars.Vertical;
        txtKaynak.TabIndex = 3;
        //
        // lblSayac
        //
        lblSayac.AutoSize = true;
        lblSayac.ForeColor = SystemColors.GrayText;
        lblSayac.Name = "lblSayac";
        lblSayac.Text = "0 karakter · 0 bayt";
        //
        // flowKaynakButonlar
        //
        flowKaynakButonlar.AutoSize = true;
        flowKaynakButonlar.Controls.Add(btnCevir);
        flowKaynakButonlar.Controls.Add(btnIptal);
        flowKaynakButonlar.Controls.Add(btnTemizle);
        flowKaynakButonlar.Dock = DockStyle.Fill;
        flowKaynakButonlar.Name = "flowKaynakButonlar";
        //
        // btnCevir
        //
        btnCevir.AutoSize = true;
        btnCevir.MinimumSize = new Size(110, 34);
        btnCevir.Name = "btnCevir";
        btnCevir.TabIndex = 4;
        btnCevir.Text = "Çevir";
        btnCevir.UseVisualStyleBackColor = true;
        //
        // btnIptal
        //
        btnIptal.AutoSize = true;
        btnIptal.Enabled = false;
        btnIptal.MinimumSize = new Size(90, 34);
        btnIptal.Name = "btnIptal";
        btnIptal.TabIndex = 5;
        btnIptal.Text = "İptal";
        btnIptal.UseVisualStyleBackColor = true;
        //
        // btnTemizle
        //
        btnTemizle.AutoSize = true;
        btnTemizle.MinimumSize = new Size(90, 34);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.TabIndex = 6;
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        //
        // tlpSonuc: hata şeridi, sonuç kutusu, bilgi, butonlar, diğer çeviriler
        //
        tlpSonuc.ColumnCount = 1;
        tlpSonuc.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSonuc.Controls.Add(pnlHata, 0, 0);
        tlpSonuc.Controls.Add(txtSonuc, 0, 1);
        tlpSonuc.Controls.Add(lblBilgi, 0, 2);
        tlpSonuc.Controls.Add(flowSonucButonlar, 0, 3);
        tlpSonuc.Controls.Add(grpAlternatifler, 0, 4);
        tlpSonuc.Dock = DockStyle.Fill;
        tlpSonuc.Name = "tlpSonuc";
        tlpSonuc.RowCount = 5;
        tlpSonuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSonuc.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
        tlpSonuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSonuc.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tlpSonuc.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
        //
        // pnlHata: kırmızı hata mesajı + "Tekrar dene" (hata yokken gizli)
        //
        pnlHata.AutoSize = true;
        pnlHata.ColumnCount = 2;
        pnlHata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlHata.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlHata.Controls.Add(lblHata, 0, 0);
        pnlHata.Controls.Add(btnTekrarDene, 1, 0);
        pnlHata.Dock = DockStyle.Fill;
        pnlHata.Name = "pnlHata";
        pnlHata.RowCount = 1;
        pnlHata.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pnlHata.Visible = false;
        //
        // lblHata
        //
        lblHata.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblHata.AutoSize = true;
        lblHata.ForeColor = Color.Firebrick;
        lblHata.Name = "lblHata";
        //
        // btnTekrarDene
        //
        btnTekrarDene.AutoSize = true;
        btnTekrarDene.Name = "btnTekrarDene";
        btnTekrarDene.Text = "Tekrar dene";
        btnTekrarDene.UseVisualStyleBackColor = true;
        //
        // txtSonuc
        //
        txtSonuc.Dock = DockStyle.Fill;
        txtSonuc.Multiline = true;
        txtSonuc.Name = "txtSonuc";
        txtSonuc.ReadOnly = true;
        txtSonuc.ScrollBars = ScrollBars.Vertical;
        txtSonuc.TabIndex = 7;
        //
        // lblBilgi
        //
        lblBilgi.AutoSize = true;
        lblBilgi.ForeColor = SystemColors.GrayText;
        lblBilgi.Name = "lblBilgi";
        //
        // flowSonucButonlar
        //
        flowSonucButonlar.AutoSize = true;
        flowSonucButonlar.Controls.Add(btnKopyala);
        flowSonucButonlar.Controls.Add(btnSesliOku);
        flowSonucButonlar.Dock = DockStyle.Fill;
        flowSonucButonlar.Name = "flowSonucButonlar";
        //
        // btnKopyala
        //
        btnKopyala.AutoSize = true;
        btnKopyala.MinimumSize = new Size(100, 34);
        btnKopyala.Name = "btnKopyala";
        btnKopyala.TabIndex = 8;
        btnKopyala.Text = "Kopyala";
        btnKopyala.UseVisualStyleBackColor = true;
        //
        // btnSesliOku
        //
        btnSesliOku.AutoSize = true;
        btnSesliOku.MinimumSize = new Size(140, 34);
        btnSesliOku.Name = "btnSesliOku";
        btnSesliOku.TabIndex = 9;
        btnSesliOku.Text = "🔊 Sesli Oku";
        btnSesliOku.UseVisualStyleBackColor = true;
        //
        // grpAlternatifler
        //
        grpAlternatifler.Controls.Add(lstAlternatifler);
        grpAlternatifler.Dock = DockStyle.Fill;
        grpAlternatifler.Name = "grpAlternatifler";
        grpAlternatifler.Padding = new Padding(8, 4, 8, 8);
        grpAlternatifler.TabStop = false;
        grpAlternatifler.Text = "Diğer çeviriler (çift tıklayınca sonuca alınır)";
        //
        // lstAlternatifler
        //
        lstAlternatifler.Dock = DockStyle.Fill;
        lstAlternatifler.FormattingEnabled = true;
        lstAlternatifler.HorizontalScrollbar = true;
        lstAlternatifler.Name = "lstAlternatifler";
        lstAlternatifler.TabIndex = 10;
        //
        // grpGecmis
        //
        grpGecmis.Controls.Add(tlpGecmis);
        grpGecmis.Dock = DockStyle.Fill;
        grpGecmis.Name = "grpGecmis";
        grpGecmis.Padding = new Padding(8, 4, 8, 8);
        grpGecmis.TabStop = false;
        grpGecmis.Text = "Geçmiş (çift tıklayınca internetsiz geri yüklenir)";
        //
        // tlpGecmis: liste + butonlar
        //
        tlpGecmis.ColumnCount = 1;
        tlpGecmis.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpGecmis.Controls.Add(lvGecmis, 0, 0);
        tlpGecmis.Controls.Add(flowGecmisButonlar, 0, 1);
        tlpGecmis.Dock = DockStyle.Fill;
        tlpGecmis.Name = "tlpGecmis";
        tlpGecmis.RowCount = 2;
        tlpGecmis.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpGecmis.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        //
        // lvGecmis
        //
        lvGecmis.Columns.AddRange(new ColumnHeader[] { colTarih, colDiller, colMetin });
        lvGecmis.Dock = DockStyle.Fill;
        lvGecmis.FullRowSelect = true;
        lvGecmis.HideSelection = false;
        lvGecmis.MultiSelect = false;
        lvGecmis.Name = "lvGecmis";
        lvGecmis.TabIndex = 11;
        lvGecmis.UseCompatibleStateImageBehavior = false;
        lvGecmis.View = View.Details;
        //
        // sütunlar
        //
        colTarih.Text = "Tarih";
        colTarih.Width = 140;
        colDiller.Text = "Diller";
        colDiller.Width = 110;
        colMetin.Text = "Metin";
        colMetin.Width = 500;
        //
        // flowGecmisButonlar
        //
        flowGecmisButonlar.AutoSize = true;
        flowGecmisButonlar.Controls.Add(btnGecmisSil);
        flowGecmisButonlar.Controls.Add(btnGecmisiTemizle);
        flowGecmisButonlar.Controls.Add(btnDisaAktar);
        flowGecmisButonlar.Dock = DockStyle.Fill;
        flowGecmisButonlar.Name = "flowGecmisButonlar";
        //
        // btnGecmisSil
        //
        btnGecmisSil.AutoSize = true;
        btnGecmisSil.MinimumSize = new Size(120, 34);
        btnGecmisSil.Name = "btnGecmisSil";
        btnGecmisSil.TabIndex = 12;
        btnGecmisSil.Text = "Seçiliyi sil";
        btnGecmisSil.UseVisualStyleBackColor = true;
        //
        // btnGecmisiTemizle
        //
        btnGecmisiTemizle.AutoSize = true;
        btnGecmisiTemizle.MinimumSize = new Size(140, 34);
        btnGecmisiTemizle.Name = "btnGecmisiTemizle";
        btnGecmisiTemizle.TabIndex = 13;
        btnGecmisiTemizle.Text = "Geçmişi temizle";
        btnGecmisiTemizle.UseVisualStyleBackColor = true;
        //
        // btnDisaAktar
        //
        btnDisaAktar.AutoSize = true;
        btnDisaAktar.MinimumSize = new Size(120, 34);
        btnDisaAktar.Name = "btnDisaAktar";
        btnDisaAktar.TabIndex = 14;
        btnDisaAktar.Text = "Dışa aktar...";
        btnDisaAktar.UseVisualStyleBackColor = true;
        //
        // statusStrip1
        //
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum, progressDurum });
        statusStrip1.Name = "statusStrip1";
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // progressDurum
        //
        progressDurum.MarqueeAnimationSpeed = 30;
        progressDurum.Name = "progressDurum";
        progressDurum.Size = new Size(180, 16);
        progressDurum.Visible = false;
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(8F, 20F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 690);
        Controls.Add(tlpAna);
        Controls.Add(statusStrip1);
        Font = new Font("Segoe UI", 10F);
        KeyPreview = true;
        MinimumSize = new Size(900, 600);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 Çeviri";
        tlpAna.ResumeLayout(false);
        tlpAna.PerformLayout();
        tlpUst.ResumeLayout(false);
        tlpOrta.ResumeLayout(false);
        tlpKaynak.ResumeLayout(false);
        tlpKaynak.PerformLayout();
        flowKaynakButonlar.ResumeLayout(false);
        flowKaynakButonlar.PerformLayout();
        tlpSonuc.ResumeLayout(false);
        tlpSonuc.PerformLayout();
        pnlHata.ResumeLayout(false);
        pnlHata.PerformLayout();
        flowSonucButonlar.ResumeLayout(false);
        flowSonucButonlar.PerformLayout();
        grpAlternatifler.ResumeLayout(false);
        grpGecmis.ResumeLayout(false);
        tlpGecmis.ResumeLayout(false);
        tlpGecmis.PerformLayout();
        flowGecmisButonlar.ResumeLayout(false);
        flowGecmisButonlar.PerformLayout();
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private TableLayoutPanel tlpAna;
    private TableLayoutPanel tlpUst;
    private ComboBox cmbKaynak;
    private Button btnTersle;
    private ComboBox cmbHedef;
    private Button btnAyarlar;
    private TableLayoutPanel tlpOrta;
    private TableLayoutPanel tlpKaynak;
    private TextBox txtKaynak;
    private Label lblSayac;
    private FlowLayoutPanel flowKaynakButonlar;
    private Button btnCevir;
    private Button btnIptal;
    private Button btnTemizle;
    private TableLayoutPanel tlpSonuc;
    private TableLayoutPanel pnlHata;
    private Label lblHata;
    private Button btnTekrarDene;
    private TextBox txtSonuc;
    private Label lblBilgi;
    private FlowLayoutPanel flowSonucButonlar;
    private Button btnKopyala;
    private Button btnSesliOku;
    private GroupBox grpAlternatifler;
    private ListBox lstAlternatifler;
    private GroupBox grpGecmis;
    private TableLayoutPanel tlpGecmis;
    private ListView lvGecmis;
    private ColumnHeader colTarih;
    private ColumnHeader colDiller;
    private ColumnHeader colMetin;
    private FlowLayoutPanel flowGecmisButonlar;
    private Button btnGecmisSil;
    private Button btnGecmisiTemizle;
    private Button btnDisaAktar;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel lblDurum;
    private ToolStripProgressBar progressDurum;
}
