using System;
using System.Collections.Generic;
using System.Data;

namespace BakimYonetimSistemi.Altyapi
{
    /// <summary>
    /// Site içi bildirimler (üst bardaki zil simgesi).
    /// Arıza oluşturma, atama, durum değişikliği gibi olaylarda ilgili kişilere bildirim düşer.
    /// </summary>
    public static class Bildirim
    {
        public static void Gonder(int kullaniciId, int? talepId, string mesaj)
        {
            if (Oturum.Kullanici != null && Oturum.Kullanici.KullaniciId == kullaniciId)
                return; // Kişi kendi yaptığı işlem için bildirim almaz

            try
            {
                Veritabani.Calistir(
                    "INSERT INTO BILDIRIMLER (KULLANICI_ID, IS_TALEBI_ID, MESAJ) VALUES (@k, @t, @m)",
                    "@k", kullaniciId, "@t", talepId, "@m", mesaj.Length > 500 ? mesaj.Substring(0, 500) : mesaj);
            }
            catch (Exception ex)
            {
                Gunluk.Hata(ex, "Bildirim gönderilemedi");
            }
        }

        public static void Gonder(IEnumerable<int> kullaniciIdleri, int? talepId, string mesaj)
        {
            var gonderilen = new HashSet<int>();
            foreach (int id in kullaniciIdleri)
                if (gonderilen.Add(id))
                    Gonder(id, talepId, mesaj);
        }

        /// <summary>Belirli roldeki tüm aktif kullanıcıların ID'leri.</summary>
        public static List<int> RoldekiKullanicilar(int rolId)
        {
            var liste = new List<int>();
            foreach (DataRow r in Veritabani.Tablo(
                "SELECT KULLANICI_ID FROM KULLANICI WHERE ROL_ID = @r AND KAYIT_DURUM = 1", "@r", rolId).Rows)
                liste.Add(Convert.ToInt32(r[0]));
            return liste;
        }

        /// <summary>Şifremi unuttum talebinde şeflere giden bildirimin sabit ön eki.</summary>
        public const string SifreTalebiOnEki = "Şifre sıfırlama talebi – ";

        public static string SifreTalebiMesajBasi(string kullaniciAdi)
        {
            return SifreTalebiOnEki + kullaniciAdi + ":";
        }

        /// <summary>Mesaj bir şifre sıfırlama talebiyse ilgili kullanıcı adını döndürür, değilse null.</summary>
        public static string SifreTalebiKullanicisi(string mesaj)
        {
            if (mesaj == null || !mesaj.StartsWith(SifreTalebiOnEki, StringComparison.Ordinal)) return null;
            int son = mesaj.IndexOf(':', SifreTalebiOnEki.Length);
            return son > SifreTalebiOnEki.Length ? mesaj.Substring(SifreTalebiOnEki.Length, son - SifreTalebiOnEki.Length) : null;
        }

        /// <summary>Kullanıcıya geçici şifre verilince, o kullanıcı için şeflere gelmiş talep bildirimleri okundu yapılır.</summary>
        public static void SifreTalepleriniKapat(string kullaniciAdi)
        {
            string p = SifreTalebiMesajBasi(kullaniciAdi);
            Veritabani.Calistir("UPDATE BILDIRIMLER SET OKUNDU = 1 WHERE OKUNDU = 0 AND LEFT(MESAJ, LEN(@p)) = @p", "@p", p);
        }

        public static int OkunmamisSayisi(int kullaniciId)
        {
            return Convert.ToInt32(Veritabani.Deger(
                "SELECT COUNT(*) FROM BILDIRIMLER WHERE KULLANICI_ID = @k AND OKUNDU = 0", "@k", kullaniciId));
        }
    }
}
