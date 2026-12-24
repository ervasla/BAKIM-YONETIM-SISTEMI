using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.UI.WebControls;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    /// <summary>
    /// Arıza kaydının detayı, geçmişi ve role/duruma göre yapılabilecek işlemler.
    /// Her işlem sunucu tarafında yeniden yetki ve durum kontrolünden geçer;
    /// butonların gizlenmesi tek başına güvenlik önlemi olarak kullanılmaz.
    /// </summary>
    public partial class ArizaTalepDetay : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "ARIZA_DETAY"; } }

        private const int MinMetin = 10;
        private int TalepId { get { return SorguId(); } }
        private DataRow _talep;

        protected void Page_Load(object sender, EventArgs e)
        {
            _talep = Talep.Getir(TalepId);
            if (!Talep.GorebilirMi(_talep, Kullanici))
            {
                if (_talep != null) Gunluk.Islem("YETKISIZ_ERISIM", "Arıza kaydı #" + TalepId);
                Response.StatusCode = 404;
                Server.Transfer("~/Hata.aspx?kod=404");
                return;
            }

            if (!IsPostBack)
            {
                Doldur();
                PersonelVeDanismanListeleri();
            }
            IslemleriAyarla();
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            // İşlem sonrasında sayfa yeniden çizilmeden önce güncel veriler okunur
            if (IsPostBack && pnlHata.Visible)
            {
                _talep = Talep.Getir(TalepId);
                Doldur();
                IslemleriAyarla();
            }
        }

        // ------------------------------------------------------------------ Görüntüleme

        private string Durum { get { return _talep["DURUM"].ToString(); } }

        private int? Sayi(string sutun)
        {
            return _talep[sutun] == DBNull.Value ? (int?)null : Convert.ToInt32(_talep[sutun]);
        }

        private void Doldur()
        {
            var t = _talep;
            Title = t["IS_TALEP_NO"].ToString();
            litNo.Text = Bicim.Html(t["IS_TALEP_NO"]);
            litOncelik.Text = Bicim.Oncelik(t["ONCELIK_DURUMU"]);
            litDurum.Text = Bicim.Durum(t["DURUM"]);
            litAciklama.Text = Bicim.Paragraf(t["ACIKLAMA"]);
            litBirim.Text = Bicim.BosIse(t["Birim_adi"]);
            litEkipman.Text = t["Ekipman_kodu"] == DBNull.Value ? "-"
                : Bicim.Html(t["Ekipman_kodu"] + " - " + t["Ekipman_adi"]) +
                  (t["Ekipman_konum"] == DBNull.Value ? "" : "<div class=\"small text-muted fw-normal\">" + Bicim.Html(t["Ekipman_konum"]) + "</div>");
            litArizaTuru.Text = t["Ariza_kodu"] == DBNull.Value ? "-" : Bicim.Html(t["Ariza_kodu"] + " - " + t["Ariza_adi"]);

            string zaman = Bicim.Tarih(t["TALEP_TARIHI"]);
            if (t["TALEP_SAATI"] != DBNull.Value) zaman += " " + ((TimeSpan)t["TALEP_SAATI"]).ToString(@"hh\:mm");
            litArizaZamani.Text = zaman;
            litBildiren.Text = Bicim.BosIse(t["OLUSTURAN_ADI"]);
            litAtanan.Text = Bicim.BosIse(t["ATANAN_ADI"], "<span class=\"text-muted\">Henüz atanmadı</span>");
            if (t["ATANAN_ADI"] == DBNull.Value) litAtanan.Text = "<span class=\"text-muted\">Henüz atanmadı</span>";
            litDurdu.Text = Bicim.BosIse(t["EKIPMAN_DURUMU"]) + " / " + Bicim.BosIse(t["UNITE_DURUMU"]);
            litBeklenen.Text = Bicim.Tarih(t["BEKLENEN_BAKIM_TARIHI"]);

            string kartlama = Convert.ToString(t["KARTLAMA_ACIKLAMASI"]);
            phKartlama.Visible = !string.IsNullOrWhiteSpace(kartlama);
            if (phKartlama.Visible)
            {
                string rozet = "";
                if (kartlama.IndexOf("KIRMIZI ETİKET", StringComparison.OrdinalIgnoreCase) >= 0)
                    rozet = "<span class=\"badge rounded-pill bg-danger me-2\">KIRMIZI ETİKET</span>";
                else if (kartlama.IndexOf("SARI ETİKET", StringComparison.OrdinalIgnoreCase) >= 0)
                    rozet = "<span class=\"badge rounded-pill bg-warning text-dark me-2\">SARI ETİKET</span>";

                if (Durum == TalepDurumu.Cozuldu || Durum == TalepDurumu.Kapatildi)
                    rozet += "<span class=\"badge rounded-pill bg-success me-2\">YEŞİL ETİKET • Devreye Alınabilir</span>";

                litKartlama.Text = rozet + Bicim.Html(kartlama);
            }

            phDanismanBilgi.Visible = t["DANISMAN_ID"] != DBNull.Value;
            litDanisman.Text = Bicim.Html(t["DANISMAN_ADI"]) +
                (t["DANISMAN_FIRMA"] == DBNull.Value ? "" : "<div class=\"small text-muted fw-normal\">" + Bicim.Html(t["DANISMAN_FIRMA"]) + "</div>");

            litOlusturma.Text = Bicim.TarihSaat(t["OLUSTURMA_TARIHI"]);
            litSonGuncelleme.Text = Bicim.TarihSaat(t["SON_GUNCELLEME"]);
            litCozum.Text = Bicim.TarihSaat(t["COZUM_TARIHI"]);
            litKapanis.Text = Bicim.TarihSaat(t["KAPANIS_TARIHI"]);

            // Fotoğraflar: kayıt anında eklenenler üstte, işlemlerle eklenenler geçmişte gösterilir
            DataTable fotolar = Veritabani.Tablo(
                "SELECT FOTO_ID, HAREKET_ID FROM TALEP_FOTOGRAFLARI WHERE IS_TALEBI_ID = @t ORDER BY FOTO_ID", "@t", TalepId);
            _hareketFotolari = fotolar.AsEnumerable()
                .Where(r => r["HAREKET_ID"] != DBNull.Value)
                .GroupBy(r => Convert.ToInt32(r["HAREKET_ID"]))
                .ToDictionary(g => g.Key, g => g.Select(r => Convert.ToInt32(r["FOTO_ID"])).ToList());
            var genelFotolar = fotolar.AsEnumerable().Where(r => r["HAREKET_ID"] == DBNull.Value)
                .Select(r => Convert.ToInt32(r["FOTO_ID"])).ToList();
            phFotolar.Visible = genelFotolar.Count > 0;
            litFotolar.Text = FotoHtml(genelFotolar);

            // Geçmiş: iç yazışmalar yalnızca yetkili kişilere gösterilir
            bool icGorebilir = Talep.IcYazismaGorebilirMi(t, Kullanici);
            rptGecmis.DataSource = Veritabani.Tablo(@"
                SELECT H.*, (K.ADI + ' ' + K.SOYADI) AS KULLANICI_ADSOYAD, K.ROL_ID
                FROM TALEP_HAREKETLERI H LEFT JOIN KULLANICI K ON K.KULLANICI_ID = H.KULLANICI_ID
                WHERE H.IS_TALEBI_ID = @t AND (H.IC_YAZISMA = 0 OR @ic = 1)
                ORDER BY H.HAREKET_ID DESC", "@t", TalepId, "@ic", icGorebilir ? 1 : 0);
            rptGecmis.DataBind();

            IletisimDoldur();
        }

        private Dictionary<int, List<int>> _hareketFotolari = new Dictionary<int, List<int>>();

        private string FotoHtml(IEnumerable<int> fotoIdleri)
        {
            var sb = new StringBuilder();
            foreach (int id in fotoIdleri)
            {
                string url = ResolveUrl("~/Foto.ashx?id=" + id);
                sb.AppendFormat("<a href=\"{0}\" target=\"_blank\" rel=\"noopener\"><img src=\"{0}&k=1\" alt=\"Arıza fotoğrafı\" loading=\"lazy\" /></a>", url);
            }
            return sb.ToString();
        }

        protected string HareketMetni(object veri)
        {
            var r = (DataRowView)veri;
            var sb = new StringBuilder();
            bool sebepVar = r["ARIZA_SEBEBI"] != DBNull.Value && r["ARIZA_SEBEBI"].ToString().Length > 0;
            bool aciklamaVar = r["ACIKLAMA"] != DBNull.Value && r["ACIKLAMA"].ToString().Length > 0;
            string tur = r["ISLEM_TURU"].ToString();

            if (sebepVar || (aciklamaVar && tur != IslemTuru.Olusturma))
            {
                sb.Append("<div class=\"metin\">");
                if (sebepVar)
                    sb.Append("<strong>Arıza Sebebi</strong>").Append(Bicim.Paragraf(r["ARIZA_SEBEBI"]));
                if (aciklamaVar && tur != IslemTuru.Olusturma)
                {
                    if (sebepVar) sb.Append("<strong class=\"mt-2\">Yapılan İşlem / Detay</strong>");
                    sb.Append(Bicim.Paragraf(r["ACIKLAMA"]));
                }
                sb.Append("</div>");
            }

            List<int> fotolar;
            if (_hareketFotolari.TryGetValue(Convert.ToInt32(r["HAREKET_ID"]), out fotolar))
                sb.Append("<div class=\"foto-izgara\">").Append(FotoHtml(fotolar)).Append("</div>");
            return sb.ToString();
        }

        protected string HareketIkonu(object tur)
        {
            switch (Convert.ToString(tur))
            {
                case IslemTuru.Olusturma: return "fa-flag";
                case IslemTuru.Ustlenme: return "fa-hand";
                case IslemTuru.Atama: return "fa-user-plus";
                case IslemTuru.IncelemeBasladi: return "fa-magnifying-glass";
                case IslemTuru.DurumBildirimi: return "fa-clipboard-check";
                case IslemTuru.DanismanaAktarma: return "fa-handshake";
                case IslemTuru.DanismanDegerlendirme: return "fa-user-tie";
                case IslemTuru.Mesaj: return "fa-comments";
                case IslemTuru.Kapatma: return "fa-circle-check";
                case IslemTuru.YenidenAcma: return "fa-rotate";
                case IslemTuru.IptalEtme: return "fa-ban";
                default: return "fa-comment";
            }
        }

        private void IletisimDoldur()
        {
            var t = _talep;
            var sb = new StringBuilder();

            // Şef ve atanan personel danışmanın iletişim bilgilerini görür
            if (t["DANISMAN_ID"] != DBNull.Value && (Kullanici.SefMi || Sayi("ATANAN_PERSONEL_ID") == Kullanici.KullaniciId))
                sb.Append(KisiHtml("Dış Danışman", t["DANISMAN_ADI"], t["DANISMAN_FIRMA"], t["DANISMAN_TELEFON"], t["DANISMAN_EPOSTA"]));

            // Danışman ve bakım personeli, kaydı bildiren kişiye ve şeflere ulaşabilir
            if (Kullanici.DanismanMi || Kullanici.BakimPersoneliMi || Kullanici.SefMi)
            {
                if (Kullanici.DanismanMi || Kullanici.BakimPersoneliMi)
                    foreach (DataRow s in Veritabani.Tablo(
                        "SELECT (ADI + ' ' + SOYADI) AD, TELEFON, EPOSTA FROM KULLANICI WHERE ROL_ID = 3 AND KAYIT_DURUM = 1").Rows)
                        sb.Append(KisiHtml("Bakım Onarım Şefi", s["AD"], null, s["TELEFON"], s["EPOSTA"]));

                if (!Kullanici.DanismanMi)
                    sb.Append(KisiHtml("Bildiren", t["OLUSTURAN_ADI"], t["Birim_adi"], t["OLUSTURAN_TELEFON"], null));
            }

            phIletisim.Visible = sb.Length > 0;
            litIletisim.Text = sb.ToString();
        }

        private static string KisiHtml(string unvan, object ad, object alt, object tel, object eposta)
        {
            var sb = new StringBuilder("<div class=\"mb-3\"><div class=\"text-muted\">" + Bicim.Html(unvan) + "</div>");
            sb.Append("<strong>" + Bicim.BosIse(ad) + "</strong>");
            if (alt != null && alt != DBNull.Value) sb.Append("<div class=\"text-muted\">" + Bicim.Html(alt) + "</div>");
            if (tel != null && tel != DBNull.Value && tel.ToString().Length > 0)
                sb.AppendFormat("<div><a href=\"tel:{0}\"><i class=\"fa-solid fa-phone me-1\"></i>{1}</a></div>",
                    HttpUtility.HtmlAttributeEncode(tel.ToString().Replace(" ", "")), Bicim.Html(tel));
            if (eposta != null && eposta != DBNull.Value && eposta.ToString().Length > 0)
                sb.AppendFormat("<div><a href=\"mailto:{0}\"><i class=\"fa-regular fa-envelope me-1\"></i>{1}</a></div>",
                    HttpUtility.HtmlAttributeEncode(eposta.ToString()), Bicim.Html(eposta));
            return sb.Append("</div>").ToString();
        }

        private void PersonelVeDanismanListeleri()
        {
            ddlPersonel.Items.Clear();
            ddlPersonel.Items.Add(new ListItem("Personel seçiniz", ""));
            foreach (DataRow r in Veritabani.Tablo(@"
                SELECT K.KULLANICI_ID, (K.ADI + ' ' + K.SOYADI) AD, K.ROL_ID,
                       (SELECT COUNT(*) FROM TALEPLER T WHERE T.ATANAN_PERSONEL_ID = K.KULLANICI_ID
                          AND T.KAYIT_DURUMU = 1 AND T.DURUM IN ('ATANDI','INCELENIYOR','DEVAM_EDIYOR')) AKTIF_IS
                FROM KULLANICI K WHERE K.ROL_ID IN (2, 3) AND K.KAYIT_DURUM = 1 ORDER BY K.ROL_ID, K.ADI").Rows)
            {
                string metin = r["AD"] + (Convert.ToInt32(r["ROL_ID"]) == Roller.Sef ? " (Şef)" : "") + " — " + r["AKTIF_IS"] + " aktif iş";
                ddlPersonel.Items.Add(new ListItem(metin, r["KULLANICI_ID"].ToString()));
            }

            ddlDanisman.Items.Clear();
            ddlDanisman.Items.Add(new ListItem("Danışman seçiniz", ""));
            foreach (DataRow r in Veritabani.Tablo(@"
                SELECT KULLANICI_ID, ADI + ' ' + SOYADI + ISNULL(' (' + FIRMA_ADI + ')', '') AD
                FROM KULLANICI WHERE ROL_ID = 4 AND KAYIT_DURUM = 1 ORDER BY ADI").Rows)
                ddlDanisman.Items.Add(new ListItem(r["AD"].ToString(), r["KULLANICI_ID"].ToString()));
        }

        /// <summary>Kullanıcının rolüne ve kaydın durumuna göre işlem butonlarını gösterir.</summary>
        private void IslemleriAyarla()
        {
            var k = Kullanici;
            string d = Durum;
            bool aktif = TalepDurumu.AktifMi(d);

            btnUstlen.Visible = Talep.UstlenebilirMi(_talep, k);
            btnIncelemeBasla.Visible = Talep.DurumBildirebilirMi(_talep, k) && d == TalepDurumu.Atandi;
            phDurumBildir.Visible = Talep.DurumBildirebilirMi(_talep, k);
            if (phDurumBildir.Visible)
            {
                string oncekiSebep = OncekiArizaSebebi();
                bool sebepVar = !string.IsNullOrWhiteSpace(oncekiSebep);
                phSebepAlani.Visible = !sebepVar;
                phOncekiSebep.Visible = sebepVar;
                if (sebepVar)
                {
                    litOncekiSebep.Text = Bicim.Html(oncekiSebep);
                    litDurumZorunluBilgi.Text = "Arıza sebebi daha önce kaydedildiği için yalnızca yapılan işlem alanı sorulmaktadır. Arıza çözüldü seçilirse yapılan işlem zorunludur (en az 10 karakter).";
                }
            }
            phDanismanDegerlendir.Visible = Talep.DanismanDegerlendirebilirMi(_talep, k);

            phAta.Visible = k.SefMi && aktif && d != TalepDurumu.Cozuldu;
            litAtaBaslik.Text = _talep["ATANAN_PERSONEL_ID"] == DBNull.Value ? "Personele Ata" : "Başka Personele Ata";
            phDanismanaAktar.Visible = k.SefMi && aktif && d != TalepDurumu.Danismanda && d != TalepDurumu.Cozuldu;
            phKapat.Visible = k.SefMi && d == TalepDurumu.Cozuldu;
            phYenidenAc.Visible = k.SefMi && (d == TalepDurumu.Cozuldu || d == TalepDurumu.Kapatildi);
            phIptal.Visible = k.SefMi && aktif;
            phKaliciSil.Visible = k.SefMi && d == TalepDurumu.Iptal;
            phNotEkle.Visible = aktif && Sayi("OLUSTURAN_ID") == k.KullaniciId && !k.SefMi;
            phMesaj.Visible = aktif && Talep.IcYazismaGorebilirMi(_talep, k);

            bool islemVar = btnUstlen.Visible || btnIncelemeBasla.Visible || phDurumBildir.Visible || phDanismanDegerlendir.Visible
                         || phAta.Visible || phDanismanaAktar.Visible || phKapat.Visible || phYenidenAc.Visible
                         || phIptal.Visible || phKaliciSil.Visible || phNotEkle.Visible;
            pnlIslemYok.Visible = !islemVar;
        }

        // ------------------------------------------------------------------ İşlemler

        private void Tamam(string mesaj)
        {
            SonrakiSayfadaMesaj(mesaj);
            Yonlendir("~/ArizaTalepDetay?id=" + TalepId);
        }

        private void Hata(string mesaj)
        {
            pnlHata.Visible = true;
            litHata.Text = Server.HtmlEncode(mesaj);
        }

        private string No { get { return _talep["IS_TALEP_NO"].ToString(); } }

        protected void btnUstlen_Click(object sender, EventArgs e)
        {
            if (!Talep.UstlenebilirMi(_talep, Kullanici)) { Hata("Bu kayıt artık üstlenilemez."); return; }

            // Aynı anda iki kişinin üstlenmesini önlemek için koşullu güncelleme
            int etkilenen = Veritabani.Calistir(@"UPDATE TALEPLER SET ATANAN_PERSONEL_ID = @k, ATAMA_TARIHI = GETDATE()
                WHERE IS_TALEBI_ID = @id AND DURUM = 'ACIK' AND ATANAN_PERSONEL_ID IS NULL",
                "@k", Kullanici.KullaniciId, "@id", TalepId);
            if (etkilenen == 0) { Hata("Bu kayıt az önce başka bir personel tarafından üstlenildi."); return; }

            Talep.HareketEkle(TalepId, IslemTuru.Ustlenme, TalepDurumu.Atandi, null);
            Gunluk.Islem("ARIZA_USTLENILDI", No);
            Bildirim.Gonder(Talep.IlgiliKisiler(_talep, sefler: true, olusturan: true, atanan: false, danisman: false), TalepId,
                No + " numaralı arıza " + Kullanici.AdSoyad + " tarafından üstlenildi.");
            Tamam("Arıza üzerinize alındı. İlk kontrolü yaptıktan sonra durum bildirimi verin.");
        }

        protected void btnIncelemeBasla_Click(object sender, EventArgs e)
        {
            if (!Talep.DurumBildirebilirMi(_talep, Kullanici) || Durum != TalepDurumu.Atandi) { Hata("Bu işlem yapılamaz."); return; }

            Talep.HareketEkle(TalepId, IslemTuru.IncelemeBasladi, TalepDurumu.Inceleniyor, null);
            Bildirim.Gonder(Talep.IlgiliKisiler(_talep, sefler: false, olusturan: true, atanan: false, danisman: false), TalepId,
                No + " numaralı arızanız için inceleme başladı.");
            Tamam("Kayıt 'İnceleniyor' durumuna alındı.");
        }

        private string OncekiArizaSebebi()
        {
            object d = Veritabani.Deger(@"
                SELECT TOP 1 ARIZA_SEBEBI
                FROM TALEP_HAREKETLERI
                WHERE IS_TALEBI_ID = @t AND ARIZA_SEBEBI IS NOT NULL AND LTRIM(RTRIM(ARIZA_SEBEBI)) <> N''
                ORDER BY HAREKET_ID DESC", "@t", TalepId);
            return d == null ? null : d.ToString();
        }

        protected void btnDurumKaydet_Click(object sender, EventArgs e)
        {
            if (!Talep.DurumBildirebilirMi(_talep, Kullanici)) { Hata("Bu kayıt için durum bildirme yetkiniz yok."); return; }

            string sonuc = rblSonuc.SelectedValue;
            bool oncekiSebepVar = !string.IsNullOrWhiteSpace(OncekiArizaSebebi());
            string sebep = oncekiSebepVar ? "" : txtSebep.Text.Trim();
            string detay = txtDetay.Text.Trim();

            if (sonuc != TalepDurumu.Cozuldu && sonuc != TalepDurumu.DevamEdiyor) { Hata("Lütfen sonucu seçin: çözüldü veya devam ediyor."); return; }
            bool cozuldu = sonuc == TalepDurumu.Cozuldu;
            if (cozuldu && !oncekiSebepVar && sebep.Length < MinMetin) { Hata("Arıza çözüldü seçildiğinde arıza sebebi zorunludur (en az " + MinMetin + " karakter)."); return; }
            if (cozuldu && detay.Length < MinMetin) { Hata("Arıza çözüldü seçildiğinde yapılan işlem zorunludur (en az " + MinMetin + " karakter)."); return; }
            string fotoHatasi = Fotograf.Dogrula(fuDurumFoto.PostedFiles);
            if (fotoHatasi != null) { Hata(fotoHatasi); return; }

            int hareketId = Talep.HareketEkle(TalepId, IslemTuru.DurumBildirimi, sonuc,
                detay.Length == 0 ? null : detay, sebep.Length == 0 ? null : sebep, false,
                cozuldu ? "COZUM_TARIHI = GETDATE()" : null);
            Talep.FotograflariKaydet(TalepId, hareketId, fuDurumFoto.PostedFiles);

            Gunluk.Islem("ARIZA_DURUM_BILDIRIMI", No + " → " + TalepDurumu.Ad(sonuc));
            Bildirim.Gonder(Talep.IlgiliKisiler(_talep, sefler: true, olusturan: true, atanan: false, danisman: false), TalepId,
                No + (cozuldu ? " numaralı arıza çözüldü (şef onayı bekleniyor)." : " numaralı arıza çözülemedi, çalışma devam ediyor."));
            Tamam(cozuldu ? "Çözüm bildirimi kaydedildi. Kayıt şef onayına gönderildi." : "Durum 'Devam Ediyor' olarak kaydedildi.");
        }

        protected void btnDanismanKaydet_Click(object sender, EventArgs e)
        {
            if (!Talep.DanismanDegerlendirebilirMi(_talep, Kullanici)) { Hata("Bu kayıt için değerlendirme yetkiniz yok."); return; }

            string sonuc = rblDanismanSonuc.SelectedValue;
            string sebep = txtDanismanSebep.Text.Trim();
            string detay = txtDanismanDetay.Text.Trim();

            if (sonuc != "COZULDU" && sonuc != "SURUYOR") { Hata("Lütfen sonucu seçin."); return; }
            bool cozuldu = sonuc == "COZULDU";
            if (cozuldu && sebep.Length < MinMetin) { Hata("Arıza çözüldü seçildiğinde arıza sebebi / teşhis zorunludur (en az " + MinMetin + " karakter)."); return; }
            if (cozuldu && detay.Length < MinMetin) { Hata("Arıza çözüldü seçildiğinde yapılan işlem / öneri zorunludur (en az " + MinMetin + " karakter)."); return; }
            string fotoHatasi = Fotograf.Dogrula(fuDanismanFoto.PostedFiles);
            if (fotoHatasi != null) { Hata(fotoHatasi); return; }

            int hareketId = Talep.HareketEkle(TalepId, IslemTuru.DanismanDegerlendirme,
                cozuldu ? TalepDurumu.Cozuldu : null,
                detay.Length == 0 ? null : detay, sebep.Length == 0 ? null : sebep, false,
                cozuldu ? "COZUM_TARIHI = GETDATE()" : null);
            Talep.FotograflariKaydet(TalepId, hareketId, fuDanismanFoto.PostedFiles);

            Gunluk.Islem("DANISMAN_DEGERLENDIRME", No + (cozuldu ? " → Çözüldü" : " → ara rapor"));
            Bildirim.Gonder(Talep.IlgiliKisiler(_talep, sefler: true, olusturan: false, atanan: true, danisman: false), TalepId,
                No + (cozuldu ? " numaralı arıza dış danışman tarafından çözüldü." : " için dış danışman ara rapor ekledi."));
            Tamam("Değerlendirmeniz kaydedildi.");
        }

        protected void btnAta_Click(object sender, EventArgs e)
        {
            if (!Kullanici.SefMi || !TalepDurumu.AktifMi(Durum)) { Hata("Bu işlem yapılamaz."); return; }
            int personelId;
            if (!int.TryParse(ddlPersonel.SelectedValue, out personelId)) { Hata("Lütfen bir personel seçin."); return; }

            DataRow p = Veritabani.Satir("SELECT (ADI + ' ' + SOYADI) AD FROM KULLANICI WHERE KULLANICI_ID = @k AND ROL_ID IN (2, 3) AND KAYIT_DURUM = 1",
                "@k", personelId);
            if (p == null) { Hata("Seçilen personel geçerli değil."); return; }

            Talep.HareketEkle(TalepId, IslemTuru.Atama, TalepDurumu.Atandi,
                p["AD"] + " personeline atandı." + (txtAtaNot.Text.Trim().Length > 0 ? "\n" + txtAtaNot.Text.Trim() : ""),
                null, false, "ATANAN_PERSONEL_ID = @p, ATAMA_TARIHI = GETDATE()", "@p", personelId);

            Gunluk.Islem("ARIZA_ATANDI", No + " → " + p["AD"]);
            Bildirim.Gonder(personelId, TalepId, No + " numaralı arıza size atandı." + (Convert.ToString(_talep["ONCELIK_DURUMU"]) == "Acil" ? " (ACİL)" : ""));
            Bildirim.Gonder(Talep.IlgiliKisiler(_talep, sefler: false, olusturan: true, atanan: false, danisman: false), TalepId,
                No + " numaralı arızanız bakım personeline atandı.");
            Tamam("Kayıt " + p["AD"] + " personeline atandı.");
        }

        protected void btnAktar_Click(object sender, EventArgs e)
        {
            if (!Kullanici.SefMi || !TalepDurumu.AktifMi(Durum) || Durum == TalepDurumu.Danismanda) { Hata("Bu işlem yapılamaz."); return; }
            int danismanId;
            if (!int.TryParse(ddlDanisman.SelectedValue, out danismanId)) { Hata("Lütfen bir dış danışman seçin."); return; }
            string not = txtAktarNot.Text.Trim();
            if (not.Length < MinMetin) { Hata("Aktarma gerekçesi zorunludur (en az " + MinMetin + " karakter)."); return; }

            DataRow d = Veritabani.Satir("SELECT (ADI + ' ' + SOYADI) AD FROM KULLANICI WHERE KULLANICI_ID = @k AND ROL_ID = 4 AND KAYIT_DURUM = 1",
                "@k", danismanId);
            if (d == null) { Hata("Seçilen danışman geçerli değil."); return; }

            Talep.HareketEkle(TalepId, IslemTuru.DanismanaAktarma, TalepDurumu.Danismanda, not, null, false,
                "DANISMAN_ID = @d", "@d", danismanId);

            Gunluk.Islem("DANISMANA_AKTARILDI", No + " → " + d["AD"]);
            Bildirim.Gonder(danismanId, TalepId, No + " numaralı arıza kaydı değerlendirmeniz için size aktarıldı.");
            Bildirim.Gonder(Talep.IlgiliKisiler(_talep, sefler: false, olusturan: true, atanan: true, danisman: false), TalepId,
                No + " numaralı arıza için dış danışman desteği alınıyor.");
            Tamam("Kayıt dış danışmana aktarıldı. İletişim bilgileri sağdaki kartta yer alıyor.");
        }

        protected void btnKapat_Click(object sender, EventArgs e)
        {
            if (!Kullanici.SefMi || Durum != TalepDurumu.Cozuldu) { Hata("Yalnızca çözülmüş kayıtlar kapatılabilir."); return; }

            Talep.HareketEkle(TalepId, IslemTuru.Kapatma, TalepDurumu.Kapatildi, txtKapatNot.Text.Trim(), null, false, "KAPANIS_TARIHI = GETDATE()");
            Gunluk.Islem("ARIZA_KAPATILDI", No);
            Bildirim.Gonder(Talep.IlgiliKisiler(_talep, sefler: false), TalepId, No + " numaralı arıza kaydı kapatıldı.");
            Tamam("Kayıt kapatıldı.");
        }

        protected void btnYenidenAc_Click(object sender, EventArgs e)
        {
            if (!Kullanici.SefMi || (Durum != TalepDurumu.Cozuldu && Durum != TalepDurumu.Kapatildi)) { Hata("Bu kayıt yeniden açılamaz."); return; }
            string not = txtYenidenAcNot.Text.Trim();
            if (not.Length < MinMetin) { Hata("Yeniden açma sebebi zorunludur (en az " + MinMetin + " karakter)."); return; }

            string yeni = _talep["ATANAN_PERSONEL_ID"] == DBNull.Value ? TalepDurumu.Acik : TalepDurumu.Atandi;
            Talep.HareketEkle(TalepId, IslemTuru.YenidenAcma, yeni, not, null, false, "COZUM_TARIHI = NULL, KAPANIS_TARIHI = NULL");
            Gunluk.Islem("ARIZA_YENIDEN_ACILDI", No);
            Bildirim.Gonder(Talep.IlgiliKisiler(_talep, sefler: false, olusturan: true, atanan: true, danisman: false), TalepId,
                No + " numaralı arıza kaydı yeniden açıldı: " + not);
            Tamam("Kayıt yeniden açıldı.");
        }

        protected void btnIptal_Click(object sender, EventArgs e)
        {
            if (!Kullanici.SefMi || !TalepDurumu.AktifMi(Durum)) { Hata("Bu kayıt iptal edilemez."); return; }
            string not = txtIptalNot.Text.Trim();
            if (not.Length < MinMetin) { Hata("İptal sebebi zorunludur (en az " + MinMetin + " karakter)."); return; }

            Talep.HareketEkle(TalepId, IslemTuru.IptalEtme, TalepDurumu.Iptal, not, null, false, "KAPANIS_TARIHI = GETDATE()");
            Gunluk.Islem("ARIZA_IPTAL", No);
            Bildirim.Gonder(Talep.IlgiliKisiler(_talep, sefler: false), TalepId, No + " numaralı arıza kaydı iptal edildi: " + not);
            Tamam("Kayıt iptal edildi. 7 gün içinde sistemden kalıcı olarak silinecektir.");
        }

        protected void btnKaliciSil_Click(object sender, EventArgs e)
        {
            if (!Kullanici.SefMi || Durum != TalepDurumu.Iptal)
            {
                Hata("Yalnızca iptal edilmiş kayıtlar kalıcı olarak silinebilir.");
                return;
            }

            string no = No;
            TalepTemizligi.TekTalebiKaliciSil(TalepId, no);
            SonrakiSayfadaMesaj(no + " numaralı iptal edilmiş arıza kaydı kalıcı olarak silindi.");
            Yonlendir("~/ArizaTakipListesi");
        }

        protected void btnNotEkle_Click(object sender, EventArgs e)
        {
            if (!TalepDurumu.AktifMi(Durum) || Sayi("OLUSTURAN_ID") != Kullanici.KullaniciId) { Hata("Bu işlem yapılamaz."); return; }
            string not = txtNot.Text.Trim();
            bool fotoVar = fuNotFoto.PostedFiles.Any(f => f.ContentLength > 0);
            if (not.Length == 0 && !fotoVar) { Hata("Lütfen bir açıklama yazın veya fotoğraf ekleyin."); return; }
            string fotoHatasi = Fotograf.Dogrula(fuNotFoto.PostedFiles);
            if (fotoHatasi != null) { Hata(fotoHatasi); return; }

            int hareketId = Talep.HareketEkle(TalepId, IslemTuru.Not, null, not.Length > 0 ? not : "Fotoğraf eklendi.");
            Talep.FotograflariKaydet(TalepId, hareketId, fuNotFoto.PostedFiles);
            Bildirim.Gonder(Talep.IlgiliKisiler(_talep, sefler: true, olusturan: false, atanan: true, danisman: false), TalepId,
                No + " numaralı arızaya bildiren tarafından ek bilgi eklendi.");
            Tamam("Ek bilgi kayda eklendi.");
        }

        protected void btnMesaj_Click(object sender, EventArgs e)
        {
            if (!TalepDurumu.AktifMi(Durum) || !Talep.IcYazismaGorebilirMi(_talep, Kullanici)) { Hata("Bu işlem yapılamaz."); return; }
            string mesaj = txtMesaj.Text.Trim();
            if (mesaj.Length == 0) { Hata("Mesaj boş olamaz."); return; }

            Talep.HareketEkle(TalepId, IslemTuru.Mesaj, null, mesaj, null, true);
            Bildirim.Gonder(Talep.IlgiliKisiler(_talep, sefler: true, olusturan: false, atanan: true, danisman: true), TalepId,
                No + " için yeni mesaj (" + Kullanici.AdSoyad + "): " + (mesaj.Length > 80 ? mesaj.Substring(0, 80) + "..." : mesaj));
            Tamam("Mesajınız gönderildi.");
        }
    }
}
