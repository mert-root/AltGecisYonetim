using System.Drawing;
using System.Windows.Forms;

namespace AltGecisYonetim
{
    partial class Form1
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
            pnlSolMenu = new Panel();
            pnlLogoVurgu = new Panel();
            lblUstBaslik = new Label();
            lblAltBaslik = new Label();
            pnlKpiTehlike = new Panel();
            lblKpiTehlikeBaslik = new Label();
            lblKpiTehlike = new Label();
            pnlKpiDikkat = new Panel();
            lblKpiDikkatBaslik = new Label();
            lblKpiDikkat = new Label();
            pnlKpiGuvenli = new Panel();
            lblKpiGuvenliBaslik = new Label();
            lblKpiGuvenli = new Label();
            grpOlcum = new GroupBox();
            lblGecit = new Label();
            cmbAltGecit = new ComboBox();
            lblBolgeKodu = new Label();
            txtBolgeKodu = new TextBox();
            lblTrafik = new Label();
            cmbTrafik = new ComboBox();
            lblSuSeviyesi = new Label();
            txtSuSeviye = new TextBox();
            lblYagis = new Label();
            txtYagis = new TextBox();
            lblSuBarBaslik = new Label();
            lblSuOran = new Label();
            pnlSuBarArka = new Panel();
            pnlSuBarDolgu = new Panel();
            btnAnalizEt = new Button();
            btnSensorOku = new Button();
            lblKuralNotu = new Label();
            grpDurum = new GroupBox();
            lblSeciliBaslik = new Label();
            lblSeciliGecit = new Label();
            lblRiskBaslik = new Label();
            pnlRiskRozet = new Panel();
            lblRiskDurumu = new Label();
            lblYolBaslik = new Label();
            lblYolDurumu = new Label();
            lblEkipBaslik = new Label();
            lblEkipDurumu = new Label();
            lblUyariBaslik = new Label();
            chkTabela = new CheckBox();
            chkSiren = new CheckBox();
            lblOneriBaslik = new Label();
            lblOneri = new Label();
            btnYoluKapat = new Button();
            btnYoluAc = new Button();
            btnEkipGonder = new Button();
            grpGecitListesi = new GroupBox();
            dgvGecitler = new DataGridView();
            grpKayitlar = new GroupBox();
            lstKayitlar = new ListBox();
            pnlSolMenu.SuspendLayout();
            pnlKpiTehlike.SuspendLayout();
            pnlKpiDikkat.SuspendLayout();
            pnlKpiGuvenli.SuspendLayout();
            grpOlcum.SuspendLayout();
            pnlSuBarArka.SuspendLayout();
            grpDurum.SuspendLayout();
            pnlRiskRozet.SuspendLayout();
            grpGecitListesi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvGecitler).BeginInit();
            grpKayitlar.SuspendLayout();
            SuspendLayout();
            // 
            // pnlSolMenu
            // 
            pnlSolMenu.Controls.Add(pnlLogoVurgu);
            pnlSolMenu.Controls.Add(lblUstBaslik);
            pnlSolMenu.Controls.Add(lblAltBaslik);
            pnlSolMenu.Controls.Add(pnlKpiTehlike);
            pnlSolMenu.Controls.Add(pnlKpiDikkat);
            pnlSolMenu.Controls.Add(pnlKpiGuvenli);
            pnlSolMenu.Controls.Add(grpOlcum);
            pnlSolMenu.Dock = DockStyle.Left;
            pnlSolMenu.Location = new Point(0, 0);
            pnlSolMenu.Name = "pnlSolMenu";
            pnlSolMenu.Size = new Size(324, 690);
            pnlSolMenu.TabIndex = 0;
            // 
            // pnlLogoVurgu
            // 
            pnlLogoVurgu.Location = new Point(16, 16);
            pnlLogoVurgu.Name = "pnlLogoVurgu";
            pnlLogoVurgu.Size = new Size(4, 48);
            pnlLogoVurgu.TabIndex = 0;
            // 
            // lblUstBaslik
            // 
            lblUstBaslik.AutoSize = true;
            lblUstBaslik.Location = new Point(28, 12);
            lblUstBaslik.Name = "lblUstBaslik";
            lblUstBaslik.Size = new Size(97, 17);
            lblUstBaslik.TabIndex = 1;
            lblUstBaslik.Text = "Alt Geçit İzleme";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Location = new Point(30, 44);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(113, 17);
            lblAltBaslik.TabIndex = 2;
            lblAltBaslik.Text = "Genel Takip Paneli";
            // 
            // pnlKpiTehlike
            // 
            pnlKpiTehlike.Controls.Add(lblKpiTehlikeBaslik);
            pnlKpiTehlike.Controls.Add(lblKpiTehlike);
            pnlKpiTehlike.Location = new Point(16, 80);
            pnlKpiTehlike.Name = "pnlKpiTehlike";
            pnlKpiTehlike.Size = new Size(92, 68);
            pnlKpiTehlike.TabIndex = 3;
            // 
            // lblKpiTehlikeBaslik
            // 
            lblKpiTehlikeBaslik.AutoSize = true;
            lblKpiTehlikeBaslik.Location = new Point(10, 9);
            lblKpiTehlikeBaslik.Name = "lblKpiTehlikeBaslik";
            lblKpiTehlikeBaslik.Size = new Size(47, 17);
            lblKpiTehlikeBaslik.TabIndex = 0;
            lblKpiTehlikeBaslik.Text = "Tehlike";
            // 
            // lblKpiTehlike
            // 
            lblKpiTehlike.Location = new Point(10, 26);
            lblKpiTehlike.Name = "lblKpiTehlike";
            lblKpiTehlike.Size = new Size(72, 36);
            lblKpiTehlike.TabIndex = 1;
            lblKpiTehlike.Text = "0";
            lblKpiTehlike.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlKpiDikkat
            // 
            pnlKpiDikkat.Controls.Add(lblKpiDikkatBaslik);
            pnlKpiDikkat.Controls.Add(lblKpiDikkat);
            pnlKpiDikkat.Location = new Point(116, 80);
            pnlKpiDikkat.Name = "pnlKpiDikkat";
            pnlKpiDikkat.Size = new Size(92, 68);
            pnlKpiDikkat.TabIndex = 4;
            // 
            // lblKpiDikkatBaslik
            // 
            lblKpiDikkatBaslik.AutoSize = true;
            lblKpiDikkatBaslik.Location = new Point(10, 9);
            lblKpiDikkatBaslik.Name = "lblKpiDikkatBaslik";
            lblKpiDikkatBaslik.Size = new Size(43, 17);
            lblKpiDikkatBaslik.TabIndex = 0;
            lblKpiDikkatBaslik.Text = "Dikkat";
            // 
            // lblKpiDikkat
            // 
            lblKpiDikkat.Location = new Point(10, 26);
            lblKpiDikkat.Name = "lblKpiDikkat";
            lblKpiDikkat.Size = new Size(72, 36);
            lblKpiDikkat.TabIndex = 1;
            lblKpiDikkat.Text = "0";
            lblKpiDikkat.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlKpiGuvenli
            // 
            pnlKpiGuvenli.Controls.Add(lblKpiGuvenliBaslik);
            pnlKpiGuvenli.Controls.Add(lblKpiGuvenli);
            pnlKpiGuvenli.Location = new Point(216, 80);
            pnlKpiGuvenli.Name = "pnlKpiGuvenli";
            pnlKpiGuvenli.Size = new Size(92, 68);
            pnlKpiGuvenli.TabIndex = 5;
            // 
            // lblKpiGuvenliBaslik
            // 
            lblKpiGuvenliBaslik.AutoSize = true;
            lblKpiGuvenliBaslik.Location = new Point(10, 9);
            lblKpiGuvenliBaslik.Name = "lblKpiGuvenliBaslik";
            lblKpiGuvenliBaslik.Size = new Size(50, 17);
            lblKpiGuvenliBaslik.TabIndex = 0;
            lblKpiGuvenliBaslik.Text = "Güvenli";
            // 
            // lblKpiGuvenli
            // 
            lblKpiGuvenli.Location = new Point(10, 26);
            lblKpiGuvenli.Name = "lblKpiGuvenli";
            lblKpiGuvenli.Size = new Size(72, 36);
            lblKpiGuvenli.TabIndex = 1;
            lblKpiGuvenli.Text = "0";
            lblKpiGuvenli.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // grpOlcum
            // 
            grpOlcum.Controls.Add(lblGecit);
            grpOlcum.Controls.Add(cmbAltGecit);
            grpOlcum.Controls.Add(lblBolgeKodu);
            grpOlcum.Controls.Add(txtBolgeKodu);
            grpOlcum.Controls.Add(lblTrafik);
            grpOlcum.Controls.Add(cmbTrafik);
            grpOlcum.Controls.Add(lblSuSeviyesi);
            grpOlcum.Controls.Add(txtSuSeviye);
            grpOlcum.Controls.Add(lblYagis);
            grpOlcum.Controls.Add(txtYagis);
            grpOlcum.Controls.Add(lblSuBarBaslik);
            grpOlcum.Controls.Add(lblSuOran);
            grpOlcum.Controls.Add(pnlSuBarArka);
            grpOlcum.Controls.Add(btnAnalizEt);
            grpOlcum.Controls.Add(btnSensorOku);
            grpOlcum.Controls.Add(lblKuralNotu);
            grpOlcum.Location = new Point(16, 162);
            grpOlcum.Name = "grpOlcum";
            grpOlcum.Size = new Size(292, 512);
            grpOlcum.TabIndex = 1;
            grpOlcum.TabStop = false;
            grpOlcum.Text = "Sensör Ölçüm Girişi";
            // 
            // lblGecit
            // 
            lblGecit.AutoSize = true;
            lblGecit.Location = new Point(14, 30);
            lblGecit.Name = "lblGecit";
            lblGecit.Size = new Size(56, 17);
            lblGecit.TabIndex = 0;
            lblGecit.Text = "Alt Geçit";
            // 
            // cmbAltGecit
            // 
            cmbAltGecit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAltGecit.FormattingEnabled = true;
            cmbAltGecit.Location = new Point(14, 52);
            cmbAltGecit.Name = "cmbAltGecit";
            cmbAltGecit.Size = new Size(264, 25);
            cmbAltGecit.TabIndex = 1;
            cmbAltGecit.SelectedIndexChanged += cmbAltGecit_SelectedIndexChanged;
            // 
            // lblBolgeKodu
            // 
            lblBolgeKodu.AutoSize = true;
            lblBolgeKodu.Location = new Point(14, 92);
            lblBolgeKodu.Name = "lblBolgeKodu";
            lblBolgeKodu.Size = new Size(101, 17);
            lblBolgeKodu.TabIndex = 2;
            lblBolgeKodu.Text = "Hat Kodu değiştirme";
            // 
            // txtBolgeKodu
            // 
            txtBolgeKodu.Location = new Point(14, 114);
            txtBolgeKodu.Name = "txtBolgeKodu";
            txtBolgeKodu.Size = new Size(126, 24);
            txtBolgeKodu.TabIndex = 3;
            txtBolgeKodu.TextChanged += GirisAlani_Degisti;
            // 
            // lblTrafik
            // 
            lblTrafik.AutoSize = true;
            lblTrafik.Location = new Point(152, 92);
            lblTrafik.Name = "lblTrafik";
            lblTrafik.Size = new Size(104, 17);
            lblTrafik.TabIndex = 4;
            lblTrafik.Text = "Trafik yoğunluğu";
            // 
            // cmbTrafik
            // 
            cmbTrafik.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTrafik.FormattingEnabled = true;
            cmbTrafik.Location = new Point(152, 114);
            cmbTrafik.Name = "cmbTrafik";
            cmbTrafik.Size = new Size(126, 25);
            cmbTrafik.TabIndex = 5;
            cmbTrafik.SelectedIndexChanged += GirisAlani_Degisti;
            // 
            // lblSuSeviyesi
            // 
            lblSuSeviyesi.AutoSize = true;
            lblSuSeviyesi.Location = new Point(14, 154);
            lblSuSeviyesi.Name = "lblSuSeviyesi";
            lblSuSeviyesi.Size = new Size(100, 17);
            lblSuSeviyesi.TabIndex = 6;
            lblSuSeviyesi.Text = "Su Seviyesi (cm)";
            // 
            // txtSuSeviye
            // 
            txtSuSeviye.Location = new Point(14, 176);
            txtSuSeviye.Name = "txtSuSeviye";
            txtSuSeviye.Size = new Size(126, 24);
            txtSuSeviye.TabIndex = 7;
            txtSuSeviye.TextChanged += GirisAlani_Degisti;
            // 
            // lblYagis
            // 
            lblYagis.AutoSize = true;
            lblYagis.Location = new Point(152, 154);
            lblYagis.Name = "lblYagis";
            lblYagis.Size = new Size(101, 17);
            lblYagis.TabIndex = 8;
            lblYagis.Text = "Yağış (mm/saat)";
            // 
            // txtYagis
            // 
            txtYagis.Location = new Point(152, 176);
            txtYagis.Name = "txtYagis";
            txtYagis.Size = new Size(126, 24);
            txtYagis.TabIndex = 9;
            txtYagis.TextChanged += GirisAlani_Degisti;
            // 
            // lblSuBarBaslik
            // 
            lblSuBarBaslik.AutoSize = true;
            lblSuBarBaslik.Location = new Point(14, 222);
            lblSuBarBaslik.Name = "lblSuBarBaslik";
            lblSuBarBaslik.Size = new Size(109, 17);
            lblSuBarBaslik.TabIndex = 10;
            lblSuBarBaslik.Text = "Su doluluğu";
            // 
            // lblSuOran
            // 
            lblSuOran.Location = new Point(168, 222);
            lblSuOran.Name = "lblSuOran";
            lblSuOran.Size = new Size(110, 20);
            lblSuOran.TabIndex = 11;
            lblSuOran.Text = "0 / 200 cm";
            lblSuOran.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlSuBarArka
            // 
            pnlSuBarArka.Controls.Add(pnlSuBarDolgu);
            pnlSuBarArka.Location = new Point(14, 246);
            pnlSuBarArka.Name = "pnlSuBarArka";
            pnlSuBarArka.Size = new Size(264, 14);
            pnlSuBarArka.TabIndex = 12;
            // 
            // pnlSuBarDolgu
            // 
            pnlSuBarDolgu.Location = new Point(0, 0);
            pnlSuBarDolgu.Name = "pnlSuBarDolgu";
            pnlSuBarDolgu.Size = new Size(10, 14);
            pnlSuBarDolgu.TabIndex = 0;
            // 
            // btnAnalizEt
            // 
            btnAnalizEt.Location = new Point(14, 280);
            btnAnalizEt.Name = "btnAnalizEt";
            btnAnalizEt.Size = new Size(264, 36);
            btnAnalizEt.TabIndex = 13;
            btnAnalizEt.Text = "Analiz Et";
            btnAnalizEt.UseVisualStyleBackColor = true;
            btnAnalizEt.Click += btnAnalizEt_Click;
            // 
            // btnSensorOku
            // 
            btnSensorOku.Location = new Point(14, 326);
            btnSensorOku.Name = "btnSensorOku";
            btnSensorOku.Size = new Size(264, 34);
            btnSensorOku.TabIndex = 14;
            btnSensorOku.Text = "Sensör Oku (Rastgele Değer yapar)";
            btnSensorOku.UseVisualStyleBackColor = true;
            btnSensorOku.Click += btnSensorOku_Click;
            // 
            // lblKuralNotu
            // 
            lblKuralNotu.Location = new Point(14, 380);
            lblKuralNotu.Name = "lblKuralNotu";
            lblKuralNotu.Size = new Size(264, 84);
            lblKuralNotu.TabIndex = 15;
            lblKuralNotu.Text = "Lütfen veri değerlerini girerken dikkatli olunuz. 15 cm veya 30 mm/saat üzeri Dikkat, 30 cm ve üzeri Tehlike seviyesidir. Ondalık sayılarda virgül (örn. 12,5) kullanınız.";
            // 
            // grpDurum
            // 
            grpDurum.Controls.Add(lblSeciliBaslik);
            grpDurum.Controls.Add(lblSeciliGecit);
            grpDurum.Controls.Add(lblRiskBaslik);
            grpDurum.Controls.Add(pnlRiskRozet);
            grpDurum.Controls.Add(lblYolBaslik);
            grpDurum.Controls.Add(lblYolDurumu);
            grpDurum.Controls.Add(lblEkipBaslik);
            grpDurum.Controls.Add(lblEkipDurumu);
            grpDurum.Controls.Add(lblUyariBaslik);
            grpDurum.Controls.Add(chkTabela);
            grpDurum.Controls.Add(chkSiren);
            grpDurum.Controls.Add(lblOneriBaslik);
            grpDurum.Controls.Add(lblOneri);
            grpDurum.Controls.Add(btnYoluKapat);
            grpDurum.Controls.Add(btnYoluAc);
            grpDurum.Controls.Add(btnEkipGonder);
            grpDurum.Location = new Point(338, 14);
            grpDurum.Name = "grpDurum";
            grpDurum.Size = new Size(788, 224);
            grpDurum.TabIndex = 2;
            grpDurum.TabStop = false;
            grpDurum.Text = "Müdahale";
            // 
            // lblSeciliBaslik
            // 
            lblSeciliBaslik.AutoSize = true;
            lblSeciliBaslik.Location = new Point(16, 28);
            lblSeciliBaslik.Name = "lblSeciliBaslik";
            lblSeciliBaslik.Size = new Size(89, 17);
            lblSeciliBaslik.TabIndex = 0;
            lblSeciliBaslik.Text = "Seçili Alt Geçit";
            // 
            // lblSeciliGecit
            // 
            lblSeciliGecit.Location = new Point(16, 48);
            lblSeciliGecit.Name = "lblSeciliGecit";
            lblSeciliGecit.Size = new Size(450, 28);
            lblSeciliGecit.TabIndex = 1;
            lblSeciliGecit.Text = "-";
            // 
            // lblRiskBaslik
            // 
            lblRiskBaslik.AutoSize = true;
            lblRiskBaslik.Location = new Point(494, 41);
            lblRiskBaslik.Name = "lblRiskBaslik";
            lblRiskBaslik.Size = new Size(81, 17);
            lblRiskBaslik.TabIndex = 2;
            lblRiskBaslik.Text = "Risk Durumu";
            // 
            // pnlRiskRozet
            // 
            pnlRiskRozet.Controls.Add(lblRiskDurumu);
            pnlRiskRozet.Location = new Point(582, 28);
            pnlRiskRozet.Name = "pnlRiskRozet";
            pnlRiskRozet.Size = new Size(190, 44);
            pnlRiskRozet.TabIndex = 3;
            // 
            // lblRiskDurumu
            // 
            lblRiskDurumu.Dock = DockStyle.Fill;
            lblRiskDurumu.Location = new Point(0, 0);
            lblRiskDurumu.Name = "lblRiskDurumu";
            lblRiskDurumu.Size = new Size(190, 44);
            lblRiskDurumu.TabIndex = 0;
            lblRiskDurumu.Text = "-";
            lblRiskDurumu.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblYolBaslik
            // 
            lblYolBaslik.AutoSize = true;
            lblYolBaslik.Location = new Point(16, 88);
            lblYolBaslik.Name = "lblYolBaslik";
            lblYolBaslik.Size = new Size(75, 17);
            lblYolBaslik.TabIndex = 4;
            lblYolBaslik.Text = "Yol Durumu";
            // 
            // lblYolDurumu
            // 
            lblYolDurumu.Location = new Point(16, 110);
            lblYolDurumu.Name = "lblYolDurumu";
            lblYolDurumu.Size = new Size(140, 22);
            lblYolDurumu.TabIndex = 5;
            lblYolDurumu.Text = "-";
            // 
            // lblEkipBaslik
            // 
            lblEkipBaslik.AutoSize = true;
            lblEkipBaslik.Location = new Point(176, 88);
            lblEkipBaslik.Name = "lblEkipBaslik";
            lblEkipBaslik.Size = new Size(97, 17);
            lblEkipBaslik.TabIndex = 6;
            lblEkipBaslik.Text = "Müdahale Ekibi";
            // 
            // lblEkipDurumu
            // 
            lblEkipDurumu.Location = new Point(176, 110);
            lblEkipDurumu.Name = "lblEkipDurumu";
            lblEkipDurumu.Size = new Size(150, 22);
            lblEkipDurumu.TabIndex = 7;
            lblEkipDurumu.Text = "-";
            // 
            // lblUyariBaslik
            // 
            lblUyariBaslik.AutoSize = true;
            lblUyariBaslik.Location = new Point(346, 88);
            lblUyariBaslik.Name = "lblUyariBaslik";
            lblUyariBaslik.Size = new Size(98, 17);
            lblUyariBaslik.TabIndex = 8;
            lblUyariBaslik.Text = "Uyarı Sistemleri";
            // 
            // chkTabela
            // 
            chkTabela.AutoSize = true;
            chkTabela.Location = new Point(346, 110);
            chkTabela.Name = "chkTabela";
            chkTabela.Size = new Size(108, 21);
            chkTabela.TabIndex = 11;
            chkTabela.Text = "Uyarı Tabelası";
            chkTabela.UseVisualStyleBackColor = true;
            chkTabela.CheckedChanged += UyariCheckBox_CheckedChanged;
            // 
            // chkSiren
            // 
            chkSiren.AutoSize = true;
            chkSiren.Location = new Point(482, 110);
            chkSiren.Name = "chkSiren";
            chkSiren.Size = new Size(56, 21);
            chkSiren.TabIndex = 12;
            chkSiren.Text = "Siren";
            chkSiren.UseVisualStyleBackColor = true;
            chkSiren.CheckedChanged += UyariCheckBox_CheckedChanged;
            // 
            // lblOneriBaslik
            // 
            lblOneriBaslik.AutoSize = true;
            lblOneriBaslik.Location = new Point(16, 148);
            lblOneriBaslik.Name = "lblOneriBaslik";
            lblOneriBaslik.Size = new Size(91, 17);
            lblOneriBaslik.TabIndex = 13;
            lblOneriBaslik.Text = "Önerilen İşlem";
            // 
            // lblOneri
            // 
            lblOneri.Location = new Point(16, 170);
            lblOneri.Name = "lblOneri";
            lblOneri.Size = new Size(436, 42);
            lblOneri.TabIndex = 14;
            lblOneri.Text = "-";
            // 
            // btnYoluKapat
            // 
            btnYoluKapat.Location = new Point(468, 170);
            btnYoluKapat.Name = "btnYoluKapat";
            btnYoluKapat.Size = new Size(146, 36);
            btnYoluKapat.TabIndex = 13;
            btnYoluKapat.Text = "Yolu Kapat";
            btnYoluKapat.UseVisualStyleBackColor = true;
            btnYoluKapat.Click += btnYoluKapat_Click;
            // 
            // btnYoluAc
            // 
            btnYoluAc.Location = new Point(468, 170);
            btnYoluAc.Name = "btnYoluAc";
            btnYoluAc.Size = new Size(146, 36);
            btnYoluAc.TabIndex = 14;
            btnYoluAc.Text = "Yolu Aç";
            btnYoluAc.UseVisualStyleBackColor = true;
            btnYoluAc.Click += btnYoluAc_Click;
            // 
            // btnEkipGonder
            // 
            btnEkipGonder.Location = new Point(626, 170);
            btnEkipGonder.Name = "btnEkipGonder";
            btnEkipGonder.Size = new Size(146, 36);
            btnEkipGonder.TabIndex = 15;
            btnEkipGonder.Text = "Ekip Gönder";
            btnEkipGonder.UseVisualStyleBackColor = true;
            btnEkipGonder.Click += btnEkipGonder_Click;
            // 
            // grpGecitListesi
            // 
            grpGecitListesi.Controls.Add(dgvGecitler);
            grpGecitListesi.Location = new Point(338, 250);
            grpGecitListesi.Name = "grpGecitListesi";
            grpGecitListesi.Size = new Size(788, 250);
            grpGecitListesi.TabIndex = 3;
            grpGecitListesi.TabStop = false;
            grpGecitListesi.Text = "Geçit Listesi";
            // 
            // dgvGecitler
            // 
            dgvGecitler.AllowUserToAddRows = false;
            dgvGecitler.AllowUserToDeleteRows = false;
            dgvGecitler.AllowUserToResizeRows = false;
            dgvGecitler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGecitler.ColumnHeadersHeight = 34;
            dgvGecitler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvGecitler.Location = new Point(14, 28);
            dgvGecitler.MultiSelect = false;
            dgvGecitler.Name = "dgvGecitler";
            dgvGecitler.ReadOnly = true;
            dgvGecitler.RowHeadersVisible = false;
            dgvGecitler.RowTemplate.Height = 34;
            dgvGecitler.ScrollBars = ScrollBars.None;
            dgvGecitler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGecitler.Size = new Size(760, 208);
            dgvGecitler.TabIndex = 16;
            dgvGecitler.CellClick += dgvGecitler_CellClick;
            // 
            // grpKayitlar
            // 
            grpKayitlar.Controls.Add(lstKayitlar);
            grpKayitlar.Location = new Point(338, 512);
            grpKayitlar.Name = "grpKayitlar";
            grpKayitlar.Size = new Size(788, 162);
            grpKayitlar.TabIndex = 4;
            grpKayitlar.TabStop = false;
            grpKayitlar.Text = "İşlem Kayıtları";
            // 
            // lstKayitlar
            // 
            lstKayitlar.FormattingEnabled = true;
            lstKayitlar.Location = new Point(14, 28);
            lstKayitlar.Name = "lstKayitlar";
            lstKayitlar.Size = new Size(760, 106);
            lstKayitlar.TabIndex = 17;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1140, 690);
            Controls.Add(grpKayitlar);
            Controls.Add(grpGecitListesi);
            Controls.Add(grpDurum);
            Controls.Add(pnlSolMenu);
            Font = new Font("Segoe UI", 9.5F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Akıllı Geçit v1.0";
            Load += Form1_Load;
            pnlSolMenu.ResumeLayout(false);
            pnlSolMenu.PerformLayout();
            pnlKpiTehlike.ResumeLayout(false);
            pnlKpiTehlike.PerformLayout();
            pnlKpiDikkat.ResumeLayout(false);
            pnlKpiDikkat.PerformLayout();
            pnlKpiGuvenli.ResumeLayout(false);
            pnlKpiGuvenli.PerformLayout();
            grpOlcum.ResumeLayout(false);
            grpOlcum.PerformLayout();
            pnlSuBarArka.ResumeLayout(false);
            grpDurum.ResumeLayout(false);
            grpDurum.PerformLayout();
            pnlRiskRozet.ResumeLayout(false);
            grpGecitListesi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvGecitler).EndInit();
            grpKayitlar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlSolMenu;
        private Panel pnlLogoVurgu;
        private Label lblAltBaslik;
        private Panel pnlKpiTehlike;
        private Label lblKpiTehlikeBaslik;
        private Label lblKpiTehlike;
        private Panel pnlKpiDikkat;
        private Label lblKpiDikkatBaslik;
        private Label lblKpiDikkat;
        private Panel pnlKpiGuvenli;
        private Label lblKpiGuvenliBaslik;
        private Label lblKpiGuvenli;

        private GroupBox grpOlcum;
        private Label lblGecit;
        private ComboBox cmbAltGecit;
        private Label lblBolgeKodu;
        private TextBox txtBolgeKodu;
        private Label lblTrafik;
        private ComboBox cmbTrafik;
        private Label lblSuSeviyesi;
        private TextBox txtSuSeviye;
        private Label lblYagis;
        private TextBox txtYagis;
        private Label lblSuBarBaslik;
        private Label lblSuOran;
        private Panel pnlSuBarArka;
        private Panel pnlSuBarDolgu;
        private Button btnAnalizEt;
        private Button btnSensorOku;
        private Label lblKuralNotu;

        private GroupBox grpDurum;
        private Label lblSeciliBaslik;
        private Label lblSeciliGecit;
        private Label lblRiskBaslik;
        private Panel pnlRiskRozet;
        private Label lblRiskDurumu;
        private Label lblYolBaslik;
        private Label lblYolDurumu;
        private Label lblEkipBaslik;
        private Label lblEkipDurumu;
        private Label lblUyariBaslik;
        private CheckBox chkTabela;
        private CheckBox chkSiren;
        private Label lblOneriBaslik;
        private Label lblOneri;
        private Button btnYoluKapat;
        private Button btnYoluAc;
        private Button btnEkipGonder;

        private GroupBox grpGecitListesi;
        private DataGridView dgvGecitler;

        private GroupBox grpKayitlar;
        private ListBox lstKayitlar;
        private Label lblUstBaslik;
    }
}
