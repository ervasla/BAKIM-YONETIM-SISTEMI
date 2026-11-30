using System;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class Site : MasterPage
    {
        protected string SayfaBasligi { get; private set; }

        // PreRender: sayfadaki buton olaylarından sonra çalışır, böylece sayaç ve mesajlar güncel olur
        protected void Page_PreRender(object sender, EventArgs e)
        {
            var k = Oturum.Kullanici;
            if (k == null) return;

            SayfaBasligi = Page.Title;
            Page.Title = Page.Title + " | Bakım Onarım";

            litAdSoyad.Text = HttpUtility.HtmlEncode(k.AdSoyad);
            litRol.Text = HttpUtility.HtmlEncode(k.RolAdi);
            litBasharf.Text = HttpUtility.HtmlEncode(k.Basharfler);

            int okunmamis = Bildirim.OkunmamisSayisi(k.KullaniciId);
            litBildirimSayaci.Text = okunmamis > 0
                ? "<span class=\"sayac\">" + (okunmamis > 99 ? "99+" : okunmamis.ToString()) + "</span>"
                : "";

            MenuOlustur(k);
            AltGezinmeOlustur(k);

            // Önceki sayfadan aktarılan mesaj (ör. kayıt sonrası yönlendirme)
            if (Session["BekleyenMesaj"] != null)
            {
                MesajGoster(Session["BekleyenMesaj"].ToString(), (MesajTuru)Session["BekleyenMesajTuru"]);
                Session.Remove("BekleyenMesaj");
                Session.Remove("BekleyenMesajTuru");
            }
            if (Request.QueryString["yetki"] == "yok" && !IsPostBack)
                MesajGoster("Bu ekrana erişim yetkiniz bulunmuyor.", MesajTuru.Uyari);
        }

        private string AktifSayfa
        {
            get
            {
                string yol = Request.AppRelativeCurrentExecutionFilePath ?? "";
                if (yol.EndsWith(".aspx", StringComparison.OrdinalIgnoreCase))
                    yol = yol.Substring(0, yol.Length - 5);
                return yol;
            }
        }

        private void MenuOlustur(OturumKullanicisi k)
        {
            var sb = new StringBuilder();
            string aktifGrup = null;
            foreach (var ekran in Yetki.RolEkranlari(k.RolId).Where(x => x.MenudeGoster))
            {
                if (ekran.Grup != aktifGrup && ekran.Grup != "Genel")
                    sb.AppendFormat("<div class=\"menu-grup\">{0}</div>", HttpUtility.HtmlEncode(ekran.Grup));
                aktifGrup = ekran.Grup;

                bool aktif = string.Equals(ekran.Url, AktifSayfa, StringComparison.OrdinalIgnoreCase);
                sb.AppendFormat("<a class=\"menu-baglanti{0}\" href=\"{1}\"><i class=\"fa-solid {2}\"></i><span>{3}</span></a>",
                    aktif ? " aktif" : "", ResolveUrl(ekran.Url),
                    HttpUtility.HtmlAttributeEncode(ekran.Ikon), HttpUtility.HtmlEncode(ekran.Ad));
            }
            litMenu.Text = sb.ToString();
        }

        /// <summary>Telefonda alt çubukta role göre en sık kullanılan 3 ekran gösterilir.</summary>
        private void AltGezinmeOlustur(OturumKullanicisi k)
        {
            string[] kodlar;
            if (k.SefMi) kodlar = new[] { "YONETIM_PANELI", "ARIZA_BILDIR", "TUM_ARIZALAR" };
            else if (k.BakimPersoneliMi) kodlar = new[] { "GELEN_ARIZALAR", "ARIZA_BILDIR", "ISLERIM" };
            else if (k.DanismanMi) kodlar = new[] { "ANASAYFA", "DANISMAN_ISLERIM", "BILDIRIMLER" };
            else kodlar = new[] { "ANASAYFA", "ARIZA_BILDIR", "TALEPLERIM" };

            var ekranlar = Yetki.RolEkranlari(k.RolId);
            var sb = new StringBuilder();
            foreach (string kod in kodlar)
            {
                var e = ekranlar.FirstOrDefault(x => x.Kod == kod);
                if (e == null) continue;
                bool birincil = kod == "ARIZA_BILDIR" || kod == "DANISMAN_ISLERIM";
                bool aktif = string.Equals(e.Url, AktifSayfa, StringComparison.OrdinalIgnoreCase);
                string kisaAd = KisaAd(kod, e.Ad);
                sb.AppendFormat("<a href=\"{0}\" class=\"{1}\"><i class=\"fa-solid {2}\"></i><span>{3}</span></a>",
                    ResolveUrl(e.Url), (birincil ? "birincil " : "") + (aktif ? "aktif" : ""),
                    HttpUtility.HtmlAttributeEncode(e.Ikon), HttpUtility.HtmlEncode(kisaAd));
            }
            litAltGezinme.Text = sb.ToString();
        }

        private static string KisaAd(string kod, string ad)
        {
            switch (kod)
            {
                case "YONETIM_PANELI": return "Panel";
                case "ARIZA_BILDIR": return "Bildir";
                case "TUM_ARIZALAR": return "Arızalar";
                case "GELEN_ARIZALAR": return "Gelenler";
                case "ISLERIM": return "İşlerim";
                case "TALEPLERIM": return "Kayıtlarım";
                case "DANISMAN_ISLERIM": return "İşlerim";
                case "ANASAYFA": return "Ana Sayfa";
                default: return ad;
            }
        }

        public void MesajGoster(string metin, MesajTuru tur)
        {
            string css, ikon;
            switch (tur)
            {
                case MesajTuru.Hata: css = "alert-danger"; ikon = "fa-circle-exclamation"; break;
                case MesajTuru.Uyari: css = "alert-warning"; ikon = "fa-triangle-exclamation"; break;
                case MesajTuru.Bilgi: css = "alert-info"; ikon = "fa-circle-info"; break;
                default: css = "alert-success"; ikon = "fa-circle-check"; break;
            }
            litMesaj.Text += string.Format(
                "<div class=\"alert {0} alert-dismissible fade show d-flex gap-2\" role=\"alert\">" +
                "<i class=\"fa-solid {1} mt-1\"></i><div>{2}</div>" +
                "<button type=\"button\" class=\"btn-close\" data-bs-dismiss=\"alert\" aria-label=\"Kapat\"></button></div>",
                css, ikon, HttpUtility.HtmlEncode(metin));
        }

        protected void lnkCikis_Click(object sender, EventArgs e)
        {
            Gunluk.Islem("CIKIS", "Kullanıcı çıkış yaptı");
            Oturum.Bitir();
            Response.Redirect("~/Giris?cikis=1", true);
        }
    }
}
