
using FamDefteri.Session;
using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using FamDefteri.Helpers;
using System.Linq;

namespace FamDefteri
{
    public partial class FrmAnaSayfa : Form
    {
        FamDefteriDBEntities db = new FamDefteriDBEntities();
        public FrmAnaSayfa()
        {
            InitializeComponent();
            this.ClientSize = new Size(1440, 900);
        }
        //menude hangi kullanıcının hangi menü değerlerini göstereceği method
        private void MenuYetkileriniAyarla()
        {
            foreach(AntdUI.MenuItem item in menuAna.Items)
            {
                item.Visible = YetkiHelper.YetkisiVar(item.ID);
            }
        }
        // butonların dokunulmamsı için gereken method
        private void ButonYetkileriniAyarla()
        {
            btnYeniSatis.Enabled = YetkiHelper.YetkisiVar("satis");
            btnYeniAlis.Enabled = YetkiHelper.YetkisiVar("alis");
            btnCariEkle.Enabled = YetkiHelper.YetkisiVar("cari");
            btnUrunEkle.Enabled = Oturum.rolAdi == "Yonetici" || Oturum.rolAdi == "Depo Personeli" || Oturum.rolAdi == "Muhasebeci";
            btnTahsilat.Enabled = YetkiHelper.YetkisiVar("kasa");
            btnOdeme.Enabled = YetkiHelper.YetkisiVar("kasa");

        }
        // finansal verileri kimlerin görebileceği method
        private void FinansalYetkileriAyarla()
        {
            bool yetki = YetkiHelper.YetkisiVar("rapor");
            pnlOzet.Visible = yetki;
            pnlGrafikler.Visible = yetki;
            pnlTablolar.Visible= yetki;
        }
        //finansal kartların işlevsekliklerini ayarlayan method
        private void CariBakiyeleriYukle()
        {
            decimal toplamAlacak = 0;
            decimal toplamBorc = 0;
            var cariIdleri = db.Cariler.Where(x => x.FirmaID == Oturum.firmaID).Select(c => c.CariID);
            var bakiyeler = db.CariHareketleri.Where(x => cariIdleri.Contains(x.CariID)).GroupBy(x => x.CariID).Select(x => x.Sum(y => y.Borc - y.Alacak)).ToList();
            foreach (var bakiye in bakiyeler)
            {
                if (bakiye > 0)
                {
                    toplamBorc += bakiye;
                }
                else
                {
                    toplamAlacak += Math.Abs(bakiye);
                }
            }
            lblAlacakDeger.Text = TutarYaz(Convert.ToDouble(toplamAlacak));
            lblBorcDeger.Text = TutarYaz(Convert.ToDouble(toplamBorc));
        }

        private void FrmAnaSayfa_Load(object sender, EventArgs e)
        {

            if (YetkiHelper.YetkisiVar("anaSayfa") == false)
            {
                this.Close();
                return;
            }
            lblKullaniciAdi.Text = Oturum.Ad + " " + Oturum.Soyad;
            lblYetki.Text = Oturum.rolAdi;
            MenuYetkileriniAyarla();
            ButonYetkileriniAyarla();
            FinansalYetkileriAyarla();
            CariBakiyeleriYukle();
            if(YetkiHelper.YetkisiVar("rapor"))
            {
                
                GrafikleriYukle();
               
            }
        }

        // ==========================================
        // 1. FINANSAL OZET KARTLARI
        // ==========================================

        private void KartlariYukle()
        {
            lblAlacakDeger.Text = TutarYaz(185450);
            lblBorcDeger.Text = TutarYaz(72800);
            lblKasaDeger.Text = TutarYaz(48250);
            lblBankaDeger.Text = TutarYaz(124500);
            lblSatisDeger.Text = TutarYaz(12450);
            lblGiderDeger.Text = TutarYaz(3200);
            lblKarDeger.Text = TutarYaz(51000);
            lblUrunDeger.Text = "1.248";
        }

        // ==========================================
        // 2. GRAFIKLER
        // ==========================================

        private void GrafikleriYukle()
        {
            GelirGiderGrafigiYukle();
            GiderDagilimiGrafigiYukle();
            SatisDegisimiGrafigiYukle();
            PopulerUrunlerGrafigiYukle();
            AlacakBorcGrafigiYukle();
        }

        // AYLIK GELIR VE GIDER

