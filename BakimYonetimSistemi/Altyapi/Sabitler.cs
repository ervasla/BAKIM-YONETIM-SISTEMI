using System.Collections.Generic;

namespace BakimYonetimSistemi.Altyapi
{
    public static class Roller
    {
        public const int Personel = 1;
        public const int BakimPersoneli = 2;
        public const int Sef = 3;
        public const int Danisman = 4;

        public static string Ad(int rolId)
        {
            switch (rolId)
            {
                case Personel: return "Personel";
                case BakimPersoneli: return "Bakım Onarım Personeli";
                case Sef: return "Bakım Onarım Şefi";
                case Danisman: return "Dış Danışman";
                default: return "-";
            }
        }
    }

    /// <summary>Arıza kaydının yaşam döngüsündeki durumlar.</summary>
    public static class TalepDurumu
    {
        public const string Acik = "ACIK";
        public const string Atandi = "ATANDI";
        public const string Inceleniyor = "INCELENIYOR";
        public const string DevamEdiyor = "DEVAM_EDIYOR";
        public const string Danismanda = "DANISMANDA";
        public const string Cozuldu = "COZULDU";
        public const string Kapatildi = "KAPATILDI";
        public const string Iptal = "IPTAL";

        private static readonly Dictionary<string, string[]> Bilgiler = new Dictionary<string, string[]>
        {
            // kod => { görünen ad, rozet css sınıfı }
            { Acik,        new[] { "Açık",               "durum-acik" } },
            { Atandi,      new[] { "Atandı",             "durum-atandi" } },
            { Inceleniyor, new[] { "İnceleniyor",        "durum-inceleniyor" } },
            { DevamEdiyor, new[] { "Devam Ediyor",       "durum-devam" } },
            { Danismanda,  new[] { "Dış Danışmanda",     "durum-danisman" } },
            { Cozuldu,     new[] { "Çözüldü",            "durum-cozuldu" } },
            { Kapatildi,   new[] { "Kapatıldı",          "durum-kapatildi" } },
            { Iptal,       new[] { "İptal Edildi",       "durum-iptal" } }
        };

        public static IEnumerable<string> Tumu { get { return Bilgiler.Keys; } }

        public static string Ad(string kod)
        {
            string[] b;
            return kod != null && Bilgiler.TryGetValue(kod, out b) ? b[0] : kod;
        }

        public static string Rozet(string kod)
        {
            string[] b;
            string css = kod != null && Bilgiler.TryGetValue(kod, out b) ? b[1] : "durum-kapatildi";
            return "<span class=\"durum-rozet " + css + "\">" + System.Web.HttpUtility.HtmlEncode(Ad(kod)) + "</span>";
        }

        /// <summary>Kayıt hâlâ üzerinde çalışılan (kapanmamış) bir durumda mı?</summary>
        public static bool AktifMi(string kod)
        {
            return kod != Kapatildi && kod != Iptal;
        }
    }

    /// <summary>TALEP_HAREKETLERI.ISLEM_TURU değerleri.</summary>
    public static class IslemTuru
    {
        public const string Olusturma = "OLUSTURMA";
        public const string Ustlenme = "USTLENME";
        public const string Atama = "ATAMA";
        public const string IncelemeBasladi = "INCELEME";
        public const string DurumBildirimi = "DURUM_BILDIRIMI";
        public const string DanismanaAktarma = "DANISMANA_AKTARMA";
        public const string DanismanDegerlendirme = "DANISMAN_DEGERLENDIRME";
        public const string Not = "NOT";
        public const string Mesaj = "MESAJ";
        public const string Kapatma = "KAPATMA";
        public const string YenidenAcma = "YENIDEN_ACMA";
        public const string IptalEtme = "IPTAL";

        public static string Ad(string kod)
        {
            switch (kod)
            {
                case Olusturma: return "Arıza kaydı oluşturuldu";
                case Ustlenme: return "Arıza üstlenildi";
                case Atama: return "Personele atandı";
                case IncelemeBasladi: return "İncelemeye başlandı";
                case DurumBildirimi: return "İlk kontrol / durum bildirimi";
                case DanismanaAktarma: return "Dış danışmana aktarıldı";
                case DanismanDegerlendirme: return "Dış danışman değerlendirmesi";
                case Not: return "Not eklendi";
                case Mesaj: return "İç yazışma";
                case Kapatma: return "Kayıt kapatıldı";
                case YenidenAcma: return "Kayıt yeniden açıldı";
                case IptalEtme: return "Kayıt iptal edildi";
                default: return kod;
            }
        }
    }

    public static class Kvkk
    {
        /// <summary>Aydınlatma metni değiştiğinde bu sürüm artırılır; kullanıcılar yeni metni tekrar onaylar.</summary>
        public const string MetinSurumu = "2026.1";
    }
}
