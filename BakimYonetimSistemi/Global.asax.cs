using System;
using System.Web;
using System.Web.Optimization;
using System.Web.Routing;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            KullaniciTemizligi.SuresiDolanlariSil(true);
            TalepTemizligi.OrtakEkipmanlariGarantiEt();
            TalepTemizligi.SuresiDolanIptalleriSil(true);
        }

        void Application_PreSendRequestHeaders(object sender, EventArgs e)
        {
            // Sunucu sürüm bilgisini yanıt başlıklarından kaldır
            var r = HttpContext.Current != null ? HttpContext.Current.Response : null;
            if (r == null) return;
            r.Headers.Remove("Server");
            r.Headers.Remove("X-AspNet-Version");
            r.Headers.Remove("X-Powered-By");
        }

        // [HATA YÖNETİMİ] Yakalanmayan hataları veritabanına (ISLEM_KAYITLARI) loglar ve Hata.aspx'e yönlendirir
        /// <summary>Yakalanmayan hatalar günlüğe yazılır; kullanıcı Hata sayfasına yönlendirilir (Web.config customErrors).</summary>
        void Application_Error(object sender, EventArgs e)
        {
            Exception ex = Server.GetLastError();
            var http = ex as HttpException;
            if (http != null && http.GetHttpCode() == 404) return;
            if (ex != null) Gunluk.Hata(ex.GetBaseException(), "Yakalanmayan hata");
        }
    }
}
