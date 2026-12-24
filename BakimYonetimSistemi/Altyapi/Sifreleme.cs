using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace BakimYonetimSistemi.Altyapi
{
    /// <summary>
    /// Şifreler geri döndürülemez biçimde PBKDF2-SHA256 ile özetlenir.
    /// Veritabanında yalnızca "PBKDF2-SHA256$tur$tuz$ozet" biçimindeki metin saklanır;
    /// sistem yöneticisi dahil hiç kimse kullanıcının şifresini göremez.
    /// </summary>
    public static class Sifreleme
    {
        private const string Onek = "PBKDF2-SHA256";
        private const int TurSayisi = 100000;
        private const int TuzUzunlugu = 16;
        private const int OzetUzunlugu = 32;

        // [GÜVENLİK - ŞİFRE ÖZETLEME] 16 byte rastgele salt ile 100.000 tur PBKDF2-SHA256 uygular (düz metin saklanmaz)
        public static string Ozetle(string sifre)
        {
            byte[] tuz = new byte[TuzUzunlugu];
            using (var rng = RandomNumberGenerator.Create())
                rng.GetBytes(tuz);

            byte[] ozet;
            using (var kdf = new Rfc2898DeriveBytes(sifre, tuz, TurSayisi, HashAlgorithmName.SHA256))
                ozet = kdf.GetBytes(OzetUzunlugu);

            return string.Join("$", Onek, TurSayisi, Convert.ToBase64String(tuz), Convert.ToBase64String(ozet));
        }

        // [GÜVENLİK - DOĞRULAMA] Kayıtlı tuz ve tur sayısıyla özeti yeniden hesaplayıp karşılaştırır
        public static bool Dogrula(string sifre, string kayitliOzet)
        {
            if (string.IsNullOrEmpty(sifre) || string.IsNullOrEmpty(kayitliOzet))
                return false;

            string[] parcalar = kayitliOzet.Split('$');
            if (parcalar.Length != 4 || parcalar[0] != Onek)
                return false;

            int tur;
            if (!int.TryParse(parcalar[1], out tur))
                return false;

            byte[] tuz = Convert.FromBase64String(parcalar[2]);
            byte[] beklenen = Convert.FromBase64String(parcalar[3]);

            byte[] hesaplanan;
            using (var kdf = new Rfc2898DeriveBytes(sifre, tuz, tur, HashAlgorithmName.SHA256))
                hesaplanan = kdf.GetBytes(beklenen.Length);

            return SabitSureliKarsilastir(beklenen, hesaplanan);
        }

        // Zamanlama saldırılarına karşı her baytı karşılaştırır
        private static bool SabitSureliKarsilastir(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int fark = 0;
            for (int i = 0; i < a.Length; i++)
                fark |= a[i] ^ b[i];
            return fark == 0;
        }

        /// <summary>Şifre kuralı: en az 8 karakter, büyük harf, küçük harf ve rakam.</summary>
        public static string KuralHatasi(string sifre)
        {
            if (string.IsNullOrEmpty(sifre) || sifre.Length < 8)
                return "Şifre en az 8 karakter olmalıdır.";
            if (!Regex.IsMatch(sifre, "[A-ZÇĞİÖŞÜ]"))
                return "Şifre en az bir büyük harf içermelidir.";
            if (!Regex.IsMatch(sifre, "[a-zçğıöşü]"))
                return "Şifre en az bir küçük harf içermelidir.";
            if (!Regex.IsMatch(sifre, "[0-9]"))
                return "Şifre en az bir rakam içermelidir.";
            return null;
        }
    }
}
