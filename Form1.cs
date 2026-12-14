using System;
using System.Drawing;
using System.Windows.Forms;

namespace AltGecisYonetim
{
    public partial class Form1 : Form
    {
        private readonly string[] gecitAdlari =
        {
            "Unkapanı alt geçidi",
            "Yenikapı alt geçidi",
            "Eminönü alt geçidi",
            "Kadıköy rıhtım alt geçidi",
            "Avcılar e-5 alt geçidi"
        };

        private readonly string[] bolgeKodlari = { "AG-01", "AG-02", "AG-03", "AG-04", "AG-05" };
        private readonly double[] suSeviyeleri = { 6, 22, 34, 10, 16 };
        private readonly double[] yagisDegerleri = { 12, 38, 55, 18, 25 };
        private readonly string[] trafikDurumlari = { "Orta", "Yüksek", "Yüksek", "Düşük", "Orta" };
        private readonly string[] riskDurumlari = new string[5];
        private readonly bool[] yolKapaliMi = { false, false, true, false, false };
        private readonly bool[] ekipGonderildiMi = { false, false, true, false, false };
        private readonly bool[] tabelaAktifMi = { false, false, true, false, false };
        private readonly bool[] sirenAktifMi = { false, false, true, false, false };

        private readonly Random rastgele = new Random();
        private bool yukleniyor = true;
        private bool analizGuncel = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Tema.GorunumuAyarla(this);

            cmbTrafik.Items.AddRange(new object[] { "Düşük", "Orta", "Yüksek" });
            cmbAltGecit.Items.AddRange(gecitAdlari);

            TabloSutunlariniHazirla();
            Tema.TabloGorunumunuAyarla(dgvGecitler);

            IlkDurumuHazirla(0);
            IlkDurumuHazirla(1);
            IlkDurumuHazirla(2);
            IlkDurumuHazirla(3);
            IlkDurumuHazirla(4);

            TabloyuYenile();

            yukleniyor = false;
            cmbAltGecit.SelectedIndex = 0;
            KayitEkle("Program başlatıldı bütün alt geçit bağlantıları çalışıyor.");
        }

        private void IlkDurumuHazirla(int indeks)
        {
            riskDurumlari[indeks] = RiskHesapla(suSeviyeleri[indeks], yagisDegerleri[indeks]);
        }

        private void TabloSutunlariniHazirla()
        {
            dgvGecitler.Columns.Clear();
            dgvGecitler.Columns.Add("Kod", "Hat");
            dgvGecitler.Columns.Add("Gecit", "Alt Geçit");
            dgvGecitler.Columns.Add("Su", "Su (cm)");
            dgvGecitler.Columns.Add("Yagis", "Yağış (mm ve saat)");
            dgvGecitler.Columns.Add("Trafik", "Trafik");
            dgvGecitler.Columns.Add("Risk", "Risk");
            dgvGecitler.Columns.Add("Yol", "Yol");
            dgvGecitler.Columns.Add("Ekip", "Ekip");

            dgvGecitler.Columns["Kod"].FillWeight = 90;
            dgvGecitler.Columns["Gecit"].FillWeight = 215;
            dgvGecitler.Columns["Su"].FillWeight = 75;
            dgvGecitler.Columns["Yagis"].FillWeight = 130;
            dgvGecitler.Columns["Trafik"].FillWeight = 75;
            dgvGecitler.Columns["Risk"].FillWeight = 85;
            dgvGecitler.Columns["Yol"].FillWeight = 70;
            dgvGecitler.Columns["Ekip"].FillWeight = 90;
        }

        private string RiskHesapla(double suCm, double yagisMm)
        {
            // Su 30 cm veya üzeri ya da 20 cm üstü su ile 50 mm/saat yağış tehlike sayılır.
            if (suCm >= 30 || (suCm >= 20 && yagisMm >= 50))
            {
                return "TEHLİKE";
            }

            if (suCm >= 15 || yagisMm >= 30)
            {
                return "DİKKAT";
            }

            return "GÜVENLİ";
        }

