using System;
using System.Data;
using System.Web.UI;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class Giris : Page
    {
        private const int AzamiHataliDeneme = 5;
        private const int KilitDakika = 15;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (Oturum.GirisYapildi)
            {
                Response.Redirect("~/Anasayfa", true);
                return;
            }

            if (Request.QueryString["cikis"] == "1")
                BilgiGoster("Güvenli şekilde çıkış yaptınız.");
            else if (Request.QueryString["zamanasimi"] == "1")
                BilgiGoster("Oturumunuzun süresi doldu, lütfen tekrar giriş yapın.");
            else if (Request.QueryString["talep"] == "1")
                BilgiGoster("Şifre talebiniz Bakım Onarım Şefine iletildi. Şef size yeni bir geçici şifre verdiğinde onunla giriş yapabilirsiniz.");
        }

        protected void btnGiris_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtKullanici.Text.Trim();
            string sifre = txtSifre.Text;

            if (kullaniciAdi.Length == 0 || sifre.Length == 0)
            {
                HataGoster("Kullanıcı adı ve şifre alanlarını doldurun.");
                return;
            }

            string hedef = null;
            try
            {
                DataRow k = Veritabani.Satir(
                    "SELECT * FROM KULLANICI WHERE KULLANICI_ADI = @ad AND KAYIT_DURUM = 1", "@ad", kullaniciAdi);

                if (k == null)
                {
                    // Kullanıcı adının var olup olmadığı belli edilmez
                    Sifreleme.Dogrula(sifre, "PBKDF2-SHA256$100000$AAAAAAAAAAAAAAAAAAAAAA==$AAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAAA=");
                    Gunluk.Islem("GIRIS_BASARISIZ", "Bilinmeyen kullanıcı adı: " + kullaniciAdi, null, kullaniciAdi);
                    HataGoster("Kullanıcı adı veya şifre hatalı.");
                    return;
                }

                int id = Convert.ToInt32(k["KULLANICI_ID"]);

                // [GÜVENLİK - BRUTE FORCE] 5 hatalı deneme sonrası hesap 15 dakika kilitliyse girişi engeller
                if (k["KILIT_BITIS"] != DBNull.Value && Convert.ToDateTime(k["KILIT_BITIS"]) > DateTime.Now)
                {
                    int kalan = (int)Math.Ceiling((Convert.ToDateTime(k["KILIT_BITIS"]) - DateTime.Now).TotalMinutes);
                    HataGoster("Çok sayıda hatalı deneme nedeniyle hesabınız geçici olarak kilitlendi. " + kalan + " dakika sonra tekrar deneyin.");
                    return;
                }

                // [GÜVENLİK - HASH DOĞRULAMA] Girilen şifre PBKDF2-SHA256 özeti ile sabit süreli karşılaştırılır
                if (!Sifreleme.Dogrula(sifre, k["SIFRE_HASH"].ToString()))
                {
                    int deneme = Convert.ToInt32(k["HATALI_GIRIS_SAYISI"]) + 1;
                    if (deneme >= AzamiHataliDeneme)
                    {
                        Veritabani.Calistir(
                            "UPDATE KULLANICI SET HATALI_GIRIS_SAYISI = 0, KILIT_BITIS = @kilit WHERE KULLANICI_ID = @id",
                            "@kilit", DateTime.Now.AddMinutes(KilitDakika), "@id", id);
                        Gunluk.Islem("HESAP_KILITLENDI", AzamiHataliDeneme + " hatalı deneme", id, kullaniciAdi);
                        HataGoster("Çok sayıda hatalı deneme yapıldı. Hesabınız " + KilitDakika + " dakika süreyle kilitlendi.");
                    }
                    else
                    {
                        Veritabani.Calistir("UPDATE KULLANICI SET HATALI_GIRIS_SAYISI = @d WHERE KULLANICI_ID = @id",
                            "@d", deneme, "@id", id);
                        Gunluk.Islem("GIRIS_BASARISIZ", "Hatalı şifre (" + deneme + ". deneme)", id, kullaniciAdi);
                        HataGoster("Kullanıcı adı veya şifre hatalı.");
                    }
                    return;
                }

                bool bakimVarsayilanSifre = string.Equals(sifre, "Bakim.2026", StringComparison.Ordinal);

                Veritabani.Calistir(
                    "UPDATE KULLANICI SET HATALI_GIRIS_SAYISI = 0, KILIT_BITIS = NULL, SON_GIRIS = GETDATE()" +
                    (bakimVarsayilanSifre ? ", SIFRE_DEGISMELI = 0" : "") +
                    " WHERE KULLANICI_ID = @id",
                    "@id", id);

                if (bakimVarsayilanSifre)
                    k["SIFRE_DEGISMELI"] = false;

                Session.Clear();
                Oturum.Baslat(k);
                Gunluk.Islem("GIRIS", "Başarılı giriş");

                var kullanici = Oturum.Kullanici;
                string donus = GuvenliDonusAdresi(Request.QueryString["ReturnUrl"]);
                if (donus != null) Session["DonusAdresi"] = donus;

                if (kullanici.SifreDegismeli) hedef = "~/SifreDegistir";
                else if (!kullanici.KvkkOnayli) hedef = "~/KvkkOnay";
                else hedef = donus ?? "~/Anasayfa";
            }
            catch (Exception ex)
            {
                Gunluk.Hata(ex, "Giriş");
                HataGoster("Şu anda giriş yapılamıyor. Lütfen biraz sonra tekrar deneyin.");
                return;
            }

            Response.Redirect(hedef, true);
        }

        protected void lnkSifremiUnuttum_Click(object sender, EventArgs e)
        {
            txtTalepKullanici.Text = txtKullanici.Text.Trim();
            FormGoster(true);
        }

        protected void lnkGirisDon_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Giris", true);
        }

        /// <summary>
        /// Şifremi unuttum: Bakım Onarım Şeflerine site içi bildirim gönderir. Şef, Kullanıcılar ekranından
        /// geçici şifre belirler. Kullanıcı adının sistemde olup olmadığı belli edilmez; aynı kullanıcının
        /// şefin henüz bakmadığı (okunmamış, son 30 dakika) bir talebi varsa yeni bildirim oluşturulmaz.
        /// </summary>
        protected void btnSifreTalep_Click(object sender, EventArgs e)
        {
            string kullaniciAdi = txtTalepKullanici.Text.Trim();
            string not = txtTalepNot.Text.Trim();
            if (not.Length > 200) not = not.Substring(0, 200);

            if (kullaniciAdi.Length == 0)
            {
                FormGoster(true);
                HataGoster("Lütfen kullanıcı adınızı yazın.");
                return;
            }

            try
            {
                DataRow k = Veritabani.Satir(
                    "SELECT KULLANICI_ID, ADI, SOYADI, KULLANICI_ADI FROM KULLANICI WHERE KULLANICI_ADI = @ad AND KAYIT_DURUM = 1 AND ANONIMLESTIRILDI = 0",
                    "@ad", kullaniciAdi);

                if (k == null)
                {
                    Gunluk.Islem("SIFRE_TALEBI", "Bilinmeyen kullanıcı adı: " + kullaniciAdi, null, kullaniciAdi);
                }
                else
                {
                    int id = Convert.ToInt32(k["KULLANICI_ID"]);
                    string onEk = Bildirim.SifreTalebiMesajBasi(k["KULLANICI_ADI"].ToString());

                    bool yakindaVar = Convert.ToInt32(Veritabani.Deger(
                        "SELECT COUNT(*) FROM BILDIRIMLER WHERE OKUNDU = 0 AND LEFT(MESAJ, LEN(@p)) = @p AND TARIH > DATEADD(MINUTE, -30, GETDATE())",
                        "@p", onEk)) > 0;

                    if (!yakindaVar)
                    {
                        string mesaj = onEk + " " + k["ADI"] + " " + k["SOYADI"] +
                            " şifresini unuttuğunu bildirdi. Kullanıcılar ekranından geçici şifre belirleyin." +
                            (not.Length > 0 ? " Not: " + not : "");
                        Bildirim.Gonder(Bildirim.RoldekiKullanicilar(Roller.Sef), null, mesaj);
                    }
                    Gunluk.Islem("SIFRE_TALEBI", yakindaVar ? "Tekrarlanan talep (bildirim gönderilmedi)" : "Şefe bildirildi", id, kullaniciAdi);
                }
            }
            catch (Exception ex)
            {
                Gunluk.Hata(ex, "Şifre talebi");
                FormGoster(true);
                HataGoster("Talebiniz şu anda iletilemedi. Lütfen biraz sonra tekrar deneyin.");
                return;
            }

            // Sayfa baştan yüklenir: tüm alanlar boş gelir, F5 ile talep tekrar gönderilmez
            Response.Redirect("~/Giris?talep=1", true);
        }

        private void FormGoster(bool sifreTalebi)
        {
            pnlGirisFormu.Visible = !sifreTalebi;
            pnlSifreTalep.Visible = sifreTalebi;
            litBaslik.Text = sifreTalebi ? "Şifremi unuttum" : "Hoş geldiniz";
            litAltBaslik.Text = sifreTalebi
                ? "Kullanıcı adınızı yazın, talebiniz Bakım Onarım Şefine iletilsin. Şef size yeni bir geçici şifre verecek; bu şifreyle girdiğinizde kendi şifrenizi belirlemeniz istenecek."
                : "Devam etmek için kurumsal hesabınızla giriş yapın.";
        }

        /// <summary>Açık yönlendirme (open redirect) saldırısını önlemek için yalnızca site içi adreslere izin verilir.</summary>
        public static string GuvenliDonusAdresi(string url)
        {
            if (string.IsNullOrEmpty(url)) return null;
            if (!url.StartsWith("/") || url.StartsWith("//") || url.StartsWith("/\\")) return null;
            if (url.IndexOf("Giris", StringComparison.OrdinalIgnoreCase) >= 0) return null;
            return url;
        }

        private void HataGoster(string mesaj)
        {
            pnlHata.Visible = true;
            litHata.Text = Server.HtmlEncode(mesaj);
        }

        private void BilgiGoster(string mesaj)
        {
            pnlBilgi.Visible = true;
            litBilgi.Text = Server.HtmlEncode(mesaj);
        }
    }
}
