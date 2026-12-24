using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.SessionState;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi.Api
{
    /// <summary>
    /// Arıza kayıtları için JSON tabanlı REST API uç noktası.
    /// Desteklenen HTTP metotları: GET, POST, PUT, DELETE.
    /// Oturum (Session) gerektirir; yetkisiz isteklerde 401/403 HTTP durum kodu döner.
    /// </summary>
    public class Arizalar : IHttpHandler, IRequiresSessionState
    {
        private static readonly JavaScriptSerializer Json = new JavaScriptSerializer();

        public bool IsReusable { get { return false; } }

        // [REST API - GİRİŞ NOKTASI] HTTP metoduna (GET/POST/PUT/DELETE) göre JSON yanıt ve durum kodu döner
        public void ProcessRequest(HttpContext context)
        {
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.ContentEncoding = Encoding.UTF8;

            var k = Oturum.Kullanici;
            if (k == null)
            {
                Yanit(context, 401, new { hata = "Bu API'yi kullanmak için giriş yapmalısınız." });
                return;
            }

            try
            {
                string metot = (context.Request.HttpMethod ?? "GET").ToUpperInvariant();
                int id;
                bool idVar = int.TryParse(context.Request.QueryString["id"], out id) && id > 0;

                switch (metot)
                {
                    case "GET":
                        if (idVar) TekKayitGetir(context, k, id);
                        else ListeGetir(context, k);
                        break;

                    case "POST":
                        KayitOlustur(context, k);
                        break;

                    case "PUT":
                        if (!idVar) { Yanit(context, 400, new { hata = "Güncelleme için geçerli bir 'id' parametresi gereklidir." }); return; }
                        KayitGuncelle(context, k, id);
                        break;

                    case "DELETE":
                        if (!idVar) { Yanit(context, 400, new { hata = "Silme için geçerli bir 'id' parametresi gereklidir." }); return; }
                        KayitSil(context, k, id);
                        break;

                    default:
                        Yanit(context, 405, new { hata = "Desteklenmeyen HTTP metodu: " + metot });
                        break;
                }
            }
            catch (ArgumentException ex)
            {
                Yanit(context, 400, new { hata = "Geçersiz JSON verisi: " + ex.Message });
            }
            catch (Exception ex)
            {
                Gunluk.Hata(ex, "API /Api/Arizalar.ashx");
                Yanit(context, 500, new { hata = "Sunucu tarafında beklenmeyen bir hata oluştu." });
            }
        }

        private static void ListeGetir(HttpContext context, OturumKullanicisi k)
        {
            var sql = new StringBuilder(@"
                SELECT TOP 100 T.IS_TALEBI_ID, T.IS_TALEP_NO, T.ACIKLAMA, T.ONCELIK_DURUMU, T.DURUM,
                       T.OLUSTURMA_TARIHI, B.Birim_adi, E.Ekipman_kodu, E.Ekipman_adi, A.Ariza_kodu, A.Ariza_adi
                FROM TALEPLER T
                LEFT JOIN BIRIMLER B ON B.Birim_id = T.TALEP_EDILEN_BIRIM_ID
                LEFT JOIN EKIPMANLAR E ON E.Ekipman_id = T.EKIPMAN_ID
                LEFT JOIN ARIZA_KODLARI A ON A.Ariza_id = T.ARIZA_KODU_ID
                WHERE T.KAYIT_DURUMU = 1");

            var p = new List<object>();
            if (k.PersonelMi)
            {
                sql.Append(" AND T.OLUSTURAN_ID = @k");
                p.AddRange(new object[] { "@k", k.KullaniciId });
            }
            else if (k.DanismanMi)
            {
                sql.Append(" AND T.DANISMAN_ID = @k");
                p.AddRange(new object[] { "@k", k.KullaniciId });
            }

            string durum = context.Request.QueryString["durum"];
            if (!string.IsNullOrWhiteSpace(durum))
            {
                sql.Append(" AND T.DURUM = @durum");
                p.AddRange(new object[] { "@durum", durum.Trim().ToUpperInvariant() });
            }

            sql.Append(" ORDER BY T.OLUSTURMA_TARIHI DESC");

            DataTable dt = Veritabani.Tablo(sql.ToString(), p.ToArray());
            var liste = new List<object>();
            foreach (DataRow r in dt.Rows)
            {
                liste.Add(SatirSozlugu(r));
            }

            Yanit(context, 200, new { adet = liste.Count, veriler = liste });
        }

        private static void TekKayitGetir(HttpContext context, OturumKullanicisi k, int id)
        {
            DataRow t = Talep.Getir(id);
            if (t == null)
            {
                Yanit(context, 404, new { hata = "Arıza kaydı bulunamadı." });
                return;
            }
            if (!Talep.GorebilirMi(t, k))
            {
                Yanit(context, 403, new { hata = "Bu arıza kaydını görüntüleme yetkiniz yok." });
                return;
            }

            Yanit(context, 200, SatirSozlugu(t));
        }

        private static void KayitOlustur(HttpContext context, OturumKullanicisi k)
        {
            if (!Yetki.ErisimVar(k.RolId, "ARIZA_BILDIR"))
            {
                Yanit(context, 403, new { hata = "Arıza kaydı oluşturma yetkiniz yok." });
                return;
            }

            var govde = GovdeOku(context);
            int birimId = SayiAl(govde, "birimId");
            int arizaKoduId = SayiAl(govde, "arizaKoduId");
            int ekipmanId = SayiAl(govde, "ekipmanId");
            string aciklama = MetinAl(govde, "aciklama");
            string oncelik = string.Equals(MetinAl(govde, "oncelik"), "Acil", StringComparison.OrdinalIgnoreCase) ? "Acil" : "Normal";
            string kartlama = MetinAl(govde, "kartlama");

            if (birimId <= 0 || arizaKoduId <= 0)
            {
                Yanit(context, 400, new { hata = "'birimId' ve 'arizaKoduId' zorunludur." });
                return;
            }
            if (aciklama.Length < 10)
            {
                Yanit(context, 400, new { hata = "'aciklama' en az 10 karakter olmalıdır." });
                return;
            }

            int yeniId = 0;
            string talepNo = null;
            Veritabani.Islem(db =>
            {
                yeniId = db.Ekle(@"INSERT INTO TALEPLER
                    (IS_TALEP_NO, TALEP_EDILEN_BIRIM_ID, ACIKLAMA, KARTLAMA_ACIKLAMASI, TALEP_TARIHI, TALEP_SAATI,
                     ARIZA_KODU_ID, EKIPMAN_ID, ONCELIK_DURUMU, DURUM, OLUSTURAN_ID)
                    VALUES ('-', @birim, @aciklama, @kartlama, CAST(GETDATE() AS DATE), CAST(GETDATE() AS TIME(0)),
                            @ariza, @ekipman, @oncelik, 'ACIK', @olusturan)",
                    "@birim", birimId,
                    "@aciklama", aciklama,
                    "@kartlama", kartlama,
                    "@ariza", arizaKoduId,
                    "@ekipman", ekipmanId > 0 ? (object)ekipmanId : null,
                    "@oncelik", oncelik,
                    "@olusturan", k.KullaniciId);

                talepNo = "ARZ-" + DateTime.Now.Year + "-" + yeniId.ToString("00000");
                db.Calistir("UPDATE TALEPLER SET IS_TALEP_NO = @no WHERE IS_TALEBI_ID = @id", "@no", talepNo, "@id", yeniId);
                db.Calistir(@"INSERT INTO TALEP_HAREKETLERI (IS_TALEBI_ID, KULLANICI_ID, ISLEM_TURU, YENI_DURUM, ACIKLAMA)
                              VALUES (@t, @k, @i, 'ACIK', @a)",
                    "@t", yeniId, "@k", k.KullaniciId, "@i", IslemTuru.Olusturma, "@a", aciklama);
            });

            Gunluk.Islem("API_ARIZA_OLUSTURULDU", talepNo);
            Yanit(context, 201, new { mesaj = "Arıza kaydı oluşturuldu.", id = yeniId, talepNo = talepNo });
        }

        private static void KayitGuncelle(HttpContext context, OturumKullanicisi k, int id)
        {
            DataRow t = Talep.Getir(id);
            if (t == null)
            {
                Yanit(context, 404, new { hata = "Arıza kaydı bulunamadı." });
                return;
            }
            if (!k.SefMi && Convert.ToInt32(t["OLUSTURAN_ID"]) != k.KullaniciId)
            {
                Yanit(context, 403, new { hata = "Bu kaydı güncelleme yetkiniz yok." });
                return;
            }

            var govde = GovdeOku(context);
            string aciklama = MetinAl(govde, "aciklama");
            string oncelik = MetinAl(govde, "oncelik");

            if (aciklama.Length == 0 && oncelik.Length == 0)
            {
                Yanit(context, 400, new { hata = "Güncellenecek en az bir alan ('aciklama' veya 'oncelik') gönderilmelidir." });
                return;
            }
            if (aciklama.Length > 0 && aciklama.Length < 10)
            {
                Yanit(context, 400, new { hata = "'aciklama' en az 10 karakter olmalıdır." });
                return;
            }

            string yeniAciklama = aciklama.Length > 0 ? aciklama : Convert.ToString(t["ACIKLAMA"]);
            string yeniOncelik = oncelik.Length > 0
                ? (string.Equals(oncelik, "Acil", StringComparison.OrdinalIgnoreCase) ? "Acil" : "Normal")
                : Convert.ToString(t["ONCELIK_DURUMU"]);

            Veritabani.Calistir("UPDATE TALEPLER SET ACIKLAMA = @a, ONCELIK_DURUMU = @o WHERE IS_TALEBI_ID = @id",
                "@a", yeniAciklama, "@o", yeniOncelik, "@id", id);

            Gunluk.Islem("API_ARIZA_GUNCELLENDI", Convert.ToString(t["IS_TALEP_NO"]));
            Yanit(context, 200, new { mesaj = "Arıza kaydı güncellendi.", id = id, talepNo = Convert.ToString(t["IS_TALEP_NO"]) });
        }

        private static void KayitSil(HttpContext context, OturumKullanicisi k, int id)
        {
            if (!k.SefMi)
            {
                Yanit(context, 403, new { hata = "Kayıt silme/iptal yetkisi yalnızca Bakım Onarım Şefi'ne aittir." });
                return;
            }

            DataRow t = Talep.Getir(id);
            if (t == null)
            {
                Yanit(context, 404, new { hata = "Arıza kaydı bulunamadı." });
                return;
            }

            string no = Convert.ToString(t["IS_TALEP_NO"]);
            if (Convert.ToString(t["DURUM"]) == TalepDurumu.Iptal)
            {
                TalepTemizligi.TekTalebiKaliciSil(id, no);
                Yanit(context, 200, new { mesaj = "İptal edilmiş arıza kaydı kalıcı olarak silindi.", id = id, talepNo = no });
                return;
            }

            Talep.HareketEkle(id, IslemTuru.IptalEtme, TalepDurumu.Iptal, "API üzerinden iptal edildi.", null, false, "KAPANIS_TARIHI = GETDATE()");
            Gunluk.Islem("API_ARIZA_IPTAL", no);
            Yanit(context, 200, new { mesaj = "Arıza kaydı iptal edildi.", id = id, talepNo = no });
        }

        private static Dictionary<string, object> GovdeOku(HttpContext context)
        {
            using (var sr = new StreamReader(context.Request.InputStream, Encoding.UTF8))
            {
                string raw = sr.ReadToEnd();
                if (string.IsNullOrWhiteSpace(raw)) return new Dictionary<string, object>();
                return Json.Deserialize<Dictionary<string, object>>(raw) ?? new Dictionary<string, object>();
            }
        }

        private static string MetinAl(Dictionary<string, object> d, string anahtar)
        {
            object v;
            return d.TryGetValue(anahtar, out v) && v != null ? v.ToString().Trim() : "";
        }

        private static int SayiAl(Dictionary<string, object> d, string anahtar)
        {
            object v;
            int sayi;
            return d.TryGetValue(anahtar, out v) && v != null && int.TryParse(v.ToString(), out sayi) ? sayi : 0;
        }

        private static Dictionary<string, object> SatirSozlugu(DataRow r)
        {
            return new Dictionary<string, object>
            {
                { "id", Convert.ToInt32(r["IS_TALEBI_ID"]) },
                { "talepNo", Convert.ToString(r["IS_TALEP_NO"]) },
                { "aciklama", Convert.ToString(r["ACIKLAMA"]) },
                { "oncelik", Convert.ToString(r["ONCELIK_DURUMU"]) },
                { "durum", Convert.ToString(r["DURUM"]) },
                { "birim", r["Birim_adi"] == DBNull.Value ? null : Convert.ToString(r["Birim_adi"]) },
                { "ekipmanKodu", r["Ekipman_kodu"] == DBNull.Value ? null : Convert.ToString(r["Ekipman_kodu"]) },
                { "ekipmanAdi", r["Ekipman_adi"] == DBNull.Value ? null : Convert.ToString(r["Ekipman_adi"]) },
                { "arizaKodu", r["Ariza_kodu"] == DBNull.Value ? null : Convert.ToString(r["Ariza_kodu"]) },
                { "arizaAdi", r["Ariza_adi"] == DBNull.Value ? null : Convert.ToString(r["Ariza_adi"]) },
                { "olusturmaTarihi", Convert.ToDateTime(r["OLUSTURMA_TARIHI"]).ToString("yyyy-MM-dd HH:mm:ss") }
            };
        }

        private static void Yanit(HttpContext context, int statusCode, object veri)
        {
            context.Response.StatusCode = statusCode;
            context.Response.TrySkipIisCustomErrors = true;
            context.Response.Write(Json.Serialize(veri));
        }
    }
}
