using System;
using System.Collections.Generic;
using System.Data;
using System.IO;

namespace BakimYonetimSistemi.Altyapi
{
    /// <summary>
    /// İptal edilen (IPTAL) arıza kayıtlarını 7 gün sonra veritabanından ve diskten kalıcı olarak temizler.
    /// Ayrıca Bilgi İşlem, Kalite Kontrol ve İdari İşler için temel ortak ekipmanların eksikse tanımlanmasını sağlar.
    /// </summary>
    public static class TalepTemizligi
    {
        private static readonly object Kilit = new object();
        private static DateTime _sonKontrol = DateTime.MinValue;
        private static bool _ekipmanlarKontrolEdildi;

        public static void OrtakEkipmanlariGarantiEt()
        {
            if (_ekipmanlarKontrolEdildi) return;

            lock (Kilit)
            {
                if (_ekipmanlarKontrolEdildi) return;

                try
                {
                    Veritabani.Calistir(@"
                        INSERT INTO EKIPMANLAR (Ekipman_kodu, Ekipman_adi, Birim_id, Konum)
                        SELECT v.KOD, v.AD, B.Birim_id, v.KONUM
                        FROM (VALUES
                            (N'SRV-001', N'Sunucu ve Ağ Switch',          N'Bilgi İşlem',    N'Sistem Odası'),
                            (N'YAZ-002', N'Ana Ağ Yazıcısı',              N'Bilgi İşlem',    N'Ortak Ofis Alanı'),
                            (N'KMR-003', N'Güvenlik Kamera Sistemi',      N'Bilgi İşlem',    N'Danışma / Bina Çevresi'),
                            (N'YAZ-001', N'Kurumsal Yazılım / ERP / Ağ',  N'Bilgi İşlem',    N'Genel Ağ / Sunucu'),
                            (N'AYD-001', N'Ofis Aydınlatma / Priz Hattı', N'Bilgi İşlem',    N'Bilgi İşlem Ofisi'),
                            (N'OLC-001', N'Ölçüm / Test Cihazı',          N'Kalite Kontrol', N'Kalite Laboratuvarı'),
                            (N'KLM-001', N'Laboratuvar Kliması',          N'Kalite Kontrol', N'Kalite Laboratuvarı'),
                            (N'AYD-002', N'Laboratuvar Aydınlatma Sistemi', N'Kalite Kontrol', N'Kalite Laboratuvarı'),
                            (N'TES-001', N'Laboratuvar Su / Tesisat Hattı', N'Kalite Kontrol', N'Kalite Laboratuvarı'),
                            (N'KLM-002', N'Kat İklimlendirme Kliması',    N'İdari İşler',    N'İdari Kat'),
                            (N'TRN-001', N'Turnike / Giriş Sistemi',      N'İdari İşler',    N'Ana Giriş'),
                            (N'AYD-003', N'Bina Aydınlatma Sistemi',      N'İdari İşler',    N'İdari Kat'),
                            (N'TES-002', N'Bina Su / Sıhhi Tesisat',      N'İdari İşler',    N'İdari Kat')
                        ) v (KOD, AD, BIRIM, KONUM)
                        INNER JOIN BIRIMLER B ON B.Birim_adi = v.BIRIM AND B.Kayit_durum = 1
                        WHERE NOT EXISTS (SELECT 1 FROM EKIPMANLAR E WHERE E.Ekipman_kodu = v.KOD);");
                    _ekipmanlarKontrolEdildi = true;
                }
                catch (Exception ex)
                {
                    Gunluk.Hata(ex, "Ortak ekipman kontrolü");
                }
            }
        }

        public static void TekTalebiKaliciSil(int talepId, string talepNo)
        {
            var dosyalar = new List<string>();
            foreach (DataRow r in Veritabani.Tablo(
                "SELECT DOSYA_ADI FROM TALEP_FOTOGRAFLARI WHERE IS_TALEBI_ID = @id", "@id", talepId).Rows)
            {
                string ad = Convert.ToString(r["DOSYA_ADI"]);
                if (!string.IsNullOrEmpty(ad)) dosyalar.Add(ad);
            }

            Veritabani.Islem(db =>
            {
                db.Calistir("UPDATE BILDIRIMLER SET IS_TALEBI_ID = NULL WHERE IS_TALEBI_ID = @id", "@id", talepId);
                db.Calistir("DELETE FROM TALEP_FOTOGRAFLARI WHERE IS_TALEBI_ID = @id", "@id", talepId);
                db.Calistir("DELETE FROM TALEP_HAREKETLERI WHERE IS_TALEBI_ID = @id", "@id", talepId);
                db.Calistir("DELETE FROM TALEPLER WHERE IS_TALEBI_ID = @id", "@id", talepId);
            });

            foreach (string dosya in dosyalar)
            {
                try
                {
                    string yol = Path.Combine(Fotograf.Klasor, Path.GetFileName(dosya));
                    if (File.Exists(yol)) File.Delete(yol);
                }
                catch
                {
                    // Disk dosyası silinemezse DB temizliği geri alınmaz
                }
            }

            Gunluk.Islem("ARIZA_SILINDI", (string.IsNullOrEmpty(talepNo) ? "#" + talepId : talepNo) + " kalıcı olarak silindi");
        }

        public static int SuresiDolanIptalleriSil(bool zorla = false)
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
                DataTable dt = Veritabani.Tablo(@"
                    SELECT IS_TALEBI_ID, IS_TALEP_NO
                    FROM TALEPLER
                    WHERE DURUM = 'IPTAL'
                      AND ISNULL(KAPANIS_TARIHI, SON_GUNCELLEME) <= DATEADD(DAY, -7, GETDATE())");

                int silinen = 0;
                foreach (DataRow r in dt.Rows)
                {
                    int id = Convert.ToInt32(r["IS_TALEBI_ID"]);
                    string no = Convert.ToString(r["IS_TALEP_NO"]);
                    TekTalebiKaliciSil(id, no);
                    silinen++;
                }
                return silinen;
            }
            catch (Exception ex)
            {
                Gunluk.Hata(ex, "İptal arıza temizliği");
                return 0;
            }
        }
    }
}