        private void GelirGiderGrafigiYukle()
        {
            chartGelirGider.ChartType = AntdUI.TChartType.Bar;
            chartGelirGider.ClearDatasets();

            var gelir = new AntdUI.ChartDataset(
                "Gelir", Color.FromArgb(22, 163, 74));

            var gider = new AntdUI.ChartDataset(
                "Gider", Color.FromArgb(239, 68, 68));

            string[] aylar =
            {
                "Ocak", "Şubat", "Mart",
                "Nisan", "Mayıs", "Haziran"
            };

            double[] gelirler =
            {
                85000, 96000, 78000,
                112000, 125000, 138000
            };

            double[] giderler =
            {
                52000, 61000, 49000,
                72000, 80000, 87000
            };

            for (int i = 0; i < aylar.Length; i++)
            {
                GrafikNoktasiEkle(
                    gelir, aylar[i], i, gelirler[i],
                    aylar[i] + ": " + TutarYaz(gelirler[i]));

                GrafikNoktasiEkle(
                    gider, aylar[i], i, giderler[i],
                    aylar[i] + ": " + TutarYaz(giderler[i]));
            }

            chartGelirGider.AddDataset(gelir);
            chartGelirGider.AddDataset(gider);
            chartGelirGider.RefreshChart();
        }

        // GIDER KATEGORILERI

        private void GiderDagilimiGrafigiYukle()
        {
            chartGiderDagilimi.ChartType = AntdUI.TChartType.Pie;
            chartGiderDagilimi.ClearDatasets();

            var giderler = new AntdUI.ChartDataset(
                "Gider Dağılımı");

            string[] kategoriler =
            {
                "Personel",
                "Kira",
                "Ürün Alımı",
                "Faturalar",
                "Diğer"
            };

            double[] tutarlar =
            {
                35000, 20000, 25000, 10000, 10000
            };

            Color[] renkler =
            {
                Color.FromArgb(22, 119, 255),
                Color.FromArgb(139, 92, 246),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(20, 184, 166),
                Color.FromArgb(148, 163, 184)
            };

            double toplam = 0;

            foreach (double tutar in tutarlar)
            {
                toplam += tutar;
            }

            for (int i = 0; i < kategoriler.Length; i++)
            {
                double yuzde = tutarlar[i] / toplam * 100;

                GrafikNoktasiEkle(
                    giderler,
                    kategoriler[i],
                    i,
                    tutarlar[i],
                    kategoriler[i] + ": " +
                    TutarYaz(tutarlar[i]) +
                    " (%" + yuzde.ToString("N0") + ")",
                    renkler[i]);
            }

            chartGiderDagilimi.PieColors = renkler;
            chartGiderDagilimi.AddDataset(giderler);
            chartGiderDagilimi.RefreshChart();
        }

        // AYLIK SATIS DEGISIMI

        private void SatisDegisimiGrafigiYukle()
        {
            chartSatisDegisimi.ChartType = AntdUI.TChartType.Line;
            chartSatisDegisimi.ClearDatasets();

            var satislar = new AntdUI.ChartDataset(
                "Satışlar", Color.FromArgb(22, 119, 255))
            {
                BorderColor = Color.FromArgb(22, 119, 255),
                BorderWidth = 3F
            };

            string[] aylar =
            {
                "Ocak", "Şubat", "Mart",
                "Nisan", "Mayıs", "Haziran"
            };

            double[] satisTutarlari =
            {
                75000, 92000, 81000,
                108000, 119000, 134000
            };

            for (int i = 0; i < aylar.Length; i++)
            {
                GrafikNoktasiEkle(
                    satislar,
                    aylar[i],
                    i,
                    satisTutarlari[i],
                    aylar[i] + ": " + TutarYaz(satisTutarlari[i]));
            }

            chartSatisDegisimi.AddDataset(satislar);
            chartSatisDegisimi.RefreshChart();
        }

        // EN COK SATILAN URUNLER

