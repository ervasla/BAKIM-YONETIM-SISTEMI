using System;
using System.Collections.Generic;
using System.Data;
using System.Web;

namespace BakimYonetimSistemi.Altyapi
{
    /// <summary>
    /// Arıza kaydı (talep) ile ilgili iş kuralları: kim görebilir, kim hangi işlemi yapabilir,
    /// durum değişikliği ve geçmiş kaydı.
    /// </summary>
    public static class Talep
    {
        public const string DetaySorgusu = @"
            SELECT T.*, B.Birim_adi, E.Ekipman_kodu, E.Ekipman_adi, E.Konum AS Ekipman_konum,
                   A.Ariza_kodu, A.Ariza_adi,
                   (O.ADI + ' ' + O.SOYADI) AS OLUSTURAN_ADI, O.TELEFON AS OLUSTURAN_TELEFON,
                   (P.ADI + ' ' + P.SOYADI) AS ATANAN_ADI,
                   (D.ADI + ' ' + D.SOYADI) AS DANISMAN_ADI, D.FIRMA_ADI AS DANISMAN_FIRMA,
                   D.TELEFON AS DANISMAN_TELEFON, D.EPOSTA AS DANISMAN_EPOSTA
            FROM TALEPLER T
            LEFT JOIN BIRIMLER B      ON B.Birim_id = T.TALEP_EDILEN_BIRIM_ID
            LEFT JOIN EKIPMANLAR E    ON E.Ekipman_id = T.EKIPMAN_ID
            LEFT JOIN ARIZA_KODLARI A ON A.Ariza_id = T.ARIZA_KODU_ID
            LEFT JOIN KULLANICI O     ON O.KULLANICI_ID = T.OLUSTURAN_ID
            LEFT JOIN KULLANICI P     ON P.KULLANICI_ID = T.ATANAN_PERSONEL_ID
            LEFT JOIN KULLANICI D     ON D.KULLANICI_ID = T.DANISMAN_ID
            WHERE T.IS_TALEBI_ID = @id AND T.KAYIT_DURUMU = 1";

        public static DataRow Getir(int talepId)
        {
            return Veritabani.Satir(DetaySorgusu, "@id", talepId);
        }

        private static int? Id(DataRow t, string sutun)
        {
            return t[sutun] == DBNull.Value ? (int?)null : Convert.ToInt32(t[sutun]);
        }

        /// <summary>Satır bazlı erişim: her kullanıcı yalnızca ilgili olduğu kayıtları görür.</summary>
        public static bool GorebilirMi(DataRow t, OturumKullanicisi k)
        {
            if (t == null || k == null) return false;
            if (k.SefMi) return true;
            if (Id(t, "OLUSTURAN_ID") == k.KullaniciId) return true;
            if (k.BakimPersoneliMi)
                return Id(t, "ATANAN_PERSONEL_ID") == k.KullaniciId
                    || (t["DURUM"].ToString() == TalepDurumu.Acik && Id(t, "ATANAN_PERSONEL_ID") == null);
            if (k.DanismanMi)
                return Id(t, "DANISMAN_ID") == k.KullaniciId;
            return false;
        }

        public static bool UstlenebilirMi(DataRow t, OturumKullanicisi k)
        {
            return k.BakimPersoneliMi && t["DURUM"].ToString() == TalepDurumu.Acik && Id(t, "ATANAN_PERSONEL_ID") == null;
        }

        /// <summary>Bakım personeli, kendisine atanmış ve dış danışmana aktarılmamış kayıtta durum bildirebilir.</summary>
        public static bool DurumBildirebilirMi(DataRow t, OturumKullanicisi k)
        {
            string d = t["DURUM"].ToString();
            return (k.BakimPersoneliMi || k.SefMi)
                && Id(t, "ATANAN_PERSONEL_ID") == k.KullaniciId
                && (d == TalepDurumu.Atandi || d == TalepDurumu.Inceleniyor || d == TalepDurumu.DevamEdiyor);
        }

        public static bool DanismanDegerlendirebilirMi(DataRow t, OturumKullanicisi k)
        {
            return k.DanismanMi && Id(t, "DANISMAN_ID") == k.KullaniciId && t["DURUM"].ToString() == TalepDurumu.Danismanda;
        }

