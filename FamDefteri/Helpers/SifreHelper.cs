using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace FamDefteri.Helpers
{
    public static class SifreHelper 
    {
        public static string SifreOlustur(string sifre)
        {
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create()) 
            {
                rng.GetBytes(salt);
            }
            using(var pbfdk2=new Rfc2898DeriveBytes(sifre, salt, 600000, HashAlgorithmName.SHA256)) 
            {
                byte[] hash = pbfdk2.GetBytes(32);
                return Convert.ToBase64String(salt)+":"+ Convert.ToBase64String(hash);
            }
        }
        public static bool sifreDogrula(string sifre, string kayitliSifre)
        {
            if (string.IsNullOrEmpty(kayitliSifre))
            {
                return false;
            }
                try
                {
                    string[] parcalar = kayitliSifre.Split(':');

                    if (parcalar.Length != 2)
                        return false;

                    byte[] salt=Convert.FromBase64String(parcalar[0]);
                    byte[] hash=Convert.FromBase64String(parcalar[1]);
                    if(salt.Length!=16 || hash.Length!=32)
                    {
                        return false;
                    }
                    using(var  pbkdf2=new Rfc2898DeriveBytes(sifre, salt, 600000, HashAlgorithmName.SHA256))
                    {
                        byte[] yeniHash=pbkdf2.GetBytes(32);
                        int fark=0;
                        for(int i = 0; i < hash.Length; i++)
                        {
                            fark |= hash[i]^yeniHash[i];
                        }
                    if (fark == 0)
                    {
                        return true;
                    }
                    return false;
                    }
                }
                catch
                {
                    return false;
                }
            }
        }
    }

