using System;
using System.Data;
using System.Text;
using System.Web.UI;

namespace BakimYonetimSistemi.Altyapi
{
    /// <summary>
    /// Birimler, Ekipmanlar ve Arıza Kodları sayfalarında sayı rozetlerine tıklandığında
    /// sayfa içi modalda gösterilecek özet tabloları üretir.
    /// </summary>
    public static class TanimDetay
    {
        public static string EkipmanTablosuHtml(int birimId)
        {
            DataTable dt = Veritabani.Tablo(@"
                SELECT Ekipman_kodu, Ekipman_adi, Konum, Kayit_durum
                FROM EKIPMANLAR
                WHERE Birim_id = @b
                ORDER BY Kayit_durum DESC, Ekipman_kodu", "@b", birimId);

            if (dt.Rows.Count == 0)
                return "<p class=\"text-muted mb-0\">Bu birime bağlı ekipman bulunmuyor.</p>";

            var sb = new StringBuilder();
            sb.Append("<div class=\"table-responsive\"><table class=\"table table-sm tablo mb-0\">");
            sb.Append("<thead><tr><th>Kod</th><th>Ekipman Adı</th><th>Konum</th><th>Durum</th></tr></thead><tbody>");
            foreach (DataRow r in dt.Rows)
            {
                bool aktif = Convert.ToBoolean(r["Kayit_durum"]);
                sb.AppendFormat(
                    "<tr class=\"{0}\"><td class=\"fw-bold text-nowrap\">{1}</td><td>{2}</td><td class=\"small text-muted\">{3}</td><td>{4}</td></tr>",
                    aktif ? "" : "pasif",
                    Bicim.Html(r["Ekipman_kodu"]),
                    Bicim.Html(r["Ekipman_adi"]),
                    Bicim.BosIse(r["Konum"]),
                    aktif
                        ? "<span class=\"durum-rozet durum-cozuldu\">Aktif</span>"
                        : "<span class=\"durum-rozet durum-kapatildi\">Pasif</span>");
            }
            sb.Append("</tbody></table></div>");
            return sb.ToString();
        }

        public static string ArizaTablosuHtml(Page sayfa, string whereKosulu, params object[] parametreler)
        {
            DataTable dt = Veritabani.Tablo(@"
                SELECT TOP 50 IS_TALEBI_ID, IS_TALEP_NO, ACIKLAMA, ONCELIK_DURUMU, DURUM, OLUSTURMA_TARIHI
                FROM TALEPLER
                WHERE KAYIT_DURUMU = 1 AND (" + whereKosulu + @")
                ORDER BY OLUSTURMA_TARIHI DESC", parametreler);

            if (dt.Rows.Count == 0)
                return "<p class=\"text-muted mb-0\">Kayıtlı arıza bulunmuyor.</p>";

            var sb = new StringBuilder();
            sb.Append("<div class=\"table-responsive\"><table class=\"table table-sm tablo mb-0\">");
            sb.Append("<thead><tr><th>Kayıt No</th><th>Öncelik</th><th>Durum</th><th>Açıklama</th><th>Tarih</th></tr></thead><tbody>");
            foreach (DataRow r in dt.Rows)
            {
                string url = sayfa.ResolveUrl("~/ArizaTalepDetay?id=" + r["IS_TALEBI_ID"]);
                string aciklama = Convert.ToString(r["ACIKLAMA"]);
                if (aciklama.Length > 90) aciklama = aciklama.Substring(0, 90) + "...";

                sb.AppendFormat(
                    "<tr><td class=\"text-nowrap\"><a href=\"{0}\" class=\"fw-bold text-decoration-none\">{1}</a></td><td>{2}</td><td>{3}</td><td class=\"small\">{4}</td><td class=\"small text-muted text-nowrap\">{5}</td></tr>",
                    url,
                    Bicim.Html(r["IS_TALEP_NO"]),
                    Bicim.Oncelik(r["ONCELIK_DURUMU"]),
                    Bicim.Durum(r["DURUM"]),
                    Bicim.Html(aciklama),
                    Bicim.TarihSaat(r["OLUSTURMA_TARIHI"]));
            }
            sb.Append("</tbody></table></div>");
            if (dt.Rows.Count == 50)
                sb.Append("<div class=\"small text-muted mt-2\">En güncel 50 kayıt gösteriliyor.</div>");
            return sb.ToString();
        }

        public static void ModalAc(Page sayfa)
        {
            string js = "document.addEventListener('DOMContentLoaded',function(){" +
                        "bootstrap.Modal.getOrCreateInstance(document.getElementById('mdlTanimDetay')).show();});";
            sayfa.ClientScript.RegisterStartupScript(sayfa.GetType(), "tanimDetayModal", js, true);
        }
    }
}
