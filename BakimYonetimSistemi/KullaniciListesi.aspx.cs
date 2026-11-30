using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    /// <summary>
    /// Kullanıcı yönetimi (yalnızca Bakım Onarım Şefi).
    /// Şifreler hiçbir zaman okunmaz veya gösterilmez; yalnızca yeni geçici şifre belirlenebilir.
    /// </summary>
    public partial class KullaniciListesi : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "KULLANICILAR"; } }

        private int SeciliRol
        {
            get { return ViewState["SeciliRol"] == null ? 0 : (int)ViewState["SeciliRol"]; }
            set { ViewState["SeciliRol"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                KullaniciTemizligi.SuresiDolanlariSil(true);
                SecimListeleriniDoldur();
                Listele();

                // Şifre sıfırlama bildiriminden gelindiyse o kullanıcının şifre penceresi açılır
                string talepEden = Request.QueryString["sifre"];
                if (!string.IsNullOrEmpty(talepEden))
                {
                    DataRow k = Veritabani.Satir(
                        "SELECT KULLANICI_ID, ADI, SOYADI, KULLANICI_ADI FROM KULLANICI WHERE KULLANICI_ADI = @ad AND KAYIT_DURUM = 1 AND ANONIMLESTIRILDI = 0",
                        "@ad", talepEden);
                    if (k != null) SifrePenceresiniAc(Convert.ToInt32(k["KULLANICI_ID"]), k["ADI"] + " " + k["SOYADI"], k["KULLANICI_ADI"].ToString());
                    else Mesaj("Şifre talebinde bulunan kullanıcı bulunamadı veya pasif durumda.", MesajTuru.Uyari);
                }
            }
        }

        private void SifrePenceresiniAc(int id, string adSoyad, string kullaniciAdi)
        {
            hfSifreKullaniciId.Value = id.ToString();
            litSifreKullanici.Text = Server.HtmlEncode(adSoyad + " (" + kullaniciAdi + ")");
            pnlSifreHata.Visible = false;
            txtYeniGeciciSifre.Text = "";
            ModalAc("mdlSifre");
        }

        private void SecimListeleriniDoldur()
        {
            ddlRol.Items.Clear();
            foreach (DataRow r in Veritabani.Tablo("SELECT ROL_ID, ROL_ADI FROM ROLLER ORDER BY ROL_ID").Rows)
                ddlRol.Items.Add(new ListItem(r["ROL_ADI"].ToString(), r["ROL_ID"].ToString()));

            ddlBirim.Items.Clear();
            ddlBirim.Items.Add(new ListItem("-- Seçiniz --", ""));
            foreach (DataRow r in Veritabani.Tablo("SELECT Birim_id, Birim_adi FROM BIRIMLER WHERE Kayit_durum = 1 ORDER BY Birim_adi").Rows)
                ddlBirim.Items.Add(new ListItem(r["Birim_adi"].ToString(), r["Birim_id"].ToString()));
        }

        // ------------------------------------------------------------------ Listeleme

        private void Listele()
        {
            var p = new List<object>();
            var sql = new StringBuilder(@"SELECT K.KULLANICI_ID, K.KULLANICI_ADI, K.ADI, K.SOYADI, K.EPOSTA, K.ROL_ID,
                                                 K.FIRMA_ADI, K.SON_GIRIS, K.KAYIT_DURUM, K.ANONIMLESTIRILDI, K.KILIT_BITIS,
                                                 B.Birim_adi
                                          FROM KULLANICI K
                                          LEFT JOIN BIRIMLER B ON B.Birim_id = K.BIRIM_ID
                                          WHERE 1 = 1");
            if (SeciliRol > 0)
            {
                sql.Append(" AND K.ROL_ID = @rol");
                p.AddRange(new object[] { "@rol", SeciliRol });
            }
            if (ddlDurumFiltre.SelectedValue.Length > 0)
            {
                sql.Append(" AND K.KAYIT_DURUM = @durum");
                p.AddRange(new object[] { "@durum", int.Parse(ddlDurumFiltre.SelectedValue) });
            }
            string ara = txtAra.Text.Trim();
            if (ara.Length > 0)
            {
                sql.Append(" AND (K.ADI LIKE @ara OR K.SOYADI LIKE @ara OR K.KULLANICI_ADI LIKE @ara OR (K.ADI + ' ' + K.SOYADI) LIKE @ara)");
                p.AddRange(new object[] { "@ara", "%" + ara + "%" });
            }
            sql.Append(" ORDER BY K.KAYIT_DURUM DESC, CASE WHEN K.ROL_ID = 3 THEN 1 ELSE 0 END DESC, K.ADI, K.SOYADI");

            DataTable dt = Veritabani.Tablo(sql.ToString(), p.ToArray());
            rptKullanicilar.DataSource = dt;
            rptKullanicilar.DataBind();
            rptKullanicilar.Visible = dt.Rows.Count > 0;
            pnlBos.Visible = dt.Rows.Count == 0;
            litToplam.Text = dt.Rows.Count > 0 ? "<strong>" + dt.Rows.Count + "</strong> kullanıcı listeleniyor" : "";

            RolSekmeleriniGuncelle();
        }

        private void RolSekmeleriniGuncelle()
        {
            var sayilar = new Dictionary<int, int>();
            int toplam = 0;
            foreach (DataRow r in Veritabani.Tablo(
                "SELECT ROL_ID, COUNT(*) ADET FROM KULLANICI WHERE KAYIT_DURUM = 1 GROUP BY ROL_ID").Rows)
            {
                sayilar[Convert.ToInt32(r["ROL_ID"])] = Convert.ToInt32(r["ADET"]);
                toplam += Convert.ToInt32(r["ADET"]);
            }

            Sekme(btnRolTumu, 0, "Tümü", toplam);
            Sekme(btnRolPersonel, Roller.Personel, "Personel", Sayi(sayilar, Roller.Personel));
            Sekme(btnRolBakim, Roller.BakimPersoneli, "Bakım Personeli", Sayi(sayilar, Roller.BakimPersoneli));
            Sekme(btnRolSef, Roller.Sef, "Şef", Sayi(sayilar, Roller.Sef));
            Sekme(btnRolDanisman, Roller.Danisman, "Dış Danışman", Sayi(sayilar, Roller.Danisman));
        }

        private static int Sayi(Dictionary<int, int> d, int rol)
        {
            int s;
            return d.TryGetValue(rol, out s) ? s : 0;
        }

        private void Sekme(LinkButton b, int rol, string ad, int adet)
        {
            b.CssClass = SeciliRol == rol ? "btn btn-sm btn-lacivert" : "btn btn-sm btn-outline-secondary";
            b.Text = Server.HtmlEncode(ad) + " <span class=\"badge rounded-pill " +
                     (SeciliRol == rol ? "text-bg-light" : "text-bg-secondary") + " ms-1\">" + adet + "</span>";
        }

        protected void Rol_Command(object sender, CommandEventArgs e)
        {
            SeciliRol = int.Parse(e.CommandArgument.ToString());
            Listele();
        }

        protected void btnAra_Click(object sender, EventArgs e)
        {
            Listele();
        }

        // ---------------------------------------------------------- Liste yardımcıları

        protected string Basharf(object ad, object soyad)
        {
            string a = Convert.ToString(ad), s = Convert.ToString(soyad);
            string sonuc = (a.Length > 0 ? a.Substring(0, 1) : "") + (s.Length > 0 ? s.Substring(0, 1) : "");
            return Bicim.Html(sonuc.ToUpper(new System.Globalization.CultureInfo("tr-TR")));
        }

        protected string RolRozet(object rolId)
        {
            int rol = Convert.ToInt32(rolId);
            string css;
            switch (rol)
            {
                case Roller.Personel: css = "durum-acik"; break;
                case Roller.BakimPersoneli: css = "durum-devam"; break;
                case Roller.Sef: css = "oncelik-acil"; break;
                default: css = "durum-danisman"; break;
            }
            return "<span class=\"durum-rozet " + css + "\">" + Bicim.Html(Roller.Ad(rol)) + "</span>";
        }

        protected string BirimVeyaFirma(object rolId, object birim, object firma)
        {
            if (Convert.ToInt32(rolId) == Roller.Danisman)
                return "<i class=\"fa-solid fa-briefcase text-muted me-1\"></i>" + Bicim.BosIse(firma);
            return Bicim.BosIse(birim);
        }

        protected string DurumRozet(object kayitDurum, object anonim, object kilitBitis)
        {
            if (Convert.ToBoolean(anonim))
                return "<span class=\"durum-rozet durum-iptal\">Anonimleştirildi</span>";
            if (!Convert.ToBoolean(kayitDurum))
                return "<span class=\"durum-rozet durum-kapatildi\">Pasif</span>";
            if (kilitBitis != DBNull.Value && Convert.ToDateTime(kilitBitis) > DateTime.Now)
                return "<span class=\"durum-rozet durum-devam\"><i class=\"fa-solid fa-lock\"></i> Kilitli</span>";
            return "<span class=\"durum-rozet durum-cozuldu\">Aktif</span>";
        }

        // ------------------------------------------------------------- Satır işlemleri

        protected void rptKullanicilar_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            DataRow k = Veritabani.Satir("SELECT * FROM KULLANICI WHERE KULLANICI_ID = @id", "@id", id);
            if (k == null) { Mesaj("Kullanıcı bulunamadı.", MesajTuru.Hata); Listele(); return; }

            string adSoyad = k["ADI"] + " " + k["SOYADI"];
            bool anonim = Convert.ToBoolean(k["ANONIMLESTIRILDI"]);

            switch (e.CommandName)
            {
                case "Duzenle":
                    if (anonim) { Mesaj("Anonimleştirilmiş kullanıcılar düzenlenemez.", MesajTuru.Uyari); break; }
                    FormuDoldur(k);
                    ModalAc("mdlKullanici");
                    break;

                case "Sifre":
                    if (anonim || !Convert.ToBoolean(k["KAYIT_DURUM"])) break;
                    SifrePenceresiniAc(id, adSoyad, k["KULLANICI_ADI"].ToString());
                    break;

                case "Pasif":
                    if (id == Kullanici.KullaniciId)
                    {
                        Mesaj("Kendi hesabınızı pasife alamazsınız.", MesajTuru.Uyari);
                        break;
                    }
                    if (Convert.ToInt32(k["ROL_ID"]) == Roller.Sef && DigerAktifSefSayisi(id) == 0)
                    {
                        Mesaj("Sistemdeki son aktif Bakım Onarım Şefi pasife alınamaz.", MesajTuru.Uyari);
                        break;
                    }
                    Veritabani.Calistir("UPDATE KULLANICI SET KAYIT_DURUM = 0 WHERE KULLANICI_ID = @id", "@id", id);
                    Gunluk.Islem("KULLANICI_PASIF", adSoyad + " (#" + id + ") pasife alındı");
                    Mesaj(adSoyad + " pasife alındı. Artık sisteme giriş yapamaz.");
                    break;

                case "Aktif":
                    if (anonim) break;
                    Veritabani.Calistir("UPDATE KULLANICI SET KAYIT_DURUM = 1, HATALI_GIRIS_SAYISI = 0, KILIT_BITIS = NULL WHERE KULLANICI_ID = @id", "@id", id);
                    Gunluk.Islem("KULLANICI_AKTIF", adSoyad + " (#" + id + ") aktifleştirildi");
                    Mesaj(adSoyad + " yeniden aktifleştirildi.");
                    break;

                case "Anonim":
                    if (anonim) break;
                    if (Convert.ToBoolean(k["KAYIT_DURUM"]))
                    {
                        Mesaj("Anonimleştirme için önce kullanıcıyı pasife almalısınız.", MesajTuru.Uyari);
                        break;
                    }
                    KullaniciTemizligi.KolonuGarantiEt();
                    Veritabani.Calistir(@"UPDATE KULLANICI SET
                            ADI = 'Anonim', SOYADI = N'Kullanıcı #' + CAST(KULLANICI_ID AS NVARCHAR(10)),
                            KULLANICI_ADI = N'anonim_' + CAST(KULLANICI_ID AS NVARCHAR(10)),
                            EPOSTA = NULL, TELEFON = NULL, FIRMA_ADI = NULL, UZMANLIK = NULL,
                            SIFRE_HASH = @h, ANONIMLESTIRILDI = 1, ANONIMLESTIRME_TARIHI = GETDATE(), KAYIT_DURUM = 0
                        WHERE KULLANICI_ID = @id",
                        "@h", Sifreleme.Ozetle(Guid.NewGuid().ToString("N") + Guid.NewGuid().ToString("N")), "@id", id);
                    Gunluk.Islem("KVKK_ANONIMLESTIRME", "Kullanıcı #" + id + " kişisel verileri anonimleştirildi (7 gün içinde kalıcı silinecek)");
                    Mesaj("Kullanıcının kişisel verileri KVKK kapsamında anonimleştirildi. 7 gün içinde sistemden kalıcı olarak silinecektir.");
                    break;
            }
            Listele();
        }

        private int DigerAktifSefSayisi(int haricId)
        {
            return Convert.ToInt32(Veritabani.Deger(
                "SELECT COUNT(*) FROM KULLANICI WHERE ROL_ID = 3 AND KAYIT_DURUM = 1 AND KULLANICI_ID <> @id", "@id", haricId));
        }

        private void ModalAc(string modalId)
        {
            string js = "document.addEventListener('DOMContentLoaded',function(){" +
                        "bootstrap.Modal.getOrCreateInstance(document.getElementById('" + modalId + "')).show();});";
            ClientScript.RegisterStartupScript(GetType(), "modal_" + modalId, js, true);
        }

        // ------------------------------------------------------ Ekleme / düzenleme

        protected void btnYeni_Click(object sender, EventArgs e)
        {
            hfKullaniciId.Value = "";
            txtAdi.Text = txtSoyadi.Text = txtKullaniciAdi.Text = txtFirma.Text = txtUzmanlik.Text = txtEposta.Text = txtTelefon.Text = "";
            txtKullaniciAdi.Enabled = true;
            ddlRol.SelectedValue = Roller.Personel.ToString();
            ddlBirim.SelectedIndex = 0;
            phGeciciSifre.Visible = true;
            litModalBaslik.Text = "Yeni Kullanıcı";
            pnlModalHata.Visible = false;
            ModalAc("mdlKullanici");
            Listele();
        }

        private void FormuDoldur(DataRow k)
        {
            hfKullaniciId.Value = k["KULLANICI_ID"].ToString();
            txtAdi.Text = k["ADI"].ToString();
            txtSoyadi.Text = k["SOYADI"].ToString();
            txtKullaniciAdi.Text = k["KULLANICI_ADI"].ToString();
            txtKullaniciAdi.Enabled = false;
            ddlRol.SelectedValue = k["ROL_ID"].ToString();
            string birim = k["BIRIM_ID"] == DBNull.Value ? "" : k["BIRIM_ID"].ToString();
            ddlBirim.SelectedValue = ddlBirim.Items.FindByValue(birim) != null ? birim : "";
            txtFirma.Text = Convert.ToString(k["FIRMA_ADI"]);
            txtUzmanlik.Text = Convert.ToString(k["UZMANLIK"]);
            txtEposta.Text = Convert.ToString(k["EPOSTA"]);
            txtTelefon.Text = Convert.ToString(k["TELEFON"]);
            phGeciciSifre.Visible = false;
            litModalBaslik.Text = "Kullanıcıyı Düzenle";
            pnlModalHata.Visible = false;
        }

        protected void btnKaydet_Click(object sender, EventArgs e)
        {
            int id;
            bool yeni = !int.TryParse(hfKullaniciId.Value, out id) || id <= 0;
            phGeciciSifre.Visible = yeni;
            txtKullaniciAdi.Enabled = yeni;
            litModalBaslik.Text = yeni ? "Yeni Kullanıcı" : "Kullanıcıyı Düzenle";

            string adi = txtAdi.Text.Trim();
            string soyadi = txtSoyadi.Text.Trim();
            string kullaniciAdi = txtKullaniciAdi.Text.Trim();
            int rol = int.Parse(ddlRol.SelectedValue);
            bool danisman = rol == Roller.Danisman;
            object birim = !danisman && ddlBirim.SelectedValue.Length > 0 ? (object)int.Parse(ddlBirim.SelectedValue) : null;
            string firma = danisman ? txtFirma.Text.Trim() : "";
            string uzmanlik = danisman ? txtUzmanlik.Text.Trim() : "";
            string eposta = txtEposta.Text.Trim();
            string telefon = txtTelefon.Text.Trim();

            string hata = null;
            DataRow mevcut = null;
            if (!yeni)
            {
                mevcut = Veritabani.Satir("SELECT * FROM KULLANICI WHERE KULLANICI_ID = @id", "@id", id);
                if (mevcut == null) hata = "Kullanıcı bulunamadı.";
                else if (Convert.ToBoolean(mevcut["ANONIMLESTIRILDI"])) hata = "Anonimleştirilmiş kullanıcılar düzenlenemez.";
                else kullaniciAdi = mevcut["KULLANICI_ADI"].ToString();
            }

            if (hata == null && (adi.Length < 2 || soyadi.Length < 2))
                hata = "Ad ve soyad en az 2 karakter olmalıdır.";
            else if (hata == null && yeni && !Regex.IsMatch(kullaniciAdi, "^[A-Za-zçğıöşüÇĞİÖŞÜ0-9._-]{3,50}$"))
                hata = "Kullanıcı adı 3-50 karakter olmalı; yalnızca harf, rakam, nokta, tire ve alt çizgi içerebilir.";
            else if (hata == null && yeni && Convert.ToInt32(Veritabani.Deger(
                         "SELECT COUNT(*) FROM KULLANICI WHERE KULLANICI_ADI = @ad", "@ad", kullaniciAdi)) > 0)
                hata = "\"" + kullaniciAdi + "\" kullanıcı adı zaten kullanılıyor.";
            else if (hata == null && danisman && firma.Length == 0)
                hata = "Dış danışman için firma adı zorunludur.";
            else if (hata == null && eposta.Length > 0 && !EpostaGecerli(eposta))
                hata = "Geçerli bir e-posta adresi girin (ör. ad@firma.com).";
            else if (hata == null && telefon.Length > 0 && !Regex.IsMatch(telefon, @"^(\+90|0)(5\d{2})\s?\d{3}\s?\d{2}\s?\d{2}$"))
                hata = "Geçerli bir Türkiye telefon numarası girin. Örnek: 05xx xxx xx xx veya +905xxxxxxxxx";
            else if (hata == null && yeni)
                hata = Sifreleme.KuralHatasi(txtGeciciSifre.Text);

            // Son aktif şefin rolü düşürülemez
            if (hata == null && !yeni && Convert.ToInt32(mevcut["ROL_ID"]) == Roller.Sef && rol != Roller.Sef
                && Convert.ToBoolean(mevcut["KAYIT_DURUM"]) && DigerAktifSefSayisi(id) == 0)
                hata = "Sistemdeki son aktif Bakım Onarım Şefi'nin rolü değiştirilemez.";

            if (hata != null)
            {
                pnlModalHata.Visible = true;
                litModalHata.Text = Server.HtmlEncode(hata);
                ModalAc("mdlKullanici");
                Listele();
                return;
            }

            if (yeni)
            {
                bool sifreDegismeli = !string.Equals(txtGeciciSifre.Text, "Bakim.2026", StringComparison.Ordinal);
                id = Veritabani.Ekle(@"INSERT INTO KULLANICI
                        (KULLANICI_ADI, SIFRE_HASH, ADI, SOYADI, EPOSTA, TELEFON, ROL_ID, BIRIM_ID, FIRMA_ADI, UZMANLIK, SIFRE_DEGISMELI, KAYIT_DURUM)
                        VALUES (@ka, @h, @adi, @soyadi, @eposta, @tel, @rol, @birim, @firma, @uzm, @degismeli, 1)",
                    "@ka", kullaniciAdi, "@h", Sifreleme.Ozetle(txtGeciciSifre.Text), "@adi", adi, "@soyadi", soyadi,
                    "@eposta", eposta, "@tel", telefon, "@rol", rol, "@birim", birim, "@firma", firma, "@uzm", uzmanlik,
                    "@degismeli", sifreDegismeli ? 1 : 0);
                Gunluk.Islem("KULLANICI_EKLENDI", adi + " " + soyadi + " (" + kullaniciAdi + ", #" + id + ") - " + Roller.Ad(rol));
                Mesaj(sifreDegismeli
                    ? adi + " " + soyadi + " eklendi. Kullanıcı ilk girişte geçici şifresini değiştirecek."
                    : adi + " " + soyadi + " eklendi. Kullanıcı şifre değiştirmeden doğrudan giriş yapabilir.");
            }
            else
            {
                int eskiRol = Convert.ToInt32(mevcut["ROL_ID"]);
                Veritabani.Calistir(@"UPDATE KULLANICI SET ADI = @adi, SOYADI = @soyadi, EPOSTA = @eposta, TELEFON = @tel,
                                        ROL_ID = @rol, BIRIM_ID = @birim, FIRMA_ADI = @firma, UZMANLIK = @uzm
                                      WHERE KULLANICI_ID = @id",
                    "@adi", adi, "@soyadi", soyadi, "@eposta", eposta, "@tel", telefon, "@rol", rol,
                    "@birim", birim, "@firma", firma, "@uzm", uzmanlik, "@id", id);

                string detay = adi + " " + soyadi + " (#" + id + ") bilgileri güncellendi";
                if (eskiRol != rol) detay += "; rol: " + Roller.Ad(eskiRol) + " → " + Roller.Ad(rol);
                Gunluk.Islem("KULLANICI_GUNCELLENDI", detay);

                // Kişi kendi bilgilerini değiştirdiyse oturumdaki bilgiler de güncellenir
                if (id == Kullanici.KullaniciId)
                {
                    Kullanici.AdSoyad = adi + " " + soyadi;
                    Kullanici.RolId = rol;
                }
                Mesaj(adi + " " + soyadi + " bilgileri güncellendi.");
            }

            txtGeciciSifre.Text = "";
            Listele();
        }

        private static bool EpostaGecerli(string eposta)
        {
            try
            {
                var a = new System.Net.Mail.MailAddress(eposta);
                return a.Address == eposta && eposta.Contains(".");
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // ------------------------------------------------------------ Şifre sıfırlama

        protected void btnSifreKaydet_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(hfSifreKullaniciId.Value, out id)) { Listele(); return; }

            DataRow k = Veritabani.Satir(
                "SELECT ADI, SOYADI, KULLANICI_ADI FROM KULLANICI WHERE KULLANICI_ID = @id AND KAYIT_DURUM = 1 AND ANONIMLESTIRILDI = 0",
                "@id", id);
            if (k == null) { Mesaj("Kullanıcı bulunamadı veya pasif durumda.", MesajTuru.Hata); Listele(); return; }

            string hata = Sifreleme.KuralHatasi(txtYeniGeciciSifre.Text);
            if (hata != null)
            {
                pnlSifreHata.Visible = true;
                litSifreHata.Text = Server.HtmlEncode(hata);
                litSifreKullanici.Text = Server.HtmlEncode(k["ADI"] + " " + k["SOYADI"] + " (" + k["KULLANICI_ADI"] + ")");
                ModalAc("mdlSifre");
                Listele();
                return;
            }

            bool sifreDegismeli = !string.Equals(txtYeniGeciciSifre.Text, "Bakim.2026", StringComparison.Ordinal);
            Veritabani.Calistir(@"UPDATE KULLANICI SET SIFRE_HASH = @h, SIFRE_DEGISMELI = @degismeli,
                                    HATALI_GIRIS_SAYISI = 0, KILIT_BITIS = NULL WHERE KULLANICI_ID = @id",
                "@h", Sifreleme.Ozetle(txtYeniGeciciSifre.Text), "@degismeli", sifreDegismeli ? 1 : 0, "@id", id);
            Gunluk.Islem("SIFRE_SIFIRLANDI", k["ADI"] + " " + k["SOYADI"] + " (#" + id + ") için geçici şifre belirlendi");
            Bildirim.SifreTalepleriniKapat(k["KULLANICI_ADI"].ToString());

            // Geçici şifre yalnızca bu ekranda bir kez gösterilir; şef kişiye telefonla / yüz yüze iletir
            pnlGeciciSonuc.Visible = true;
            litGeciciKisi.Text = Server.HtmlEncode(k["ADI"] + " " + k["SOYADI"] + " (" + k["KULLANICI_ADI"] + ")");
            litGeciciKullaniciAdi.Text = Server.HtmlEncode(k["KULLANICI_ADI"].ToString());
            litGeciciSifre.Text = Server.HtmlEncode(txtYeniGeciciSifre.Text);

            txtYeniGeciciSifre.Text = "";
            hfSifreKullaniciId.Value = "";
            Listele();
        }
    }
}
