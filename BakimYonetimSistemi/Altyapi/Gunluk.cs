using System;
using System.IO;
using System.Web;
using System.Web.Hosting;

namespace BakimYonetimSistemi.Altyapi
{
    /// <summary>
    /// İşlem günlüğü (veritabanı) ve hata günlüğü (App_Data/Loglar).
    /// Hata ayrıntıları kullanıcıya gösterilmez, yalnızca dosyaya yazılır.
    /// </summary>
    public static class Gunluk
    {
        private static readonly object Kilit = new object();

        public static string IpAdresi
        {
            get
            {
                var ctx = HttpContext.Current;
                if (ctx == null) return null;
                string ip = ctx.Request.UserHostAddress;
                return ip != null && ip.Length > 45 ? ip.Substring(0, 45) : ip;
            }
        }

        /// <summary>Güvenlik/KVKK açısından önemli bir işlemi veritabanına kaydeder.</summary>
        public static void Islem(string islem, string detay = null, int? kullaniciId = null, string kullaniciAdi = null)
        {
            try
            {
                var k = Oturum.Kullanici;
                if (kullaniciId == null && k != null) kullaniciId = k.KullaniciId;
                if (kullaniciAdi == null && k != null) kullaniciAdi = k.KullaniciAdi;
                if (detay != null && detay.Length > 500) detay = detay.Substring(0, 500);

                Veritabani.Calistir(
                    "INSERT INTO ISLEM_KAYITLARI (KULLANICI_ID, KULLANICI_ADI, ISLEM, DETAY, IP_ADRESI) VALUES (@k, @ka, @i, @d, @ip)",
                    "@k", kullaniciId, "@ka", kullaniciAdi, "@i", islem, "@d", detay, "@ip", IpAdresi);
            }
            catch (Exception ex)
            {
                Hata(ex, "İşlem günlüğü yazılamadı");
            }
        }

        public static void Hata(Exception ex, string baglam = null)
        {
            try
            {
                string klasor = HostingEnvironment.MapPath("~/App_Data/Loglar");
                if (klasor == null) return;
                Directory.CreateDirectory(klasor);
                string dosya = Path.Combine(klasor, "hata-" + DateTime.Now.ToString("yyyy-MM-dd") + ".log");

                string url = HttpContext.Current != null ? HttpContext.Current.Request.RawUrl : "-";
                string metin = string.Format("[{0:HH:mm:ss}] {1} | URL: {2}{3}{4}{3}{3}",
                    DateTime.Now, baglam ?? "Hata", url, Environment.NewLine, ex);

                lock (Kilit)
                    File.AppendAllText(dosya, metin);
            }
            catch
            {
                // Günlük yazılamazsa uygulamanın çalışması engellenmez
            }
        }
    }
}
