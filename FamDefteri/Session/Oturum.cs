using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FamDefteri.Session
{
    public static class Oturum
    {
        public static int kullaniciID;
        public static int firmaID;
        public static int rolID;
        public static string kullaniciAdi;
        public static string Ad;
        public static string Soyad;
        public static string rolAdi;
        public static void Temizle()
        {
            kullaniciID = 0;
            firmaID = 0;
            rolID = 0;
            kullaniciAdi = "";
            Ad = "";
            Soyad = "";
            rolAdi = "";
        }
    }
}
