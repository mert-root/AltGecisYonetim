using System.Drawing;
using System.Windows.Forms;

namespace AltGecisYonetim
{
    public static class Tema
    {
        public static readonly Color RenkArkaPlan = Color.FromArgb(15, 20, 25);
        public static readonly Color RenkPanel = Color.FromArgb(20, 27, 34);
        public static readonly Color RenkKart = Color.FromArgb(26, 35, 44);
        public static readonly Color RenkKenarlik = Color.FromArgb(46, 61, 76);
        public static readonly Color RenkVurgu = Color.FromArgb(20, 184, 166);
        public static readonly Color RenkVurguHover = Color.FromArgb(13, 148, 136);
        public static readonly Color RenkYesil = Color.FromArgb(34, 197, 94);
        public static readonly Color RenkYesilHover = Color.FromArgb(22, 163, 74);
        public static readonly Color RenkTuruncu = Color.FromArgb(245, 158, 11);
        public static readonly Color RenkTuruncuHover = Color.FromArgb(217, 119, 6);
        public static readonly Color RenkKirmizi = Color.FromArgb(239, 68, 68);
        public static readonly Color RenkKirmiziHover = Color.FromArgb(220, 38, 38);
        public static readonly Color RenkGriButon = Color.FromArgb(49, 62, 76);
        public static readonly Color RenkGriButonHover = Color.FromArgb(66, 83, 100);
        public static readonly Color RenkPasifButon = Color.FromArgb(32, 41, 51);
        public static readonly Color RenkMetinAna = Color.FromArgb(238, 244, 248);
        public static readonly Color RenkMetinIkincil = Color.FromArgb(148, 166, 181);

