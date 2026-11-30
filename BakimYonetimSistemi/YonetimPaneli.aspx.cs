using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class YonetimPaneli : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "YONETIM_PANELI"; } }

        private const string Aktif = "T.DURUM NOT IN ('COZULDU','KAPATILDI','IPTAL')";
        private const string AyBasi = "DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            Ozet();
            GunGrafigi();
            DurumDagilimi();
            DikkatGerektirenler();
            PersonelIsYuku();
            Birimler();
        }

        private static int Sayi(object o)
        {
            return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
        }

        private void Ozet()
        {
            DataRow r = Veritabani.Satir(@"
                SELECT
                  SUM(CASE WHEN T.DURUM = 'ACIK' AND T.ATANAN_PERSONEL_ID IS NULL THEN 1 ELSE 0 END) AS ATANMAYI_BEKLEYEN,
                  SUM(CASE WHEN T.ONCELIK_DURUMU = 'Acil' AND " + Aktif + @" THEN 1 ELSE 0 END) AS ACIL,
                  SUM(CASE WHEN T.DURUM IN ('ATANDI','INCELENIYOR','DEVAM_EDIYOR') THEN 1 ELSE 0 END) AS DEVAM,
                  SUM(CASE WHEN T.DURUM = 'DANISMANDA' THEN 1 ELSE 0 END) AS DANISMANDA,
                  SUM(CASE WHEN T.DURUM = 'COZULDU' THEN 1 ELSE 0 END) AS ONAY,
                  SUM(CASE WHEN T.DURUM = 'KAPATILDI' AND T.KAPANIS_TARIHI >= " + AyBasi + @" THEN 1 ELSE 0 END) AS BU_AY,
                  COUNT(*) AS TOPLAM,
                  SUM(CASE WHEN T.DURUM IN ('COZULDU','KAPATILDI') THEN 1 ELSE 0 END) AS COZULEN,
                  AVG(CASE WHEN T.COZUM_TARIHI IS NOT NULL THEN CAST(DATEDIFF(MINUTE, T.OLUSTURMA_TARIHI, T.COZUM_TARIHI) AS FLOAT) END) AS ORT_DK
                FROM TALEPLER T WHERE T.KAYIT_DURUMU = 1");

            litAtanmayiBekleyen.Text = Sayi(r["ATANMAYI_BEKLEYEN"]).ToString();
            litAcil.Text = Sayi(r["ACIL"]).ToString();
            litDevamEden.Text = Sayi(r["DEVAM"]).ToString();
            litDanismanda.Text = Sayi(r["DANISMANDA"]).ToString();
            litOnayBekleyen.Text = Sayi(r["ONAY"]).ToString();
            litBuAyKapatilan.Text = Sayi(r["BU_AY"]).ToString();
            litToplamKayit.Text = Sayi(r["TOPLAM"]).ToString();
            litCozulenToplam.Text = Sayi(r["COZULEN"]).ToString();
            litOrtalamaSure.Text = Sure(r["ORT_DK"]);
        }

        /// <summary>Dakika cinsinden süreyi okunur metne çevirir.</summary>
        public static string Sure(object dakika)
        {
            if (dakika == null || dakika == DBNull.Value) return "-";
            double dk = Convert.ToDouble(dakika);
            if (dk < 60) return Math.Round(dk) + " dk";
            if (dk < 60 * 24)
            {
                int sa = (int)(dk / 60);
                int kalan = (int)(dk % 60);
                return sa + " sa" + (kalan > 0 ? " " + kalan + " dk" : "");
            }
            int gun = (int)(dk / (60 * 24));
            int saat = (int)((dk % (60 * 24)) / 60);
            return gun + " gün" + (saat > 0 ? " " + saat + " sa" : "");
        }

        private void GunGrafigi()
        {
            var sayilar = new Dictionary<DateTime, int>();
            foreach (DataRow r in Veritabani.Tablo(@"
                SELECT CAST(OLUSTURMA_TARIHI AS DATE) AS GUN, COUNT(*) AS ADET FROM TALEPLER
                WHERE KAYIT_DURUMU = 1 AND OLUSTURMA_TARIHI >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
                GROUP BY CAST(OLUSTURMA_TARIHI AS DATE)").Rows)
                sayilar[Convert.ToDateTime(r["GUN"]).Date] = Sayi(r["ADET"]);

            int enBuyuk = 1;
            foreach (int v in sayilar.Values) enBuyuk = Math.Max(enBuyuk, v);

            var tr = new CultureInfo("tr-TR");
            var sb = new StringBuilder();
            for (int i = 6; i >= 0; i--)
            {
                DateTime gun = DateTime.Today.AddDays(-i);
                int adet;
                sayilar.TryGetValue(gun, out adet);
                int yuzde = (int)Math.Round(adet * 100.0 / enBuyuk);
                sb.AppendFormat(
                    "<div class=\"sutun\" title=\"{0:dd.MM.yyyy}: {1} arıza\"><b>{1}</b><span style=\"height:{2}%\"></span><small>{3}</small></div>",
                    gun, adet, Math.Max(yuzde, 2), i == 0 ? "Bugün" : gun.ToString("ddd", tr));
            }
            litGunGrafigi.Text = sb.ToString();
        }

        private void DurumDagilimi()
        {
            var sayilar = new Dictionary<string, int>();
            int toplam = 0;
            foreach (DataRow r in Veritabani.Tablo(
                "SELECT DURUM, COUNT(*) AS ADET FROM TALEPLER WHERE KAYIT_DURUMU = 1 GROUP BY DURUM").Rows)
            {
                sayilar[r["DURUM"].ToString()] = Sayi(r["ADET"]);
                toplam += Sayi(r["ADET"]);
            }

            if (toplam == 0)
            {
                litDurumDagilimi.Text = "<p class=\"text-muted mb-0\">Henüz arıza kaydı bulunmuyor.</p>";
                return;
            }

            var renkler = new Dictionary<string, string>
            {
                { TalepDurumu.Acik, "#2563eb" }, { TalepDurumu.Atandi, "#4f46e5" }, { TalepDurumu.Inceleniyor, "#d97706" },
                { TalepDurumu.DevamEdiyor, "#ea580c" }, { TalepDurumu.Danismanda, "#7c3aed" }, { TalepDurumu.Cozuldu, "#16a34a" },
                { TalepDurumu.Kapatildi, "#475569" }, { TalepDurumu.Iptal, "#94a3b8" }
            };

            var sb = new StringBuilder();
            foreach (string d in TalepDurumu.Tumu)
            {
                int adet;
                sayilar.TryGetValue(d, out adet);
                int yuzde = (int)Math.Round(adet * 100.0 / toplam);
                sb.AppendFormat(
                    "<div class=\"cubuk-satir\"><span>{0}</span><div class=\"cubuk\"><span style=\"width:{1}%;background:{2}\"></span></div><strong class=\"text-end\">{3}</strong></div>",
                    Bicim.Html(TalepDurumu.Ad(d)), yuzde, renkler[d], adet);
            }
            litDurumDagilimi.Text = sb.ToString();
        }

        private void DikkatGerektirenler()
        {
            DataTable dt = Veritabani.Tablo(@"
                SELECT TOP 8 T.IS_TALEBI_ID, T.IS_TALEP_NO, T.ACIKLAMA, T.ONCELIK_DURUMU, T.DURUM, T.OLUSTURMA_TARIHI, B.Birim_adi
                FROM TALEPLER T LEFT JOIN BIRIMLER B ON B.Birim_id = T.TALEP_EDILEN_BIRIM_ID
                WHERE T.KAYIT_DURUMU = 1 AND (
                      (T.DURUM = 'ACIK' AND T.ATANAN_PERSONEL_ID IS NULL AND T.OLUSTURMA_TARIHI < DATEADD(HOUR, -24, GETDATE()))
                   OR (T.ONCELIK_DURUMU = 'Acil' AND " + Aktif + @"))
                ORDER BY CASE WHEN T.ONCELIK_DURUMU = 'Acil' THEN 1 ELSE 0 END DESC, T.OLUSTURMA_TARIHI");

            if (dt.Rows.Count == 0)
            {
                litDikkat.Text = "<div class=\"bos-durum py-4\"><i class=\"fa-solid fa-circle-check d-block text-success\"></i>Şu anda dikkat gerektiren bir kayıt yok.</div>";
                return;
            }

            var sb = new StringBuilder("<div class=\"talep-listesi\">");
            foreach (DataRow r in dt.Rows)
            {
                bool acil = Convert.ToString(r["ONCELIK_DURUMU"]) == "Acil";
                sb.AppendFormat(
                    "<a class=\"talep-satir{0}\" href=\"{1}\"><span class=\"no\">{2}</span><span class=\"rozetler\">{3}{4}</span>" +
                    "<span class=\"aciklama\">{5}</span><span class=\"meta\"><span><i class=\"fa-solid fa-building\"></i> {6}</span>" +
                    "<span><i class=\"fa-regular fa-clock\"></i> {7}</span></span></a>",
                    acil ? " acil" : "", ResolveUrl("~/ArizaTalepDetay?id=" + r["IS_TALEBI_ID"]),
                    Bicim.Html(r["IS_TALEP_NO"]), Bicim.Oncelik(r["ONCELIK_DURUMU"]), Bicim.Durum(r["DURUM"]),
                    Bicim.Kisalt(r["ACIKLAMA"], 110), Bicim.BosIse(r["Birim_adi"]), Bicim.Gecen(r["OLUSTURMA_TARIHI"]));
            }
            sb.Append("</div>");
            litDikkat.Text = sb.ToString();
        }

        private void PersonelIsYuku()
        {
            DataTable dt = Veritabani.Tablo(@"
                SELECT K.KULLANICI_ID, K.ADI + ' ' + K.SOYADI AS AD,
                  (SELECT COUNT(*) FROM TALEPLER T WHERE T.KAYIT_DURUMU = 1 AND T.ATANAN_PERSONEL_ID = K.KULLANICI_ID
                      AND T.DURUM IN ('ATANDI','INCELENIYOR','DEVAM_EDIYOR','DANISMANDA')) AS AKTIF,
                  (SELECT COUNT(*) FROM TALEPLER T WHERE T.KAYIT_DURUMU = 1 AND T.ATANAN_PERSONEL_ID = K.KULLANICI_ID
                      AND T.COZUM_TARIHI >= " + AyBasi + @") AS BU_AY,
                  (SELECT AVG(CAST(DATEDIFF(MINUTE, T.OLUSTURMA_TARIHI, T.COZUM_TARIHI) AS FLOAT)) FROM TALEPLER T
                      WHERE T.KAYIT_DURUMU = 1 AND T.ATANAN_PERSONEL_ID = K.KULLANICI_ID AND T.COZUM_TARIHI IS NOT NULL) AS ORT_DK
                FROM KULLANICI K
                WHERE K.ROL_ID = @rol AND K.KAYIT_DURUM = 1
                ORDER BY AKTIF DESC, AD", "@rol", Roller.BakimPersoneli);

            if (dt.Rows.Count == 0)
            {
                litPersonel.Text = "<div class=\"bos-durum py-4\"><i class=\"fa-solid fa-user-plus d-block\"></i>Henüz bakım onarım personeli eklenmemiş.</div>";
                return;
            }

            var sb = new StringBuilder(
                "<div class=\"table-responsive\"><table class=\"table tablo\"><thead><tr>" +
                "<th>Personel</th><th class=\"text-center\">Aktif İş</th><th class=\"text-center\">Bu Ay Çözülen</th><th class=\"text-end\">Ort. Süre</th>" +
                "</tr></thead><tbody>");
            foreach (DataRow r in dt.Rows)
            {
                int aktif = Sayi(r["AKTIF"]);
                string rozet = aktif >= 5 ? "oncelik-acil" : aktif > 0 ? "durum-inceleniyor" : "oncelik-normal";
                sb.AppendFormat(
                    "<tr><td class=\"fw-semibold\">{0}</td><td class=\"text-center\"><span class=\"durum-rozet {1}\">{2}</span></td>" +
                    "<td class=\"text-center\">{3}</td><td class=\"text-end\">{4}</td></tr>",
                    Bicim.Html(r["AD"]), rozet, aktif, Sayi(r["BU_AY"]), Sure(r["ORT_DK"]));
            }
            sb.Append("</tbody></table></div>");
            litPersonel.Text = sb.ToString();
        }

        private void Birimler()
        {
            DataTable dt = Veritabani.Tablo(@"
                SELECT TOP 5 B.Birim_adi, COUNT(*) AS ADET
                FROM TALEPLER T INNER JOIN BIRIMLER B ON B.Birim_id = T.TALEP_EDILEN_BIRIM_ID
                WHERE T.KAYIT_DURUMU = 1
                GROUP BY B.Birim_id, B.Birim_adi
                ORDER BY ADET DESC");

            if (dt.Rows.Count == 0)
            {
                litBirimler.Text = "<p class=\"text-muted mb-0\">Henüz veri yok.</p>";
                return;
            }

            int enBuyuk = Math.Max(1, Sayi(dt.Rows[0]["ADET"]));
            var sb = new StringBuilder();
            foreach (DataRow r in dt.Rows)
            {
                int adet = Sayi(r["ADET"]);
                sb.AppendFormat(
                    "<div class=\"cubuk-satir\"><span class=\"text-truncate\">{0}</span><div class=\"cubuk\"><span style=\"width:{1}%;background:#e53935\"></span></div><strong class=\"text-end\">{2}</strong></div>",
                    Bicim.Html(r["Birim_adi"]), (int)Math.Round(adet * 100.0 / enBuyuk), adet);
            }
            litBirimler.Text = sb.ToString();
        }
    }
}
