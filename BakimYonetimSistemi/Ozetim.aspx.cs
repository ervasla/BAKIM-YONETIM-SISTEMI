using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    /// <summary>Role göre değişen özet ekranı: sayaç kartları ve ilgilenilmesi gereken kayıtlar.</summary>
    public partial class Ozetim : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "OZET"; } }

        private class OzetKarti
        {
            public string Etiket { get; set; }
            public int Deger { get; set; }
            public string Ikon { get; set; }
            public string Renk { get; set; }
            public string Url { get; set; }
        }

        private const string Secim = @"SELECT TOP 6 T.IS_TALEBI_ID, T.IS_TALEP_NO, T.ACIKLAMA, T.ONCELIK_DURUMU, T.DURUM, T.SON_GUNCELLEME, B.Birim_adi
                                       FROM TALEPLER T LEFT JOIN BIRIMLER B ON B.Birim_id = T.TALEP_EDILEN_BIRIM_ID
                                       WHERE T.KAYIT_DURUMU = 1 ";
        private const string AktifKosul = " AND T.DURUM NOT IN ('COZULDU','KAPATILDI','IPTAL') ";
        private const string Siralama = " ORDER BY CASE WHEN T.ONCELIK_DURUMU = 'Acil' THEN 1 ELSE 0 END DESC, T.SON_GUNCELLEME DESC";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            var k = Kullanici;
            var tr = new CultureInfo("tr-TR");
            litTarih.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd", tr);
            litAd.Text = Server.HtmlEncode(k.AdSoyad.Split(' ')[0]);

            var kartlar = new List<OzetKarti>();
            DataTable liste;
            int id = k.KullaniciId;

            if (k.SefMi)
            {
                litAltBaslik.Text = "Bakım onarım operasyonunun güncel özeti.";
                AnaIslem("~/YonetimPaneli", "fa-chart-line", "Yönetim Paneli");
                kartlar.Add(Kart("Atanmayı Bekleyen", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND DURUM = 'ACIK' AND ATANAN_PERSONEL_ID IS NULL", "fa-inbox", "ikon-mavi", "~/GelenArizalar"));
                kartlar.Add(Kart("Açık Acil Arıza", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND ONCELIK_DURUMU = 'Acil' AND DURUM NOT IN ('COZULDU','KAPATILDI','IPTAL')", "fa-bolt", "ikon-kirmizi", "~/ArizaTakipListesi"));
                kartlar.Add(Kart("Onay Bekleyen", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND DURUM = 'COZULDU'", "fa-circle-check", "ikon-yesil", "~/ArizaTakipListesi"));
                kartlar.Add(Kart("Dış Danışmanda", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND DURUM = 'DANISMANDA'", "fa-handshake", "ikon-mor", "~/ArizaTakipListesi"));

                litListeBaslik.Text = "İlgilenmeniz gereken kayıtlar";
                liste = Veritabani.Tablo(Secim + " AND (T.DURUM = 'COZULDU' OR (T.DURUM = 'ACIK' AND T.ATANAN_PERSONEL_ID IS NULL) OR (T.ONCELIK_DURUMU = 'Acil'" + AktifKosul + "))" + Siralama);
                lnkTumu.NavigateUrl = "~/ArizaTakipListesi";
                litBos.Text = "Şu anda müdahale bekleyen kayıt yok.";
            }
            else if (k.BakimPersoneliMi)
            {
                litAltBaslik.Text = "Üzerinizdeki işler ve yeni gelen arızalar.";
                AnaIslem("~/GelenArizalar", "fa-inbox", "Gelen Arızalar");
                kartlar.Add(Kart("Gelen Arıza", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND DURUM = 'ACIK' AND ATANAN_PERSONEL_ID IS NULL", "fa-inbox", "ikon-mavi", "~/GelenArizalar"));
                kartlar.Add(Kart("Bana Aktarılan", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND ATANAN_PERSONEL_ID = @k AND DURUM IN ('ATANDI','INCELENIYOR','DEVAM_EDIYOR')", "fa-screwdriver-wrench", "ikon-sari", "~/Islerim", id));
                kartlar.Add(Kart("Acil İşim", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND ATANAN_PERSONEL_ID = @k AND ONCELIK_DURUMU = 'Acil' AND DURUM IN ('ATANDI','INCELENIYOR','DEVAM_EDIYOR')", "fa-bolt", "ikon-kirmizi", "~/Islerim", id));
                kartlar.Add(Kart("Bu Ay Çözdüğüm", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND ATANAN_PERSONEL_ID = @k AND COZUM_TARIHI >= DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)", "fa-circle-check", "ikon-yesil", "~/Islerim", id));

                litListeBaslik.Text = "Üzerimdeki aktif işler";
                liste = Veritabani.Tablo(Secim + " AND T.ATANAN_PERSONEL_ID = @k AND T.DURUM IN ('ATANDI','INCELENIYOR','DEVAM_EDIYOR')" + Siralama, "@k", id);
                lnkTumu.NavigateUrl = "~/Islerim";
                litBos.Text = "Üzerinizde bekleyen iş yok. Yeni arızalar için Gelen Arızalar ekranına bakabilirsiniz.";
            }
            else if (k.DanismanMi)
            {
                litAltBaslik.Text = "Değerlendirmenize sunulan arıza kayıtları.";
                AnaIslem("~/DanismanIslerim", "fa-handshake", "Danışmana Aktarılanlar");
                kartlar.Add(Kart("Değerlendirme Bekleyen", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND DANISMAN_ID = @k AND DURUM = 'DANISMANDA'", "fa-hourglass-half", "ikon-sari", "~/DanismanIslerim", id));
                kartlar.Add(Kart("Çözdüğüm", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND DANISMAN_ID = @k AND DURUM IN ('COZULDU','KAPATILDI')", "fa-circle-check", "ikon-yesil", "~/DanismanIslerim", id));
                kartlar.Add(Kart("Toplam Aktarılan", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND DANISMAN_ID = @k", "fa-folder-open", "ikon-gri", "~/DanismanIslerim", id));

                litListeBaslik.Text = "Değerlendirmenizi bekleyen kayıtlar";
                liste = Veritabani.Tablo(Secim + " AND T.DANISMAN_ID = @k AND T.DURUM = 'DANISMANDA'" + Siralama, "@k", id);
                lnkTumu.NavigateUrl = "~/DanismanIslerim";
                litBos.Text = "Değerlendirmenizi bekleyen kayıt yok.";
            }
            else
            {
                litAltBaslik.Text = "Arıza bildirebilir ve bildirdiğiniz kayıtları takip edebilirsiniz.";
                AnaIslem("~/ArizaTalepFormu", "fa-circle-plus", "Arıza Bildir");
                kartlar.Add(Kart("Açık Kayıtlarım", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND OLUSTURAN_ID = @k AND DURUM NOT IN ('COZULDU','KAPATILDI','IPTAL')", "fa-hourglass-half", "ikon-sari", "~/Taleplerim", id));
                kartlar.Add(Kart("Çözülen", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND OLUSTURAN_ID = @k AND DURUM IN ('COZULDU','KAPATILDI')", "fa-circle-check", "ikon-yesil", "~/Taleplerim", id));
                kartlar.Add(Kart("Toplam Bildirdiğim", "SELECT COUNT(*) FROM TALEPLER WHERE KAYIT_DURUMU = 1 AND OLUSTURAN_ID = @k", "fa-list-check", "ikon-gri", "~/Taleplerim", id));

                litListeBaslik.Text = "Son bildirdiğim arızalar";
                liste = Veritabani.Tablo(Secim + " AND T.OLUSTURAN_ID = @k ORDER BY T.SON_GUNCELLEME DESC", "@k", id);
                lnkTumu.NavigateUrl = "~/Taleplerim";
                litBos.Text = "Henüz arıza bildirmediniz.";
            }

            rptKartlar.DataSource = kartlar;
            rptKartlar.DataBind();
            rptSonKayitlar.DataSource = liste;
            rptSonKayitlar.DataBind();
            pnlBos.Visible = liste.Rows.Count == 0;
        }

        private void AnaIslem(string url, string ikon, string metin)
        {
            lnkAnaIslem.NavigateUrl = url;
            lnkAnaIslem.Text = "<i class=\"fa-solid " + ikon + " me-1\"></i>" + Server.HtmlEncode(metin);
        }

        private static OzetKarti Kart(string etiket, string sql, string ikon, string renk, string url, int? kullaniciId = null)
        {
            object deger = kullaniciId.HasValue ? Veritabani.Deger(sql, "@k", kullaniciId.Value) : Veritabani.Deger(sql);
            return new OzetKarti { Etiket = etiket, Deger = Convert.ToInt32(deger), Ikon = ikon, Renk = renk, Url = url };
        }
    }
}
