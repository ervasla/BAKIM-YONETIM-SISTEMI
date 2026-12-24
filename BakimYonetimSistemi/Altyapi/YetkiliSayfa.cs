using System;
using System.Web;
using System.Web.UI;

namespace BakimYonetimSistemi.Altyapi
{
    /// <summary>
    /// Giriş gerektiren tüm sayfalar bu sınıftan türetilir.
    /// - Oturum yoksa giriş sayfasına yönlendirir.
    /// - İlk girişte şifre değişikliğini ve KVKK aydınlatma onayını zorunlu kılar.
    /// - Kullanıcının rolünün bu ekrana yetkisi yoksa erişimi engeller.
    /// - Form gönderimlerini oturuma bağlayarak CSRF saldırılarını önler.
    /// </summary>
    public abstract class YetkiliSayfa : Page
    {
        /// <summary>EKRANLAR tablosundaki EKRAN_KODU. Boş bırakılırsa yalnızca giriş kontrolü yapılır.</summary>
        protected abstract string EkranKodu { get; }

        /// <summary>Şifre değiştirme ve KVKK onay sayfaları kendi içinde yönlendirme döngüsüne girmemek için true döner.</summary>
        protected virtual bool OnKosulSayfasi { get { return false; } }

        protected OturumKullanicisi Kullanici { get { return Oturum.Kullanici; } }

        // [YETKİLENDİRME - RBAC] Sayfa açılmadan önce oturum, şifre değişimi, KVKK onayı ve rol yetkisini denetler
        protected override void OnInit(EventArgs e)
        {
            // Liste ve detay sayfaları geri tuşuyla önbellekten açılınca atama gibi
            // son değişiklikler eski haliyle görünür. Her istek sunucudan gelsin.
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            Response.Cache.SetRevalidation(HttpCacheRevalidation.AllCaches);

            var k = Oturum.Kullanici;
            if (k == null)
            {
                Yonlendir("~/Giris?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl));
                return;
            }

            // Şef tarafından pasife alınan kullanıcının açık oturumu hemen sonlandırılır
            object aktif = Veritabani.Deger("SELECT KAYIT_DURUM FROM KULLANICI WHERE KULLANICI_ID = @id", "@id", k.KullaniciId);
            if (aktif == null || !Convert.ToBoolean(aktif))
            {
                Oturum.Bitir();
                Yonlendir("~/Giris");
                return;
            }

            if (!OnKosulSayfasi)
            {
                if (k.SifreDegismeli) { Yonlendir("~/SifreDegistir"); return; }
                if (!k.KvkkOnayli) { Yonlendir("~/KvkkOnay"); return; }
            }

            if (!string.IsNullOrEmpty(EkranKodu) && !Yetki.ErisimVar(k.RolId, EkranKodu))
            {
                Gunluk.Islem("YETKISIZ_ERISIM", "Ekran: " + EkranKodu);
                Yonlendir("~/Ozetim?yetki=yok");
                return;
            }

            // [GÜVENLİK - CSRF & ÖNBELLEK] Form gönderimlerini oturuma bağlar ve geri tuşunda eski veriyi engeller
            ViewStateUserKey = Session.SessionID;
            Response.Cache.SetCacheability(HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));
            KullaniciTemizligi.SuresiDolanlariSil();
            TalepTemizligi.SuresiDolanIptalleriSil();
            base.OnInit(e);
        }

        /// <summary>
        /// Yönlendirir ve isteği sonlandırır. try/catch bloğu içinde çağrılmamalıdır
        /// (ASP.NET isteği sonlandırırken ThreadAbortException fırlatır).
        /// </summary>
        protected void Yonlendir(string url)
        {
            Response.Redirect(url, true);
        }

        /// <summary>Master sayfadaki bildirim alanında mesaj gösterir.</summary>
        protected void Mesaj(string metin, MesajTuru tur = MesajTuru.Basari)
        {
            var master = Master as Site;
            if (master != null) master.MesajGoster(metin, tur);
        }

        /// <summary>Bir sonraki sayfada gösterilecek mesaj (yönlendirme sonrası).</summary>
        protected void SonrakiSayfadaMesaj(string metin, MesajTuru tur = MesajTuru.Basari)
        {
            Session["BekleyenMesaj"] = metin;
            Session["BekleyenMesajTuru"] = tur;
        }

        protected int SorguId(string ad = "id")
        {
            int id;
            return int.TryParse(Request.QueryString[ad], out id) ? id : 0;
        }
    }

    public enum MesajTuru { Basari, Hata, Uyari, Bilgi }
}
