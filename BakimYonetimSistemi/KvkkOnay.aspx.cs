using System;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class KvkkOnay : YetkiliSayfa
    {
        protected override string EkranKodu { get { return null; } }
        protected override bool OnKosulSayfasi { get { return true; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Kullanici.SifreDegismeli)
            {
                Yonlendir("~/SifreDegistir");
                return;
            }
            litAdSoyad.Text = Server.HtmlEncode(Kullanici.AdSoyad);
            litSurum.Text = Kvkk.MetinSurumu;
        }

        protected void btnOnayla_Click(object sender, EventArgs e)
        {
            if (!chkOkudum.Checked)
            {
                pnlHata.Visible = true;
                return;
            }

            Veritabani.Calistir(
                "INSERT INTO KVKK_ONAYLARI (KULLANICI_ID, METIN_SURUMU, IP_ADRESI) VALUES (@k, @s, @ip)",
                "@k", Kullanici.KullaniciId, "@s", Kvkk.MetinSurumu, "@ip", Gunluk.IpAdresi);
            Gunluk.Islem("KVKK_ONAY", "Aydınlatma metni onaylandı (sürüm " + Kvkk.MetinSurumu + ")");

            Kullanici.KvkkOnayli = true;
            string donus = Session["DonusAdresi"] as string;
            Session.Remove("DonusAdresi");
            Yonlendir(donus ?? "~/Anasayfa");
        }

        protected void btnCikis_Click(object sender, EventArgs e)
        {
            Gunluk.Islem("CIKIS", "KVKK onayı verilmeden çıkış yapıldı");
            Oturum.Bitir();
            Yonlendir("~/Giris?cikis=1");
        }
    }
}