        /// <summary>İç yazışmaları (şef - bakım personeli - danışman) görebilir mi?</summary>
        public static bool IcYazismaGorebilirMi(DataRow t, OturumKullanicisi k)
        {
            return k.SefMi
                || (k.BakimPersoneliMi && Id(t, "ATANAN_PERSONEL_ID") == k.KullaniciId)
                || (k.DanismanMi && Id(t, "DANISMAN_ID") == k.KullaniciId);
        }

        /// <summary>Geçmişe hareket ekler; isteğe bağlı olarak kaydın durumunu da günceller.</summary>
        public static int HareketEkle(int talepId, string islemTuru, string yeniDurum, string aciklama,
                                      string arizaSebebi = null, bool icYazisma = false, string ekGuncelleme = null,
                                      params object[] ekParametreler)
        {
            int hareketId = 0;
            Veritabani.Islem(db =>
            {
                string eskiDurum = Convert.ToString(db.Deger(
                    "SELECT DURUM FROM TALEPLER WITH (UPDLOCK, ROWLOCK) WHERE IS_TALEBI_ID = @id", "@id", talepId));

                if (yeniDurum != null || ekGuncelleme != null)
                {
                    var sql = "UPDATE TALEPLER SET SON_GUNCELLEME = GETDATE()";
                    if (yeniDurum != null) sql += ", DURUM = @durum";
                    if (ekGuncelleme != null) sql += ", " + ekGuncelleme;
                    sql += " WHERE IS_TALEBI_ID = @id";

                    var p = new List<object> { "@id", talepId, "@durum", yeniDurum };
                    p.AddRange(ekParametreler);
                    db.Calistir(sql, p.ToArray());
                }

                hareketId = db.Ekle(@"INSERT INTO TALEP_HAREKETLERI
                        (IS_TALEBI_ID, KULLANICI_ID, ISLEM_TURU, ESKI_DURUM, YENI_DURUM, ARIZA_SEBEBI, ACIKLAMA, IC_YAZISMA)
                        VALUES (@t, @k, @i, @e, @y, @s, @a, @ic)",
                    "@t", talepId, "@k", Oturum.Kullanici != null ? (object)Oturum.Kullanici.KullaniciId : null,
                    "@i", islemTuru, "@e", yeniDurum != null ? eskiDurum : null, "@y", yeniDurum,
                    "@s", arizaSebebi, "@a", aciklama, "@ic", icYazisma);
            });
            return hareketId;
        }

        public static void FotograflariKaydet(int talepId, int? hareketId, IList<HttpPostedFile> dosyalar)
        {
            foreach (var d in dosyalar)
            {
                if (d == null || d.ContentLength == 0) continue;
                string ad = Fotograf.Kaydet(d);
                Veritabani.Calistir(
                    "INSERT INTO TALEP_FOTOGRAFLARI (IS_TALEBI_ID, HAREKET_ID, DOSYA_ADI, YUKLEYEN_ID) VALUES (@t, @h, @d, @y)",
                    "@t", talepId, "@h", hareketId, "@d", ad, "@y", Oturum.Kullanici.KullaniciId);
            }
        }

        /// <summary>Kayıtla ilgili kişiler (şefler, oluşturan, atanan, danışman) - bildirim göndermek için.</summary>
        public static List<int> IlgiliKisiler(DataRow t, bool sefler = true, bool olusturan = true, bool atanan = true, bool danisman = true)
        {
            var liste = new List<int>();
            if (sefler) liste.AddRange(Bildirim.RoldekiKullanicilar(Roller.Sef));
            if (olusturan && Id(t, "OLUSTURAN_ID").HasValue) liste.Add(Id(t, "OLUSTURAN_ID").Value);
            if (atanan && Id(t, "ATANAN_PERSONEL_ID").HasValue) liste.Add(Id(t, "ATANAN_PERSONEL_ID").Value);
            if (danisman && Id(t, "DANISMAN_ID").HasValue) liste.Add(Id(t, "DANISMAN_ID").Value);
            return liste;
        }
    }
}
