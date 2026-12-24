using System;
using System.Data;
using System.Globalization;
using System.Web.UI.WebControls;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class ArizaKodlari : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "ARIZA_KODLARI"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Listele();
        }

        private void Listele()
        {
            DataTable dt = Veritabani.Tablo(@"
                SELECT A.*,
                  (SELECT COUNT(*) FROM TALEPLER T WHERE T.ARIZA_KODU_ID = A.Ariza_id AND T.KAYIT_DURUMU = 1) AS KULLANIM
                FROM ARIZA_KODLARI A ORDER BY A.Kayit_durum DESC, A.Ariza_kodu");
            rptListe.DataSource = dt;
            rptListe.DataBind();
            pnlBos.Visible = dt.Rows.Count == 0;
            litToplam.Text = dt.Rows.Count + " kod";
        }

        private void FormuTemizle()
        {
            hfId.Value = "";
            txtKod.Text = "";
            txtAd.Text = "";
            litFormBaslik.Text = "Yeni Arıza Kodu";
            btnVazgec.Visible = false;
        }

        protected void btnKaydet_Click(object sender, EventArgs e)
        {
            string kod = txtKod.Text.Trim().ToUpper(new CultureInfo("tr-TR"));
            string ad = txtAd.Text.Trim();

            if (kod.Length < 2 || ad.Length < 2)
            {
                Mesaj("Arıza kodu ve türü en az 2 karakter olmalıdır.", MesajTuru.Hata);
                return;
            }

            int id;
            int.TryParse(hfId.Value, out id);

            int ayni = Convert.ToInt32(Veritabani.Deger(
                "SELECT COUNT(*) FROM ARIZA_KODLARI WHERE Ariza_kodu = @k AND Ariza_id <> @id", "@k", kod, "@id", id));
            if (ayni > 0)
            {
                Mesaj("\"" + kod + "\" arıza kodu zaten kullanılıyor.", MesajTuru.Hata);
                return;
            }

            if (id > 0)
            {
                Veritabani.Calistir("UPDATE ARIZA_KODLARI SET Ariza_kodu = @k, Ariza_adi = @a WHERE Ariza_id = @id",
                    "@k", kod, "@a", ad, "@id", id);
                Gunluk.Islem("ARIZA_KODU_GUNCELLEME", "Arıza kodu #" + id + ": " + kod + " - " + ad);
                Mesaj("Arıza kodu güncellendi.");
            }
            else
            {
                int yeni = Veritabani.Ekle("INSERT INTO ARIZA_KODLARI (Ariza_kodu, Ariza_adi) VALUES (@k, @a)", "@k", kod, "@a", ad);
                Gunluk.Islem("ARIZA_KODU_EKLEME", "Arıza kodu #" + yeni + ": " + kod + " - " + ad);
                Mesaj("Arıza kodu eklendi.");
            }

            FormuTemizle();
            Listele();
        }

        protected void btnVazgec_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        protected void rptListe_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            DataRow r = Veritabani.Satir("SELECT * FROM ARIZA_KODLARI WHERE Ariza_id = @id", "@id", id);
            if (r == null) return;

            if (e.CommandName == "Arizalar")
            {
                litModalBaslik.Text = Bicim.Html(r["Ariza_kodu"] + " - " + r["Ariza_adi"]) + " — Arıza Kayıtları";
                litModalIcerik.Text = TanimDetay.ArizaTablosuHtml(this, "ARIZA_KODU_ID = @a", "@a", id);
                TanimDetay.ModalAc(this);
                return;
            }
            if (e.CommandName == "Duzenle")
            {
                hfId.Value = id.ToString();
                txtKod.Text = r["Ariza_kodu"].ToString();
                txtAd.Text = r["Ariza_adi"].ToString();
                litFormBaslik.Text = "Arıza Kodunu Düzenle";
                btnVazgec.Visible = true;
                txtKod.Focus();
            }
            else if (e.CommandName == "Durum")
            {
                bool aktif = Convert.ToBoolean(r["Kayit_durum"]);
                Veritabani.Calistir("UPDATE ARIZA_KODLARI SET Kayit_durum = @d WHERE Ariza_id = @id", "@d", !aktif, "@id", id);
                Gunluk.Islem(aktif ? "ARIZA_KODU_PASIF" : "ARIZA_KODU_AKTIF", "Arıza kodu #" + id + ": " + r["Ariza_kodu"]);
                Mesaj(aktif ? "Arıza kodu pasife alındı." : "Arıza kodu aktifleştirildi.");
                Listele();
            }
        }
    }
}