        private string OneriOlustur(string risk, bool yolKapali, bool ekipVar)
        {
            if (risk == "TEHLİKE")
            {
                if (!yolKapali && !ekipVar)
                {
                    return "Su seviyesi kritik. Yolu kapatın ve müdahale ekibi gönderin.";
                }
                if (!yolKapali)
                {
                    return "Su seviyesi kritik. Yolu trafiğe kapatın.";
                }
                if (!ekipVar)
                {
                    return "Yol kapalı. Tahliye için müdahale ekibi gönderin.";
                }
                return "Yol kapalı ve ekip yönlendirildi. Su çekilene kadar takip edin.";
            }

            if (risk == "DİKKAT")
            {
                if (ekipVar)
                {
                    return "Ekip yönlendirildi. Su seviyesini yakından izleyin.";
                }
                return "Su yükselmeye müsait.";
            }

            if (yolKapali)
            {
                return "Risk düştü.";
            }

            return "Sensördeki değerler normal duruyor bir işlem gerekmiyor.";
        }

        private void SuBariniGuncelle(double suCm, Color renk)
        {
            double sinirli = suCm;
            if (sinirli < 0)
            {
                sinirli = 0;
            }
            if (sinirli > 200)
            {
                sinirli = 200;
            }

            int genislik = (int)(sinirli / 200.0 * pnlSuBarArka.Width);
            if (sinirli > 0 && genislik < 6)
            {
                genislik = 6;
            }

            pnlSuBarDolgu.Width = genislik;
            pnlSuBarDolgu.BackColor = renk;
            lblSuOran.Text = suCm.ToString("0.##") + " / 200 cm";
            lblSuOran.ForeColor = renk;
        }

        private void MudahaleButonlariniGuncelle()
        {
            int indeks = cmbAltGecit.SelectedIndex;

            if (indeks >= 0 && indeks < gecitAdlari.Length)
            {
                btnYoluKapat.Visible = !yolKapaliMi[indeks];
                btnYoluAc.Visible = yolKapaliMi[indeks];
            }

            if (!analizGuncel || indeks < 0 || indeks >= gecitAdlari.Length)
            {
                btnYoluKapat.Enabled = false;
                btnYoluAc.Enabled = false;
                btnEkipGonder.Enabled = false;
                return;
            }

            btnYoluKapat.Enabled = !yolKapaliMi[indeks] && riskDurumlari[indeks] == "TEHLİKE";
            btnYoluAc.Enabled = yolKapaliMi[indeks] && riskDurumlari[indeks] == "GÜVENLİ";
            btnEkipGonder.Enabled = (riskDurumlari[indeks] == "DİKKAT" || riskDurumlari[indeks] == "TEHLİKE")
                && !ekipGonderildiMi[indeks];
        }

        private void SeciliGecidiGoster(int indeks)
        {
            if (indeks < 0 || indeks >= gecitAdlari.Length)
            {
                return;
            }

            bool oncekiYukleme = yukleniyor;
            yukleniyor = true;

            txtBolgeKodu.Text = bolgeKodlari[indeks];
            txtSuSeviye.Text = suSeviyeleri[indeks].ToString("0.##");
            txtYagis.Text = yagisDegerleri[indeks].ToString("0.##");
            cmbTrafik.SelectedItem = trafikDurumlari[indeks];

            Color riskRengi = RiskRengi(riskDurumlari[indeks]);
            lblSeciliGecit.Text = bolgeKodlari[indeks] + " - " + gecitAdlari[indeks];
            lblRiskDurumu.Text = riskDurumlari[indeks];
            lblRiskDurumu.ForeColor = riskRengi;
            SuBariniGuncelle(suSeviyeleri[indeks], riskRengi);

            if (yolKapaliMi[indeks])
            {
                lblYolDurumu.Text = "Kapalı";
                lblYolDurumu.ForeColor = Tema.RenkKirmizi;
            }
            else
            {
                lblYolDurumu.Text = "Açık";
                lblYolDurumu.ForeColor = Tema.RenkYesil;
            }

            if (ekipGonderildiMi[indeks])
            {
                lblEkipDurumu.Text = "Yönlendirildi";
                lblEkipDurumu.ForeColor = Tema.RenkTuruncu;
            }
            else
            {
                lblEkipDurumu.Text = "Beklemede";
                lblEkipDurumu.ForeColor = Tema.RenkMetinAna;
            }

            chkTabela.Checked = tabelaAktifMi[indeks];
            chkSiren.Checked = sirenAktifMi[indeks];

            lblOneri.Text = OneriOlustur(
                riskDurumlari[indeks],
                yolKapaliMi[indeks],
                ekipGonderildiMi[indeks]);

            if (dgvGecitler.Rows.Count > indeks)
            {
                dgvGecitler.Rows[indeks].Selected = true;
            }

            yukleniyor = oncekiYukleme;
            MudahaleButonlariniGuncelle();
        }

