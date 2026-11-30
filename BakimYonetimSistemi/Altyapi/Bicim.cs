using System;
using System.Globalization;
using System.Web;

namespace BakimYonetimSistemi.Altyapi
{
    /// <summary>Ekranlarda kullanılan tarih, metin ve rozet biçimlendirmeleri.</summary>
    public static class Bicim
    {
        private static readonly CultureInfo Tr = new CultureInfo("tr-TR");

        public static string Tarih(object deger)
        {
            if (deger == null || deger == DBNull.Value) return "-";
            return Convert.ToDateTime(deger).ToString("dd.MM.yyyy", Tr);
        }

        public static string TarihSaat(object deger)
        {
            if (deger == null || deger == DBNull.Value) return "-";
            return Convert.ToDateTime(deger).ToString("dd.MM.yyyy HH:mm", Tr);
        }

        /// <summary>"3 saat önce" gibi göreli zaman.</summary>
        public static string Gecen(object deger)
        {
            if (deger == null || deger == DBNull.Value) return "-";
            var fark = DateTime.Now - Convert.ToDateTime(deger);
            if (fark.TotalMinutes < 1) return "az önce";
            if (fark.TotalMinutes < 60) return (int)fark.TotalMinutes + " dk önce";
            if (fark.TotalHours < 24) return (int)fark.TotalHours + " saat önce";
            if (fark.TotalDays < 30) return (int)fark.TotalDays + " gün önce";
            return TarihSaat(deger);
        }

        public static string Html(object deger)
        {
            if (deger == null || deger == DBNull.Value) return "";
            return HttpUtility.HtmlEncode(deger.ToString());
        }

        /// <summary>Çok satırlı metni güvenli şekilde HTML'e çevirir (satır sonları korunur).</summary>
        public static string Paragraf(object deger)
        {
            return Html(deger).Replace("\r\n", "\n").Replace("\n", "<br />");
        }

        public static string Kisalt(object deger, int uzunluk)
        {
            if (deger == null || deger == DBNull.Value) return "";
            string s = deger.ToString();
            return Html(s.Length > uzunluk ? s.Substring(0, uzunluk) + "…" : s);
        }

        public static string Oncelik(object deger)
        {
            string o = deger == null || deger == DBNull.Value ? "Normal" : deger.ToString();
            return o == "Acil"
                ? "<span class=\"oncelik-rozet oncelik-acil\"><i class=\"fa-solid fa-bolt\"></i> Acil</span>"
                : "<span class=\"oncelik-rozet oncelik-normal\">Normal</span>";
        }

        public static string Durum(object deger)
        {
            return TalepDurumu.Rozet(deger == null || deger == DBNull.Value ? null : deger.ToString());
        }

        public static string BosIse(object deger, string yerine = "-")
        {
            if (deger == null || deger == DBNull.Value || string.IsNullOrWhiteSpace(deger.ToString())) return yerine;
            return Html(deger);
        }
    }
}
