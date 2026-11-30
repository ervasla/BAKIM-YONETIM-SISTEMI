using System;
using System.Data;
using System.Web;

namespace BakimYonetimSistemi.Altyapi
{
    [Serializable]
    public class OturumKullanicisi
    {
        public int KullaniciId { get; set; }
        public string KullaniciAdi { get; set; }
        public string AdSoyad { get; set; }
        public int RolId { get; set; }
        public bool SifreDegismeli { get; set; }
        public bool KvkkOnayli { get; set; }

        public string RolAdi { get { return Roller.Ad(RolId); } }
        public bool SefMi { get { return RolId == Roller.Sef; } }
        public bool BakimPersoneliMi { get { return RolId == Roller.BakimPersoneli; } }
        public bool DanismanMi { get { return RolId == Roller.Danisman; } }
        public bool PersonelMi { get { return RolId == Roller.Personel; } }

        public string Basharfler
        {
            get
            {
                if (string.IsNullOrWhiteSpace(AdSoyad)) return "?";
                string[] p = AdSoyad.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string s = p[0].Substring(0, 1);
                if (p.Length > 1) s += p[p.Length - 1].Substring(0, 1);
                return s.ToUpper(new System.Globalization.CultureInfo("tr-TR"));
            }
        }
    }

    public static class Oturum
    {
        private const string Anahtar = "OturumKullanicisi";

        public static OturumKullanicisi Kullanici
        {
            get
            {
                var ctx = HttpContext.Current;
                if (ctx == null || ctx.Session == null) return null;
                return ctx.Session[Anahtar] as OturumKullanicisi;
            }
        }

        public static bool GirisYapildi { get { return Kullanici != null; } }

        public static void Baslat(DataRow kullanici)
        {
            int id = Convert.ToInt32(kullanici["KULLANICI_ID"]);
            object onay = Veritabani.Deger(
                "SELECT COUNT(*) FROM KVKK_ONAYLARI WHERE KULLANICI_ID = @id AND METIN_SURUMU = @s",
                "@id", id, "@s", Kvkk.MetinSurumu);

            HttpContext.Current.Session[Anahtar] = new OturumKullanicisi
            {
                KullaniciId = id,
                KullaniciAdi = kullanici["KULLANICI_ADI"].ToString(),
                AdSoyad = kullanici["ADI"] + " " + kullanici["SOYADI"],
                RolId = Convert.ToInt32(kullanici["ROL_ID"]),
                SifreDegismeli = Convert.ToBoolean(kullanici["SIFRE_DEGISMELI"]),
                KvkkOnayli = Convert.ToInt32(onay) > 0
            };
        }

        public static void Bitir()
        {
            var ctx = HttpContext.Current;
            ctx.Session.Clear();
            ctx.Session.Abandon();
            // Oturum sabitleme saldırısına karşı oturum çerezini geçersiz kıl
            var cerez = new HttpCookie("ASP.NET_SessionId", "") { Expires = DateTime.Now.AddYears(-1), HttpOnly = true };
            ctx.Response.Cookies.Add(cerez);
        }
    }
}