        private void PopulerUrunlerGrafigiYukle()
        {
            chartPopulerUrunler.ChartType = AntdUI.TChartType.Bar;
            chartPopulerUrunler.ClearDatasets();

            var urunler = new AntdUI.ChartDataset(
                "Satış Adedi", Color.FromArgb(22, 119, 255));

            string[] urunAdlari =
            {
                "A4 Kağıt",
                "Toner",
                "Kalem",
                "Defter",
                "Dosya"
            };

            double[] satisAdetleri =
            {
                350, 280, 220, 185, 140
            };

            Color[] renkler =
            {
                Color.FromArgb(22, 119, 255),
                Color.FromArgb(124, 58, 237),
                Color.FromArgb(20, 184, 166),
                Color.FromArgb(245, 158, 11),
                Color.FromArgb(100, 116, 139)
            };

            for (int i = 0; i < urunAdlari.Length; i++)
            {
                GrafikNoktasiEkle(
                    urunler,
                    urunAdlari[i],
                    i,
                    satisAdetleri[i],
                    urunAdlari[i] + ": " +
                    satisAdetleri[i] + " adet",
                    renkler[i]);
            }

            chartPopulerUrunler.AddDataset(urunler);
            chartPopulerUrunler.RefreshChart();
        }

        // ALACAK VE BORC KARSILASTIRMASI

        private void AlacakBorcGrafigiYukle()
        {
            chartAlacakBorc.ChartType = AntdUI.TChartType.Bar;
            chartAlacakBorc.ClearDatasets();

            Color yesil = Color.FromArgb(22, 163, 74);
            Color kirmizi = Color.FromArgb(220, 38, 38);

            var hesaplar = new AntdUI.ChartDataset(
                "Cari Hesap Durumu", yesil);

            GrafikNoktasiEkle(
                hesaplar,
                "Toplam Alacak",
                0,
                185450,
                "Toplam Alacak: " + TutarYaz(185450),
                yesil);

            GrafikNoktasiEkle(
                hesaplar,
                "Toplam Borç",
                1,
                72800,
                "Toplam Borç: " + TutarYaz(72800),
                kirmizi);

            chartAlacakBorc.AddDataset(hesaplar);
            chartAlacakBorc.RefreshChart();
        }

        // ==========================================
        // 3. TABLOLAR
        // ==========================================

        private void TablolariYukle()
        {
            SonIslemleriYukle();
            KritikStoklariYukle();
            YaklasanBorclariYukle();
            YaklasanAlacaklariYukle();
            GecikenOdemeleriYukle();
        }

        // SON YAPILAN ISLEMLER

        private void SonIslemleriYukle()
        {
            DataTable tablo = new DataTable();

            tablo.Columns.Add("Tarih");
            tablo.Columns.Add("İşlem No");
            tablo.Columns.Add("İşlem Türü");
            tablo.Columns.Add("Cari Hesap");
            tablo.Columns.Add("Tutar");
            tablo.Columns.Add("Durum");

            tablo.Rows.Add(
                DateTime.Today.ToString("dd.MM.yyyy"),
                "ISL-001",
                "Satış",
                "ABC Market",
                TutarYaz(8500),
                "Tamamlandı");

            tablo.Rows.Add(
                DateTime.Today.ToString("dd.MM.yyyy"),
                "ISL-002",
                "Tahsilat",
                "Yıldız Ticaret",
                TutarYaz(4200),
                "Tamamlandı");

            tablo.Rows.Add(
                DateTime.Today.AddDays(-1).ToString("dd.MM.yyyy"),
                "ISL-003",
                "Alış",
                "Deniz Ltd.",
                TutarYaz(6800),
                "Bekliyor");

            tablo.Rows.Add(
                DateTime.Today.AddDays(-2).ToString("dd.MM.yyyy"),
                "ISL-004",
                "Gider",
                "Kira Ödemesi",
                TutarYaz(15000),
                "Ödendi");

            tblSonIslemler.DataSource = tablo;
        }

        // KRITIK STOKLAR

        private void KritikStoklariYukle()
        {
            DataTable tablo = new DataTable();

            tablo.Columns.Add("Ürün Kodu");
            tablo.Columns.Add("Ürün Adı");
            tablo.Columns.Add("Kategori");
            tablo.Columns.Add("Mevcut Stok", typeof(int));
            tablo.Columns.Add("Minimum Stok", typeof(int));
            tablo.Columns.Add("Durum");

            tablo.Rows.Add(
                "URN-001", "A4 Kağıt",
                "Kırtasiye", 5, 20, "Kritik");

            tablo.Rows.Add(
                "URN-002", "Toner",
                "Yazıcı", 2, 10, "Kritik");

            tablo.Rows.Add(
                "URN-003", "Dosya",
                "Kırtasiye", 8, 25, "Kritik");

            tablo.Rows.Add(
                "URN-004", "Mavi Kalem",
                "Kırtasiye", 0, 50, "Tükendi");

            tblKritikStok.DataSource = tablo;
        }

