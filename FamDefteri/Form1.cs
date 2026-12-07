using FamDefteri.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FamDefteri
{
    public partial class FrmLogin : Form
    {
        FamDefteriDBEntities db = new FamDefteriDBEntities();
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void FrmLogin_Load(object sender, EventArgs e)
        {
            pageHeader1.ShowButton = true;
            
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            if (db.Kullanicilar.Any())
            {
                MessageBox.Show("Kullanıcı kaydı zaten mevcut");
                return;
            }
            var firma = db.Firmalar.FirstOrDefault(d=>d.Durum==true);
            var rol = db.Roller.FirstOrDefault(x => x.RolAdi == "Yonetici" );
            if(firma.FirmaID==0 || rol==null)
            {
                MessageBox.Show("Aktif firma veya yönetici rolü bulunamadı");
                return;
            }
            if (txtsifre.Text.Length < 8)
            {
                MessageBox.Show("En az 8 karakterli bir şifre belirleyin");
                return;
            }
            Kullanicilar veri = new Kullanicilar();
            veri.FirmaID= firma.FirmaID;
            veri.RolID= rol.RolID;
            veri.Ad = "ersin";
            veri.Soyad = "ulaş";
            veri.KullaniciAdi = "admin";
            veri.SifreHash = SifreHelper.SifreOlustur(txtsifre.Text);
            veri.KayitTarihi = DateTime.Now;
            veri.Durum = true;
            db.Kullanicilar.Add(veri);
            db.SaveChanges();
            MessageBox.Show("Yönetici hesabı oluşturuldu");
        }
    }
}
