using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.Caching;

namespace BakimYonetimSistemi.Altyapi
{
    public class EkranBilgisi
    {
        public string Kod { get; set; }
        public string Ad { get; set; }
        public string Url { get; set; }
        public string Ikon { get; set; }
        public string Grup { get; set; }
        public bool MenudeGoster { get; set; }
    }

    /// <summary>
    /// Rol bazlı ekran yetkileri. Yetkiler Bakım Onarım Şefi tarafından
    /// "Yetki Yönetimi" ekranından belirlenir. Şef rolü her ekrana erişir
    /// (sistemin kilitlenmemesi için bu kural koddan değiştirilemez).
    /// </summary>
    public static class Yetki
    {
        private const string OnbellekOnEki = "RolYetkileri_";

        public static List<EkranBilgisi> RolEkranlari(int rolId)
        {
            string anahtar = OnbellekOnEki + rolId;
            var liste = HttpRuntime.Cache[anahtar] as List<EkranBilgisi>;
            if (liste != null) return liste;

            DataTable dt = rolId == Roller.Sef
                ? Veritabani.Tablo("SELECT * FROM EKRANLAR ORDER BY SIRA")
                : Veritabani.Tablo(@"SELECT E.* FROM EKRANLAR E
                                     INNER JOIN ROL_EKRAN_YETKI Y ON Y.EKRAN_ID = E.EKRAN_ID
                                     WHERE Y.ROL_ID = @r ORDER BY E.SIRA", "@r", rolId);

            liste = new List<EkranBilgisi>();
            foreach (DataRow r in dt.Rows)
            {
                liste.Add(new EkranBilgisi
                {
                    Kod = r["EKRAN_KODU"].ToString(),
                    Ad = r["EKRAN_ADI"].ToString(),
                    Url = r["URL"].ToString(),
                    Ikon = r["IKON"].ToString(),
                    Grup = r["GRUP"].ToString(),
                    MenudeGoster = Convert.ToBoolean(r["MENUDE_GOSTER"])
                });
            }

            HttpRuntime.Cache.Insert(anahtar, liste, null, DateTime.Now.AddMinutes(10), Cache.NoSlidingExpiration);
            return liste;
        }

        public static bool ErisimVar(int rolId, string ekranKodu)
        {
            if (rolId == Roller.Sef) return true;
            foreach (var e in RolEkranlari(rolId))
                if (e.Kod == ekranKodu) return true;
            return false;
        }

        /// <summary>Yetkiler değiştiğinde önbellek temizlenir, yeni yetkiler hemen geçerli olur.</summary>
        public static void OnbellegiTemizle()
        {
            for (int rol = 1; rol <= 4; rol++)
                HttpRuntime.Cache.Remove(OnbellekOnEki + rol);
        }
    }
}