        // YAKLASAN BORC ODEMELERI

        private void YaklasanBorclariYukle()
        {
            DataTable tablo = new DataTable();

            tablo.Columns.Add("Tedarikçi");
            tablo.Columns.Add("Belge No");
            tablo.Columns.Add("Vade Tarihi");
            tablo.Columns.Add("Kalan Gün", typeof(int));
            tablo.Columns.Add("Tutar");

            tablo.Rows.Add(
                "Deniz Ltd.",
                "FTR-101",
                DateTime.Today.AddDays(3).ToString("dd.MM.yyyy"),
                3,
                TutarYaz(12500));

            tablo.Rows.Add(
                "Atlas AŞ",
                "FTR-102",
                DateTime.Today.AddDays(5).ToString("dd.MM.yyyy"),
                5,
                TutarYaz(8000));

            tablo.Rows.Add(
                "Merkez Ticaret",
                "FTR-103",
                DateTime.Today.AddDays(7).ToString("dd.MM.yyyy"),
                7,
                TutarYaz(6200));

            tblYaklasanBorc.DataSource = tablo;
        }

        // YAKLASAN ALACAK TAHSILATLARI

        private void YaklasanAlacaklariYukle()
        {
            DataTable tablo = new DataTable();

            tablo.Columns.Add("Müşteri");
            tablo.Columns.Add("Belge No");
            tablo.Columns.Add("Vade Tarihi");
            tablo.Columns.Add("Kalan Gün", typeof(int));
            tablo.Columns.Add("Tutar");

            tablo.Rows.Add(
                "ABC Market",
                "FTR-201",
                DateTime.Today.AddDays(2).ToString("dd.MM.yyyy"),
                2,
                TutarYaz(9500));

            tablo.Rows.Add(
                "Yıldız Ticaret",
                "FTR-202",
                DateTime.Today.AddDays(6).ToString("dd.MM.yyyy"),
                6,
                TutarYaz(6000));

            tablo.Rows.Add(
                "Kaya Ticaret",
                "FTR-203",
                DateTime.Today.AddDays(10).ToString("dd.MM.yyyy"),
                10,
                TutarYaz(18000));

            tblYaklasanAlacak.DataSource = tablo;
        }

        // VADESI GECMIS ODEMELER

        private void GecikenOdemeleriYukle()
        {
            DataTable tablo = new DataTable();

            tablo.Columns.Add("Cari Hesap");
            tablo.Columns.Add("İşlem Türü");
            tablo.Columns.Add("Vade Tarihi");
            tablo.Columns.Add("Geciken Gün", typeof(int));
            tablo.Columns.Add("Tutar");

            tablo.Rows.Add(
                "Kaya Ticaret",
                "Alacak",
                DateTime.Today.AddDays(-5).ToString("dd.MM.yyyy"),
                5,
                TutarYaz(4500));

            tablo.Rows.Add(
                "Merkez Ltd.",
                "Borç",
                DateTime.Today.AddDays(-3).ToString("dd.MM.yyyy"),
                3,
                TutarYaz(3200));

            tablo.Rows.Add(
                "Akın Ticaret",
                "Alacak",
                DateTime.Today.AddDays(-12).ToString("dd.MM.yyyy"),
                12,
                TutarYaz(7600));

            tblGecikmis.DataSource = tablo;
        }

        // ==========================================
        // 4. YARDIMCI METOTLAR
        // ==========================================

        private static void GrafikNoktasiEkle(
            AntdUI.ChartDataset dataset,
            string label,
            double x,
            double y,
            string tooltip,
            Color? color = null)
        {
            var point = new AntdUI.ChartDataPoint(label, x, y)
            {
                Tooltip = tooltip
            };

            if (color.HasValue)
            {
                point.Color = color.Value;
            }

            dataset.AddPoint(point);
        }

        private static string TutarYaz(double tutar)
        {
            return tutar.ToString(
                "N0",
                CultureInfo.GetCultureInfo("tr-TR")) + " ₺";
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            DialogResult sonuc = MessageBox.Show(
                "Çıkmak istediğinize emin misiniz?",
                "Çıkış Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (sonuc == DialogResult.Yes)
            {
                Oturum.Temizle();
                this.DialogResult = DialogResult.OK;
                this.Close();
                FrmLogin login=new FrmLogin();
                login.Show();
            }
        }
    }
}
