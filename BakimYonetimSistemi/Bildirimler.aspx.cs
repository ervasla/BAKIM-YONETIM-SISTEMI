using System;
using System.Data;
using System.Web;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class Bildirimler : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "BILDIRIMLER"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            // Bildirime tıklandığında: yalnızca kullanıcının kendi bildirimi okundu yapılır, sonra ilgili kayda gidilir
            int okunan = SorguId("oku");
            if (okunan > 0)
            {
                Veritabani.Calistir("UPDATE BILDIRIMLER SET OKUNDU = 1 WHERE BILDIRIM_ID = @b AND KULLANICI_ID = @k",
                    "@b", okunan, "@k", Kullanici.KullaniciId);
                int talep = SorguId("id");
                string sifreKullanici = Request.QueryString["sifre"];
                if (talep > 0) Yonlendir("~/ArizaTalepDetay?id=" + talep);
                else if (!string.IsNullOrEmpty(sifreKullanici) && Kullanici.SefMi)
                    Yonlendir("~/KullaniciListesi?sifre=" + HttpUtility.UrlEncode(sifreKullanici));
                else Yonlendir("~/Bildirimler");
                return;
            }

            Listele();
        }

        /// <summary>
        /// Bildirime tıklanınca gidilecek adres. Arıza bildirimleri kayda, şifre sıfırlama talepleri
        /// (şefe gelen) doğrudan o kullanıcının şifre sıfırlama penceresine götürür.
        /// </summary>
        protected string Baglanti(object bildirimId, object talepId, object mesaj)
        {
            string url = "~/Bildirimler?oku=" + bildirimId;
            if (talepId != DBNull.Value) return ResolveUrl(url + "&id=" + talepId);

            string kullaniciAdi = Bildirim.SifreTalebiKullanicisi(Convert.ToString(mesaj));
            if (kullaniciAdi != null) url += "&sifre=" + HttpUtility.UrlEncode(kullaniciAdi);
            return ResolveUrl(url);
        }

        private void Listele()
        {
            DataTable dt = Veritabani.Tablo(@"
                SELECT TOP 100 B.BILDIRIM_ID, B.IS_TALEBI_ID, B.MESAJ, B.OKUNDU, B.TARIH, T.IS_TALEP_NO
                FROM BILDIRIMLER B LEFT JOIN TALEPLER T ON T.IS_TALEBI_ID = B.IS_TALEBI_ID
                WHERE B.KULLANICI_ID = @k
                ORDER BY B.BILDIRIM_ID DESC", "@k", Kullanici.KullaniciId);

            rptBildirimler.DataSource = dt;
            rptBildirimler.DataBind();
            pnlBos.Visible = dt.Rows.Count == 0;

            int okunmamis = Bildirim.OkunmamisSayisi(Kullanici.KullaniciId);
            litOzet.Text = okunmamis > 0 ? "(" + okunmamis + " okunmamış)" : "";
            btnTumunuOku.Visible = okunmamis > 0;
        }

        protected void btnTumunuOku_Click(object sender, EventArgs e)
        {
            int adet = Veritabani.Calistir("UPDATE BILDIRIMLER SET OKUNDU = 1 WHERE KULLANICI_ID = @k AND OKUNDU = 0",
                "@k", Kullanici.KullaniciId);
            Mesaj(adet + " bildirim okundu olarak işaretlendi.");
            Listele();
        }
    }
}
