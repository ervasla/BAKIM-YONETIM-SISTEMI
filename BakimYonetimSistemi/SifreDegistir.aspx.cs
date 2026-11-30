using System;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class SifreDegistir : YetkiliSayfa
    {
        protected override string EkranKodu { get { return null; } }
        protected override bool OnKosulSayfasi { get { return true; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            litKullanici.Text = Server.HtmlEncode(Kullanici.AdSoyad);
            pnlZorunlu.Visible = Kullanici.SifreDegismeli;
            lnkVazgec.Visible = !Kullanici.SifreDegismeli;
        }

        protected void btnKaydet_Click(object sender, EventArgs e)
        {
            string mevcut = txtMevcut.Text;
            string yeni = txtYeni.Text;

            string kayitliOzet = Convert.ToString(Veritabani.Deger(
                "SELECT SIFRE_HASH FROM KULLANICI WHERE KULLANICI_ID = @id", "@id", Kullanici.KullaniciId));

            if (!Sifreleme.Dogrula(mevcut, kayitliOzet)) { Hata("Mevcut şifreniz hatalı."); return; }
            if (yeni != txtYeniTekrar.Text) { Hata("Yeni şifreler birbiriyle eşleşmiyor."); return; }
            if (yeni == mevcut) { Hata("Yeni şifre mevcut şifrenizle aynı olamaz."); return; }

            string kuralHatasi = Sifreleme.KuralHatasi(yeni);
            if (kuralHatasi != null) { Hata(kuralHatasi); return; }

            if (yeni.IndexOf(Kullanici.KullaniciAdi, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Hata("Şifre kullanıcı adınızı içeremez.");
                return;
            }

            Veritabani.Calistir("UPDATE KULLANICI SET SIFRE_HASH = @h, SIFRE_DEGISMELI = 0 WHERE KULLANICI_ID = @id",
                "@h", Sifreleme.Ozetle(yeni), "@id", Kullanici.KullaniciId);
            Gunluk.Islem("SIFRE_DEGISTIRILDI", "Kullanıcı kendi şifresini değiştirdi");

            bool ilkGiris = Kullanici.SifreDegismeli;
            Kullanici.SifreDegismeli = false;
            SonrakiSayfadaMesaj("Şifreniz başarıyla değiştirildi.");

            if (!Kullanici.KvkkOnayli) Yonlendir("~/KvkkOnay");
            else if (ilkGiris) Yonlendir(Session["DonusAdresi"] as string ?? "~/Anasayfa");
            else Yonlendir("~/Profil");
        }

        private void Hata(string mesaj)
        {
            pnlHata.Visible = true;
            litHata.Text = Server.HtmlEncode(mesaj);
        }
    }
}