        public static readonly Font YaziNormal = new Font("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font YaziKucuk = new Font("Segoe UI", 8.5F, FontStyle.Regular);
        public static readonly Font YaziKalin = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font YaziAltBaslik = new Font("Segoe UI", 12F, FontStyle.Bold);
        public static readonly Font YaziBaslik = new Font("Segoe UI", 16F, FontStyle.Bold);
        public static readonly Font YaziRisk = new Font("Segoe UI", 14F, FontStyle.Bold);
        public static readonly Font YaziKpi = new Font("Segoe UI", 22F, FontStyle.Bold);

        private static Control Bul(Form form, string ad)
        {
            Control[] bulunanlar = form.Controls.Find(ad, true);
            if (bulunanlar.Length > 0)
            {
                return bulunanlar[0];
            }
            return null;
        }

        public static void GorunumuAyarla(Form form)
        {
            form.BackColor = RenkArkaPlan;
            form.ForeColor = RenkMetinAna;
            form.Font = YaziNormal;

            Bul(form, "pnlSolMenu").BackColor = RenkPanel;
            Bul(form, "pnlLogoVurgu").BackColor = RenkVurgu;
            EtiketAyarla((Label)Bul(form, "lblUstBaslik"), RenkMetinAna, YaziBaslik);
            EtiketAyarla((Label)Bul(form, "lblAltBaslik"), RenkMetinIkincil, YaziKucuk);

            KpiKartiAyarla((Panel)Bul(form, "pnlKpiTehlike"), (Label)Bul(form, "lblKpiTehlikeBaslik"), (Label)Bul(form, "lblKpiTehlike"), RenkKirmizi);
            KpiKartiAyarla((Panel)Bul(form, "pnlKpiDikkat"), (Label)Bul(form, "lblKpiDikkatBaslik"), (Label)Bul(form, "lblKpiDikkat"), RenkTuruncu);
            KpiKartiAyarla((Panel)Bul(form, "pnlKpiGuvenli"), (Label)Bul(form, "lblKpiGuvenliBaslik"), (Label)Bul(form, "lblKpiGuvenli"), RenkYesil);

            GrupKutusuAyarla((GroupBox)Bul(form, "grpOlcum"));
            GrupKutusuAyarla((GroupBox)Bul(form, "grpDurum"));
            GrupKutusuAyarla((GroupBox)Bul(form, "grpGecitListesi"));
            GrupKutusuAyarla((GroupBox)Bul(form, "grpKayitlar"));

            EtiketAyarla((Label)Bul(form, "lblGecit"), RenkMetinIkincil, YaziKucuk);
            EtiketAyarla((Label)Bul(form, "lblBolgeKodu"), RenkMetinIkincil, YaziKucuk);
            EtiketAyarla((Label)Bul(form, "lblSuSeviyesi"), RenkMetinIkincil, YaziKucuk);
            EtiketAyarla((Label)Bul(form, "lblYagis"), RenkMetinIkincil, YaziKucuk);
            EtiketAyarla((Label)Bul(form, "lblTrafik"), RenkMetinIkincil, YaziKucuk);
            EtiketAyarla((Label)Bul(form, "lblSuBarBaslik"), RenkMetinIkincil, YaziKucuk);
            EtiketAyarla((Label)Bul(form, "lblSuOran"), RenkMetinAna, YaziKalin);
            EtiketAyarla((Label)Bul(form, "lblKuralNotu"), RenkMetinIkincil, YaziKucuk);
            Bul(form, "pnlSuBarArka").BackColor = RenkArkaPlan;
            Bul(form, "pnlSuBarDolgu").BackColor = RenkVurgu;

            EtiketAyarla((Label)Bul(form, "lblSeciliBaslik"), RenkMetinIkincil, YaziKucuk);
            EtiketAyarla((Label)Bul(form, "lblRiskBaslik"), RenkMetinIkincil, YaziKucuk);
            EtiketAyarla((Label)Bul(form, "lblYolBaslik"), RenkMetinIkincil, YaziKucuk);
            EtiketAyarla((Label)Bul(form, "lblEkipBaslik"), RenkMetinIkincil, YaziKucuk);
            EtiketAyarla((Label)Bul(form, "lblUyariBaslik"), RenkMetinIkincil, YaziKucuk);
            EtiketAyarla((Label)Bul(form, "lblOneriBaslik"), RenkMetinIkincil, YaziKucuk);

            EtiketAyarla((Label)Bul(form, "lblSeciliGecit"), RenkMetinAna, YaziAltBaslik);
            Panel pnlRiskRozet = (Panel)Bul(form, "pnlRiskRozet");
            pnlRiskRozet.BackColor = RenkPanel;
            pnlRiskRozet.BorderStyle = BorderStyle.FixedSingle;
            EtiketAyarla((Label)Bul(form, "lblRiskDurumu"), RenkMetinAna, YaziRisk);
            EtiketAyarla((Label)Bul(form, "lblYolDurumu"), RenkMetinAna, YaziKalin);
            EtiketAyarla((Label)Bul(form, "lblEkipDurumu"), RenkMetinAna, YaziKalin);
            EtiketAyarla((Label)Bul(form, "lblOneri"), RenkMetinAna, YaziNormal);

            MetinKutusuAyarla((TextBox)Bul(form, "txtBolgeKodu"));
            MetinKutusuAyarla((TextBox)Bul(form, "txtSuSeviye"));
            MetinKutusuAyarla((TextBox)Bul(form, "txtYagis"));

            ComboKutusuAyarla((ComboBox)Bul(form, "cmbAltGecit"));
            ComboKutusuAyarla((ComboBox)Bul(form, "cmbTrafik"));

            SecimKutusuAyarla((CheckBox)Bul(form, "chkTabela"));
            SecimKutusuAyarla((CheckBox)Bul(form, "chkSiren"));

            ButonAyarla((Button)Bul(form, "btnAnalizEt"), RenkVurgu, RenkVurguHover);
            ButonAyarla((Button)Bul(form, "btnSensorOku"), RenkGriButon, RenkGriButonHover);
            ButonAyarla((Button)Bul(form, "btnYoluKapat"), RenkKirmizi, RenkKirmiziHover);
            ButonAyarla((Button)Bul(form, "btnYoluAc"), RenkYesil, RenkYesilHover);
            ButonAyarla((Button)Bul(form, "btnEkipGonder"), RenkTuruncu, RenkTuruncuHover);

            ListBox lstKayitlar = (ListBox)Bul(form, "lstKayitlar");
            lstKayitlar.BackColor = RenkKart;
            lstKayitlar.ForeColor = RenkMetinAna;
            lstKayitlar.BorderStyle = BorderStyle.None;
            lstKayitlar.Font = YaziNormal;
        }

        public static void EtiketAyarla(Label etiket, Color renk, Font yaziTipi)
        {
            etiket.BackColor = Color.Transparent;
            etiket.ForeColor = renk;
            etiket.Font = yaziTipi;
        }

        public static void KpiKartiAyarla(Panel kart, Label baslik, Label sayi, Color sayiRengi)
        {
            kart.BackColor = RenkKart;
            kart.BorderStyle = BorderStyle.FixedSingle;
            EtiketAyarla(baslik, RenkMetinIkincil, YaziKucuk);
            EtiketAyarla(sayi, sayiRengi, YaziKpi);
        }

        public static void GrupKutusuAyarla(GroupBox kutu)
        {
            kutu.BackColor = RenkKart;
            kutu.ForeColor = RenkMetinIkincil;
            kutu.Font = YaziKalin;

            kutu.Paint += (s, e) =>
            {
                e.Graphics.Clear(RenkKart);
                Size boyut = TextRenderer.MeasureText(kutu.Text, kutu.Font);
                int y = boyut.Height / 2;

                using (Pen kalem = new Pen(RenkKenarlik, 1))
                {
                    e.Graphics.DrawRectangle(kalem, 0, y, kutu.Width - 1, kutu.Height - y - 1);
                }

                using (SolidBrush firca = new SolidBrush(RenkKart))
                {
                    e.Graphics.FillRectangle(firca, 10, 0, boyut.Width + 4, boyut.Height);
                }

                TextRenderer.DrawText(e.Graphics, kutu.Text, kutu.Font, new Point(12, 0), RenkMetinIkincil);
            };
        }

        public static void MetinKutusuAyarla(TextBox kutu)
        {
            kutu.BackColor = RenkPanel;
            kutu.ForeColor = RenkMetinAna;
            kutu.Font = YaziNormal;
            kutu.BorderStyle = BorderStyle.FixedSingle;

            kutu.EnabledChanged += (s, e) =>
            {
                kutu.BackColor = kutu.Enabled ? RenkPanel : RenkPasifButon;
                kutu.ForeColor = kutu.Enabled ? RenkMetinAna : RenkMetinIkincil;
            };
        }

        public static void ComboKutusuAyarla(ComboBox kutu)
        {
            kutu.FlatStyle = FlatStyle.Flat;
            kutu.BackColor = RenkPanel;
            kutu.ForeColor = RenkMetinAna;
            kutu.Font = YaziNormal;
            kutu.DrawMode = DrawMode.OwnerDrawFixed;
            kutu.ItemHeight = 20;

            kutu.DrawItem += (s, e) =>
            {
                if (e.Index < 0)
                {
                    return;
                }

                bool ustKutu = (e.State & DrawItemState.ComboBoxEdit) == DrawItemState.ComboBoxEdit;
                bool secili = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
                Color arka = RenkPanel;
                Color yazi = RenkMetinAna;

                if (!kutu.Enabled)
                {
                    arka = RenkPasifButon;
                    yazi = RenkMetinAna;
                }
                else if (secili && !ustKutu)
                {
                    arka = RenkVurgu;
                    yazi = Color.White;
                }

                using (SolidBrush firca = new SolidBrush(arka))
                {
                    e.Graphics.FillRectangle(firca, e.Bounds);
                }

                TextRenderer.DrawText(
                    e.Graphics,
                    kutu.GetItemText(kutu.Items[e.Index]),
                    kutu.Font,
                    e.Bounds,
                    yazi,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            };
        }

        public static void SecimKutusuAyarla(ButtonBase kutu)
        {
            kutu.BackColor = Color.Transparent;
            kutu.ForeColor = RenkMetinAna;
            kutu.Font = YaziNormal;
            kutu.Cursor = Cursors.Hand;
        }

        public static void ButonAyarla(Button buton, Color normalRenk, Color hoverRenk)
        {
            buton.FlatStyle = FlatStyle.Flat;
            buton.FlatAppearance.BorderSize = 0;
            buton.FlatAppearance.MouseOverBackColor = hoverRenk;
            buton.FlatAppearance.MouseDownBackColor = hoverRenk;
            buton.Font = YaziKalin;
            buton.UseVisualStyleBackColor = false;

            ButonRenginiGuncelle(buton, normalRenk);

            buton.MouseEnter += (s, e) =>
            {
                if (buton.Enabled)
                {
                    buton.BackColor = hoverRenk;
                }
            };

            buton.MouseLeave += (s, e) =>
            {
                if (buton.Enabled)
                {
                    buton.BackColor = normalRenk;
                }
            };

            buton.EnabledChanged += (s, e) => ButonRenginiGuncelle(buton, normalRenk);

            buton.Paint += (s, e) =>
            {
                if (!buton.Enabled)
                {
                    using (SolidBrush firca = new SolidBrush(RenkPasifButon))
                    {
                        e.Graphics.FillRectangle(firca, buton.ClientRectangle);
                    }

                    TextRenderer.DrawText(
                        e.Graphics,
                        buton.Text,
                        buton.Font,
                        buton.ClientRectangle,
                        RenkMetinIkincil,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
                }
            };
        }

        private static void ButonRenginiGuncelle(Button buton, Color normalRenk)
        {
            if (buton.Enabled)
            {
                buton.BackColor = normalRenk;
                buton.ForeColor = Color.White;
                buton.Cursor = Cursors.Hand;
            }
            else
            {
                buton.BackColor = RenkPasifButon;
                buton.ForeColor = RenkMetinIkincil;
                buton.Cursor = Cursors.Default;
            }
        }

        public static void TabloGorunumunuAyarla(DataGridView tablo)
        {
            tablo.BackgroundColor = RenkKart;
            tablo.BorderStyle = BorderStyle.None;
            tablo.EnableHeadersVisualStyles = false;
            tablo.RowHeadersVisible = false;
            tablo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            tablo.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            tablo.ColumnHeadersDefaultCellStyle.BackColor = RenkPanel;
            tablo.ColumnHeadersDefaultCellStyle.ForeColor = RenkMetinIkincil;
            tablo.ColumnHeadersDefaultCellStyle.Font = YaziKalin;
            tablo.ColumnHeadersDefaultCellStyle.SelectionBackColor = RenkPanel;
            tablo.ColumnHeadersDefaultCellStyle.SelectionForeColor = RenkMetinIkincil;
            tablo.ColumnHeadersHeight = 34;
            tablo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            tablo.RowTemplate.Height = 34;
            tablo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            tablo.GridColor = RenkKenarlik;

            tablo.DefaultCellStyle.BackColor = RenkKart;
            tablo.DefaultCellStyle.ForeColor = RenkMetinAna;
            tablo.DefaultCellStyle.Font = YaziNormal;
            tablo.DefaultCellStyle.SelectionBackColor = RenkGriButon;
            tablo.DefaultCellStyle.SelectionForeColor = RenkMetinAna;

            tablo.CellFormatting += Tablo_CellFormatting;
        }

        private static void Tablo_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView tablo = sender as DataGridView;
            if (tablo == null || e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null)
            {
                return;
            }

            string sutun = tablo.Columns[e.ColumnIndex].Name;
            string deger = e.Value.ToString();

            if (sutun == "Risk")
            {
                if (deger == "TEHLİKE")
                {
                    HucreRengiVer(e, RenkKirmizi);
                }
                else if (deger == "DİKKAT")
                {
                    HucreRengiVer(e, RenkTuruncu);
                }
                else if (deger == "GÜVENLİ")
                {
                    HucreRengiVer(e, RenkYesil);
                }
            }
            else if (sutun == "Yol")
            {
                if (deger == "Kapalı")
                {
                    HucreRengiVer(e, RenkKirmizi);
                }
                else if (deger == "Açık")
                {
                    HucreRengiVer(e, RenkYesil);
                }
            }
            else if (sutun == "Ekip" && deger == "Gönderildi")
            {
                HucreRengiVer(e, RenkTuruncu);
            }
        }

        private static void HucreRengiVer(DataGridViewCellFormattingEventArgs e, Color renk)
        {
            e.CellStyle.ForeColor = renk;
            e.CellStyle.SelectionForeColor = renk;
            e.CellStyle.Font = YaziKalin;
        }
    }
}
