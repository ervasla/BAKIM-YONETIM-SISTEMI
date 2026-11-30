using System;
using System.Data;

namespace BakimYonetimSistemi.Altyapi
{
    /// <summary>
    /// KVKK kapsamında anonimleştirilen kullanıcıları 7 gün sonra veritabanından kalıcı olarak temizler.
    /// Geçmiş arıza kayıtlarının bozulmaması için TALEPLER ve TALEP_HAREKETLERI referansları NULL yapılır.
    /// </summary>
    public static class KullaniciTemizligi
    {
        private static readonly object Kilit = new object();
        private static bool _kolonHazir;
        private static DateTime _sonKontrol = DateTime.MinValue;

        public static void KolonuGarantiEt()
        {
            if (_kolonHazir) return;

            lock (Kilit)
            {
                if (_kolonHazir) return;

                Veritabani.Calistir(@"
                    IF COL_LENGTH(N'dbo.KULLANICI', N'ANONIMLESTIRME_TARIHI') IS NULL
                        ALTER TABLE dbo.KULLANICI ADD ANONIMLESTIRME_TARIHI DATETIME NULL;");

                // Daha önce anonimleştirilmiş ancak tarihi boş kalmış kayıtlar için başlangıç tarihi ata
                Veritabani.Calistir(@"
                    UPDATE KULLANICI
                    SET ANONIMLESTIRME_TARIHI = GETDATE()
                    WHERE ANONIMLESTIRILDI = 1 AND ANONIMLESTIRME_TARIHI IS NULL;");

                _kolonHazir = true;
            }
        }

        public static int SuresiDolanlariSil(bool zorla = false)
        {
            if (!zorla)
            {
                lock (Kilit)
                {
                    if ((DateTime.Now - _sonKontrol).TotalHours < 6)
                        return 0;
                    _sonKontrol = DateTime.Now;
                }
            }

            try
            {
                KolonuGarantiEt();

                DataTable dt = Veritabani.Tablo(@"
                    SELECT KULLANICI_ID, KULLANICI_ADI
                    FROM KULLANICI
                    WHERE ANONIMLESTIRILDI = 1
                      AND ANONIMLESTIRME_TARIHI IS NOT NULL
                      AND ANONIMLESTIRME_TARIHI <= DATEADD(DAY, -7, GETDATE())");

                int silinen = 0;
                foreach (DataRow r in dt.Rows)
                {
                    int id = Convert.ToInt32(r["KULLANICI_ID"]);
                    string ad = Convert.ToString(r["KULLANICI_ADI"]);

                    Veritabani.Islem(db =>
                    {
                        db.Calistir("DELETE FROM BILDIRIMLER WHERE KULLANICI_ID = @id", "@id", id);
                        db.Calistir("DELETE FROM KVKK_ONAYLARI WHERE KULLANICI_ID = @id", "@id", id);
                        db.Calistir("UPDATE TALEPLER SET OLUSTURAN_ID = NULL WHERE OLUSTURAN_ID = @id", "@id", id);
                        db.Calistir("UPDATE TALEPLER SET ATANAN_PERSONEL_ID = NULL WHERE ATANAN_PERSONEL_ID = @id", "@id", id);
                        db.Calistir("UPDATE TALEPLER SET DANISMAN_ID = NULL WHERE DANISMAN_ID = @id", "@id", id);
                        db.Calistir("UPDATE TALEP_HAREKETLERI SET KULLANICI_ID = NULL WHERE KULLANICI_ID = @id", "@id", id);
                        db.Calistir("DELETE FROM KULLANICI WHERE KULLANICI_ID = @id", "@id", id);
                    });

                    Gunluk.Islem("KULLANICI_SILINDI", "Anonimleştirme süresi (7 gün) dolan kullanıcı #" + id + " (" + ad + ") kalıcı olarak silindi");
                    silinen++;
                }

                return silinen;
            }
            catch (Exception ex)
            {
                Gunluk.Hata(ex, "Anonim kullanıcı temizliği");
                return 0;
            }
        }
    }
}
