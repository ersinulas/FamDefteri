using FamDefteri.Session;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FamDefteri.Session;

namespace FamDefteri.Helpers
{
    public static class YetkiHelper
    {
        public static bool YetkisiVar(string modul)
        {
            if (Oturum.kullaniciID == 0)
            {
                return false;
            }
            string rol = Oturum.rolAdi;
            if (rol == "Yonetici")
            {
                return true;
            }
            if (rol == "Muhasebeci")
            {
                return modul == "anaSayfa" || modul == "cari" || modul == "stok" || modul == "satis" || modul == "alis" || modul == "fatura" || modul == "kasa" || modul == "banka" || modul == "geliGider" || modul == "cekSenet" || modul == "rapor";
            }
            if (rol == "Personel")
            {
                return modul == "anaSayfa" || modul == "cari" || modul == "stok";
            }
            if (rol == "Satış Personeli")
            {
                return modul == "anaSayfa" || modul == "cari" || modul == "stok" || modul == "fatura" || modul == "rapor";
            }
            if (rol == "Depo Personeli")
            {
                return modul == "anaSayfa" || modul == "stok";
            }
            return false;

        }
    }
}
