using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    /// <summary>
    /// Girişten sonra açılan ana sayfa: solda aktif acil arıza bildirimleri (tarih-saatli),
    /// sağda tesis fotoğraflarından oluşan slayt (otomatik ve elle geçiş).
    /// </summary>
    public partial class Anasayfa : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "ANASAYFA"; } }

        /// <summary>Acil kartına tıklanınca detaya gidilsin mi? (Yalnızca kayıtları yöneten roller)</summary>
        protected bool BaglantiVar
        {
            get { return Kullanici.SefMi || Kullanici.BakimPersoneliMi; }
        }

        protected int AcilSayisi { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            litKullanici.Text = Server.HtmlEncode(Kullanici.AdSoyad);
            litProfilBasharf.Text = Server.HtmlEncode(Kullanici.Basharfler);
            litProfilAdSoyad.Text = Server.HtmlEncode(Kullanici.AdSoyad);
            litProfilRol.Text = Server.HtmlEncode(Kullanici.RolAdi);

            int okunmamis = Bildirim.OkunmamisSayisi(Kullanici.KullaniciId);
            litBildirimSayaci.Text = okunmamis > 0 ? "<span class=\"bildirim-sayaci\">" + okunmamis + "</span>" : "";

            MenuleriOlustur();
            AcilArizalariGetir();
            OzetKartlariniOlustur();
        }

        /// <summary>
        /// Slaytın altındaki dört sayaç. Şef tüm kayıtları, bakım personeli kendine atananları,
        /// danışman kendisine aktarılanları, diğer kullanıcılar kendi bildirdiklerini görür.
        /// </summary>
        private void OzetKartlariniOlustur()
        {
            string kapsam, kosul, liste;
            if (Kullanici.SefMi) { kapsam = "Tüm kayıtlar"; kosul = ""; liste = "~/ArizaTakipListesi"; }
            else if (Kullanici.BakimPersoneliMi) { kapsam = "Size atananlar"; kosul = " AND ATANAN_PERSONEL_ID = @k"; liste = "~/Islerim"; }
            else if (Kullanici.DanismanMi) { kapsam = "Size aktarılanlar"; kosul = " AND DANISMAN_ID = @k"; liste = "~/DanismanIslerim"; }
            else { kapsam = "Bildirdikleriniz"; kosul = " AND OLUSTURAN_ID = @k"; liste = "~/Taleplerim"; }

            DataRow r = Veritabani.Satir(@"
                SELECT ISNULL(SUM(CASE WHEN DURUM NOT IN ('COZULDU','KAPATILDI','IPTAL') THEN 1 ELSE 0 END), 0) AS ACIK,
                       ISNULL(SUM(CASE WHEN CAST(OLUSTURMA_TARIHI AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END), 0) AS BUGUN,
                       ISNULL(SUM(CASE WHEN DURUM IN ('ATANDI','INCELENIYOR','DEVAM_EDIYOR','DANISMANDA') THEN 1 ELSE 0 END), 0) AS DEVAM,
                       ISNULL(SUM(CASE WHEN COZUM_TARIHI >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1) THEN 1 ELSE 0 END), 0) AS COZULEN
                FROM TALEPLER
                WHERE KAYIT_DURUMU = 1" + kosul, "@k", Kullanici.KullaniciId);

            string url = ResolveUrl(liste);
            var sb = new StringBuilder();
            sb.Append(OzetKarti("Açık Talep", r["ACIK"], "fa-folder-open", "mavi", url, kapsam));
            sb.Append(OzetKarti("Bugün Gelen", r["BUGUN"], "fa-calendar-day", "turuncu", url, kapsam));
            sb.Append(OzetKarti("Devam Eden", r["DEVAM"], "fa-screwdriver-wrench", "sari", url, kapsam));
            sb.Append(OzetKarti("Bu Ay Çözülen", r["COZULEN"], "fa-circle-check", "yesil", url, kapsam));
            litOzetKartlar.Text = sb.ToString();
        }

        private static string OzetKarti(string baslik, object sayi, string ikon, string renk, string url, string kapsam)
        {
            return string.Format(
                "<a class=\"ozet-kart {3}\" href=\"{4}\" title=\"{5}\"><i class=\"fa-solid {2}\"></i><div><b>{1}</b><span>{0}</span></div></a>",
                HttpUtility.HtmlEncode(baslik), Convert.ToInt32(sayi), ikon, renk, url, HttpUtility.HtmlAttributeEncode(kapsam));
        }

        private void AcilArizalariGetir()
        {
            // Sonuçlanmamış (kapatılmamış, çözülmemiş, iptal edilmemiş) acil kayıtlar
            DataTable dt = Veritabani.Tablo(@"
                SELECT TOP 30 T.IS_TALEBI_ID, T.IS_TALEP_NO, T.ACIKLAMA, T.KARTLAMA_ACIKLAMASI,
                       T.DURUM, T.OLUSTURMA_TARIHI, T.TALEP_TARIHI, T.TALEP_SAATI,
                       T.EKIPMAN_DURUMU, T.UNITE_DURUMU,
                       B.Birim_adi AS BIRIM_ADI,
                       E.Ekipman_kodu, E.Ekipman_adi, E.Konum AS EKIPMAN_KONUM,
                       A.Ariza_kodu, A.Ariza_adi,
                       (O.ADI + ' ' + O.SOYADI) AS OLUSTURAN_ADI,
                       (P.ADI + ' ' + P.SOYADI) AS ATANAN_ADI
                FROM TALEPLER T
                LEFT JOIN BIRIMLER B      ON T.TALEP_EDILEN_BIRIM_ID = B.Birim_id
                LEFT JOIN EKIPMANLAR E    ON T.EKIPMAN_ID = E.Ekipman_id
                LEFT JOIN ARIZA_KODLARI A ON T.ARIZA_KODU_ID = A.Ariza_id
                LEFT JOIN KULLANICI O     ON T.OLUSTURAN_ID = O.KULLANICI_ID
                LEFT JOIN KULLANICI P     ON T.ATANAN_PERSONEL_ID = P.KULLANICI_ID
                WHERE T.ONCELIK_DURUMU = 'Acil' AND T.KAYIT_DURUMU = 1
                  AND T.DURUM NOT IN ('COZULDU', 'KAPATILDI', 'IPTAL')
                ORDER BY T.IS_TALEBI_ID DESC");

            AcilSayisi = dt.Rows.Count;
            rptAcilArizalar.DataSource = dt;
            rptAcilArizalar.DataBind();
            rptAcilArizalar.Visible = dt.Rows.Count > 0;
            pnlAcilYok.Visible = dt.Rows.Count == 0;
        }

        protected string KartAc(object talepId)
        {
            return BaglantiVar
                ? "<a class=\"acil-card\" href=\"" + ResolveUrl("~/ArizaTalepDetay?id=" + talepId) + "\">"
                : "<div class=\"acil-card\">";
        }

        private static string KodVeAd(object kod, object ad)
        {
            string k = Convert.ToString(kod).Trim();
            string a = Convert.ToString(ad).Trim();
            if (k.Length == 0 && a.Length == 0) return null;
            if (k.Length > 0 && a.Length > 0) return k + " - " + a;
            return k.Length > 0 ? k : a;
        }

        protected string EkipmanBilgisi(object kod, object ad, object konum)
        {
            string metin = KodVeAd(kod, ad);
            if (metin == null) return "<span class=\"acil-soluk\">Belirtilmedi</span>";
            string k = Convert.ToString(konum).Trim();
            return Bicim.Html(metin) + (k.Length > 0 ? " <span class=\"acil-konum\">&middot; " + Bicim.Html(k) + "</span>" : "");
        }

        protected string ArizaBilgisi(object kod, object ad)
        {
            string metin = KodVeAd(kod, ad);
            return metin == null ? "<span class=\"acil-soluk\">Belirtilmedi</span>" : Bicim.Html(metin);
        }

        protected string DurmaVeKartlamaRozetleri(object ekipmanDurdu, object uniteDurdu, object kartlama)
        {
            var sb = new StringBuilder();
            if (Convert.ToString(ekipmanDurdu) == "Evet")
                sb.Append("<span class=\"acil-uyari-rozet\"><i class=\"fa-solid fa-circle-stop\"></i> Ekipman Durdu</span>");
            if (Convert.ToString(uniteDurdu) == "Evet")
                sb.Append("<span class=\"acil-uyari-rozet\"><i class=\"fa-solid fa-power-off\"></i> Ünite Durdu</span>");

            string kart = Convert.ToString(kartlama).Trim();
            if (kart.Length > 0)
                sb.Append("<span class=\"acil-kartlama-rozet\" title=\"" + HttpUtility.HtmlAttributeEncode(kart) + "\"><i class=\"fa-solid fa-tag\"></i> Kartlama: " + Bicim.Kisalt(kart, 45) + "</span>");

            return sb.Length > 0 ? "<div class=\"acil-uyarilar\">" + sb + "</div>" : "";
        }

        protected string ArizaZamaniBilgisi(object tarih, object saat)
        {
            if (tarih == null || tarih == DBNull.Value) return "";
            string z = Bicim.Tarih(tarih);
            if (saat != null && saat != DBNull.Value) z += " " + ((TimeSpan)saat).ToString(@"hh\:mm");
            return "<span title=\"Arıza zamanı\"><i class=\"fa-regular fa-calendar-xmark\"></i> Arıza: " + Bicim.Html(z) + "</span>";
        }

        protected string AtananBilgisi(object atanan)
        {
            string ad = Convert.ToString(atanan).Trim();
            return ad.Length == 0
                ? "<span class=\"acil-atanmadi\" title=\"Atanan personel\"><i class=\"fa-solid fa-user-clock\"></i> Atanmadı</span>"
                : "<span title=\"Atanan personel\"><i class=\"fa-solid fa-user-gear\"></i> " + Bicim.Html(ad) + "</span>";
        }

        /// <summary>Üst menü: role göre en sık kullanılan ekranlar + açılır listede tüm yetkili ekranlar.</summary>
        private void MenuleriOlustur()
        {
            var ekranlar = Yetki.RolEkranlari(Kullanici.RolId).Where(x => x.MenudeGoster && x.Kod != "ANASAYFA").ToList();

            string[] hizli;
            if (Kullanici.SefMi) hizli = new[] { "ARIZA_BILDIR", "TUM_ARIZALAR", "YONETIM_PANELI" };
            else if (Kullanici.BakimPersoneliMi) hizli = new[] { "ARIZA_BILDIR", "GELEN_ARIZALAR", "ISLERIM" };
            else if (Kullanici.DanismanMi) hizli = new[] { "DANISMAN_ISLERIM" };
            else hizli = new[] { "ARIZA_BILDIR", "TALEPLERIM" };

            var sb = new StringBuilder();
            for (int i = 0; i < hizli.Length; i++)
            {
                var e = ekranlar.FirstOrDefault(x => x.Kod == hizli[i]);
                if (e == null) continue;
                // İlk bağlantı her ekranda görünür, diğerleri dar ekranlarda menüye taşınır
                string css = i == 0 ? "" : " class=\"kisa\"";
                sb.AppendFormat("<li{0}><a href=\"{1}\"><i class=\"fa-solid {2}\"></i><span class=\"metin\">{3}</span></a></li>",
                    css, ResolveUrl(e.Url), HttpUtility.HtmlAttributeEncode(e.Ikon),
                    HttpUtility.HtmlEncode(e.Ad.ToUpper(new System.Globalization.CultureInfo("tr-TR"))));
            }
            litHizliMenu.Text = sb.ToString();

            sb.Clear();
            string grup = null;
            foreach (var e in ekranlar)
            {
                if (e.Grup != grup)
                {
                    sb.AppendFormat("<div class=\"grup\">{0}</div>", HttpUtility.HtmlEncode(e.Grup));
                    grup = e.Grup;
                }
                sb.AppendFormat("<a href=\"{0}\"><i class=\"fa-solid {1}\"></i> {2}</a>",
                    ResolveUrl(e.Url), HttpUtility.HtmlAttributeEncode(e.Ikon), HttpUtility.HtmlEncode(e.Ad));
            }
            litTumMenu.Text = sb.ToString();
        }

        protected void btnCikis_Click(object sender, EventArgs e)
        {
            Gunluk.Islem("CIKIS", "Kullanıcı çıkış yaptı");
            Oturum.Bitir();
            Yonlendir("~/Giris?cikis=1");
        }
    }
}