        private void TabloSatiriEkle(int indeks)
        {
            string yolMetni = yolKapaliMi[indeks] ? "Kapalı" : "Açık";
            string ekipMetni = ekipGonderildiMi[indeks] ? "Gönderildi" : "Yok";

            dgvGecitler.Rows.Add(
                bolgeKodlari[indeks],
                gecitAdlari[indeks],
                suSeviyeleri[indeks].ToString("0.##"),
                yagisDegerleri[indeks].ToString("0.##"),
                trafikDurumlari[indeks],
                riskDurumlari[indeks],
                yolMetni,
                ekipMetni);
        }

        private void TabloyuYenile()
        {
            int secili = cmbAltGecit.SelectedIndex;
            dgvGecitler.Rows.Clear();

            TabloSatiriEkle(0);
            TabloSatiriEkle(1);
            TabloSatiriEkle(2);
            TabloSatiriEkle(3);
            TabloSatiriEkle(4);

            if (secili >= 0 && secili < dgvGecitler.Rows.Count)
            {
                dgvGecitler.Rows[secili].Selected = true;
            }

            KpiGuncelle();
        }

        private int SayiHesapla(string risk)
        {
            return (riskDurumlari[0] == risk ? 1 : 0)
                 + (riskDurumlari[1] == risk ? 1 : 0)
                 + (riskDurumlari[2] == risk ? 1 : 0)
                 + (riskDurumlari[3] == risk ? 1 : 0)
                 + (riskDurumlari[4] == risk ? 1 : 0);
        }

        private void KpiGuncelle()
        {
            lblKpiTehlike.Text = SayiHesapla("TEHLİKE").ToString();
            lblKpiDikkat.Text = SayiHesapla("DİKKAT").ToString();
            lblKpiGuvenli.Text = SayiHesapla("GÜVENLİ").ToString();
        }

        private Color RiskRengi(string risk)
        {
            if (risk == "TEHLİKE")
            {
                return Tema.RenkKirmizi;
            }
            if (risk == "DİKKAT")
            {
                return Tema.RenkTuruncu;
            }
            return Tema.RenkYesil;
        }

        private void KayitEkle(string mesaj)
        {
            string saat = DateTime.Now.ToString("HH:mm");
            lstKayitlar.Items.Insert(0, "[" + saat + "] " + mesaj);
        }

        private void cmbAltGecit_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (yukleniyor)
            {
                return;
            }

