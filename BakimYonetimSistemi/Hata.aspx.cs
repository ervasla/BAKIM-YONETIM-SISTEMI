using System;
using System.Web.UI;

namespace BakimYonetimSistemi
{
    /// <summary>
    /// Kullanıcı dostu hata sayfası. 404 (sayfa bulunamadı), 403 ve 500 (sunucu hatası) durumlarında gösterilir.
    /// Teknik ayrıntılar kullanıcıya gösterilmez; App_Data/Loglar klasörüne yazılır (Global.asax).
    /// </summary>
    public partial class Hata : Page
    {
        protected int Kod { get; private set; }
        protected string Baslik { get; private set; }
        protected string Aciklama { get; private set; }
        protected string Ikon { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            int kod;
            if (!int.TryParse(Request.QueryString["kod"], out kod)) kod = 500;

            switch (kod)
            {
                case 404:
                    Baslik = "Sayfa bulunamadı";
                    Aciklama = "Aradığınız sayfa taşınmış, silinmiş veya adres hatalı yazılmış olabilir.";
                    Ikon = "fa-map-signs";
                    break;
                case 403:
                    Baslik = "Erişim engellendi";
                    Aciklama = "Bu içeriği görüntüleme yetkiniz bulunmuyor.";
                    Ikon = "fa-lock";
                    break;
                default:
                    kod = 500;
                    Baslik = "Beklenmeyen bir hata oluştu";
                    Aciklama = "İşleminiz şu anda tamamlanamadı. Lütfen biraz sonra tekrar deneyin; sorun devam ederse Bakım Onarım Şefi'ne bildirin.";
                    Ikon = "fa-triangle-exclamation";
                    break;
            }

            Kod = kod;
            Title = Baslik + " | Bakım Onarım";
            Response.StatusCode = kod;
            Response.TrySkipIisCustomErrors = true;
        }
    }
}