            analizGuncel = false;
            SeciliGecidiGoster(cmbAltGecit.SelectedIndex);
        }

        private void GirisAlani_Degisti(object sender, EventArgs e)
        {
            if (yukleniyor)
            {
                return;
            }

            analizGuncel = false;
            MudahaleButonlariniGuncelle();
        }

        private void UyariCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (yukleniyor)
            {
                return;
            }

            int indeks = cmbAltGecit.SelectedIndex;
            if (indeks < 0)
            {
                return;
            }

            tabelaAktifMi[indeks] = chkTabela.Checked;
            sirenAktifMi[indeks] = chkSiren.Checked;
        }

        private void dgvGecitler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            cmbAltGecit.SelectedIndex = e.RowIndex;
        }

        private void btnAnalizEt_Click(object sender, EventArgs e)
        {
            string girilenKod = txtBolgeKodu.Text.Trim();
            if (string.IsNullOrWhiteSpace(girilenKod))
            {
                MessageBox.Show("Hat Kodu boş bırakılamaz.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (girilenKod.Length > 10)
            {
                MessageBox.Show("Hat Kodu en fazla 10 karakter olabilir.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int indeks = cmbAltGecit.SelectedIndex;
            if (indeks < 0)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBolgeKodu.Text))
            {
                MessageBox.Show("Hat Kodu boş bırakılamaz.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSuSeviye.Text) || string.IsNullOrWhiteSpace(txtYagis.Text))
            {
                MessageBox.Show("Su seviyesi ve yağış alanları boş bırakılamaz.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtSuSeviye.Text.Contains(".") || txtYagis.Text.Contains("."))
            {
                MessageBox.Show("Ondalık sayılarda virgül kullanınız (örn. 12,5).", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double suDegeri;
            double yagisDegeri;

            try
            {
                suDegeri = Convert.ToDouble(txtSuSeviye.Text.Trim());
                yagisDegeri = Convert.ToDouble(txtYagis.Text.Trim());
            }
            catch (FormatException)
            {
                MessageBox.Show("Su seviyesi ve yağış için yalnızca sayı giriniz.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (OverflowException)
            {
                MessageBox.Show("Girilen değer izin verilen aralık dışında.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (double.IsNaN(suDegeri) || double.IsInfinity(suDegeri) || suDegeri < 0 || suDegeri > 200)
            {
                MessageBox.Show("Su seviyesi 0 ile 200 cm arasında geçerli bir sayı olmalıdır.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (double.IsNaN(yagisDegeri) || double.IsInfinity(yagisDegeri) || yagisDegeri < 0 || yagisDegeri > 200)
            {
                MessageBox.Show("Yağış şiddeti 0 ile 200 mm saat arasında geçerli bir sayı olmalıdır.", "Hatalı Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bolgeKodlari[indeks] = txtBolgeKodu.Text.Trim();
            suSeviyeleri[indeks] = suDegeri;
            yagisDegerleri[indeks] = yagisDegeri;
            trafikDurumlari[indeks] = cmbTrafik.SelectedItem.ToString();
            riskDurumlari[indeks] = RiskHesapla(suDegeri, yagisDegeri);

            analizGuncel = true;
            TabloyuYenile();
            SeciliGecidiGoster(indeks);

            KayitEkle(bolgeKodlari[indeks] + " - " + gecitAdlari[indeks] + " analiz edildi: " + riskDurumlari[indeks] + ", " + suDegeri.ToString("0.##") + " cm su.");
        }

        private void btnSensorOku_Click(object sender, EventArgs e)
        {
            int indeks = cmbAltGecit.SelectedIndex;
            if (indeks < 0)
            {
                return;
            }

            yukleniyor = true;
            txtSuSeviye.Text = rastgele.Next(0, 56).ToString();
            txtYagis.Text = rastgele.Next(0, 81).ToString();
            cmbTrafik.SelectedIndex = rastgele.Next(0, cmbTrafik.Items.Count);
            yukleniyor = false;

            analizGuncel = false;
            MudahaleButonlariniGuncelle();
        }

        private void btnYoluKapat_Click(object sender, EventArgs e)
        {
            int indeks = cmbAltGecit.SelectedIndex;
            if (indeks < 0 || !analizGuncel || yolKapaliMi[indeks] || riskDurumlari[indeks] != "TEHLİKE")
            {
                return;
            }

            yolKapaliMi[indeks] = true;
            tabelaAktifMi[indeks] = true;
            sirenAktifMi[indeks] = true;

            TabloyuYenile();
            SeciliGecidiGoster(indeks);
            KayitEkle(bolgeKodlari[indeks] + " - " + gecitAdlari[indeks] + " yolu kapatıldı, uyarı tabelası ve siren açıldı.");
        }

        private void btnYoluAc_Click(object sender, EventArgs e)
        {
            int indeks = cmbAltGecit.SelectedIndex;
            if (indeks < 0 || !analizGuncel || !yolKapaliMi[indeks] || riskDurumlari[indeks] != "GÜVENLİ")
            {
                return;
            }

            yolKapaliMi[indeks] = false;
            tabelaAktifMi[indeks] = false;
            sirenAktifMi[indeks] = false;
            ekipGonderildiMi[indeks] = false;

            TabloyuYenile();
            SeciliGecidiGoster(indeks);
            KayitEkle(bolgeKodlari[indeks] + " - " + gecitAdlari[indeks] + " yolu trafiğe açıldı, uyarılar kapatıldı.");
        }

        private void btnEkipGonder_Click(object sender, EventArgs e)
        {
            int indeks = cmbAltGecit.SelectedIndex;
            if (indeks < 0 || !analizGuncel || ekipGonderildiMi[indeks])
            {
                return;
            }

            if (riskDurumlari[indeks] != "DİKKAT" && riskDurumlari[indeks] != "TEHLİKE")
            {
                return;
            }

            ekipGonderildiMi[indeks] = true;
            TabloyuYenile();
            SeciliGecidiGoster(indeks);
            KayitEkle(bolgeKodlari[indeks] + " - " + gecitAdlari[indeks] + " için müdahale ekibi gönderildi.");
        }
    }
}
