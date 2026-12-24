using System;
using System.Data;
using System.Web.UI.WebControls;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class Birimler : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "BIRIMLER"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Listele();
        }

        private void Listele()
        {
            DataTable dt = Veritabani.Tablo(@"
                SELECT B.Birim_id, B.Birim_adi, B.Kayit_durum,
                  (SELECT COUNT(*) FROM EKIPMANLAR E WHERE E.Birim_id = B.Birim_id) AS EKIPMAN_SAYISI,
                  (SELECT COUNT(*) FROM TALEPLER T WHERE T.TALEP_EDILEN_BIRIM_ID = B.Birim_id AND T.KAYIT_DURUMU = 1) AS ARIZA_SAYISI
                FROM BIRIMLER B ORDER BY B.Kayit_durum DESC, B.Birim_adi");
            rptListe.DataSource = dt;
            rptListe.DataBind();
            pnlBos.Visible = dt.Rows.Count == 0;
            litToplam.Text = dt.Rows.Count + " birim";
        }

        private void FormuTemizle()
        {
            hfId.Value = "";
            txtAd.Text = "";
            litFormBaslik.Text = "Yeni Birim";
            btnVazgec.Visible = false;
        }

        protected void btnKaydet_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            if (ad.Length < 2)
            {
                Mesaj("Birim adı en az 2 karakter olmalıdır.", MesajTuru.Hata);
                return;
            }

            int id;
            int.TryParse(hfId.Value, out id);

            int ayni = Convert.ToInt32(Veritabani.Deger(
                "SELECT COUNT(*) FROM BIRIMLER WHERE Birim_adi = @ad AND Birim_id <> @id", "@ad", ad, "@id", id));
            if (ayni > 0)
            {
                Mesaj("Bu isimde bir birim zaten var.", MesajTuru.Hata);
                return;
            }

            if (id > 0)
            {
                Veritabani.Calistir("UPDATE BIRIMLER SET Birim_adi = @ad WHERE Birim_id = @id", "@ad", ad, "@id", id);
                Gunluk.Islem("BIRIM_GUNCELLEME", "Birim #" + id + " -> " + ad);
                Mesaj("Birim güncellendi.");
            }
            else
            {
                int yeni = Veritabani.Ekle("INSERT INTO BIRIMLER (Birim_adi) VALUES (@ad)", "@ad", ad);
                Gunluk.Islem("BIRIM_EKLEME", "Birim #" + yeni + ": " + ad);
                Mesaj("Birim eklendi.");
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
            DataRow r = Veritabani.Satir("SELECT * FROM BIRIMLER WHERE Birim_id = @id", "@id", id);
            if (r == null) return;

            if (e.CommandName == "Ekipmanlar")
            {
                litModalBaslik.Text = Bicim.Html(r["Birim_adi"]) + " — Ekipmanlar";
                litModalIcerik.Text = TanimDetay.EkipmanTablosuHtml(id);
                TanimDetay.ModalAc(this);
                return;
            }
            if (e.CommandName == "Arizalar")
            {
                litModalBaslik.Text = Bicim.Html(r["Birim_adi"]) + " — Arıza Kayıtları";
                litModalIcerik.Text = TanimDetay.ArizaTablosuHtml(this, "TALEP_EDILEN_BIRIM_ID = @b", "@b", id);
                TanimDetay.ModalAc(this);
                return;
            }
            if (e.CommandName == "Duzenle")
            {
                hfId.Value = id.ToString();
                txtAd.Text = r["Birim_adi"].ToString();
                litFormBaslik.Text = "Birimi Düzenle";
                btnVazgec.Visible = true;
                txtAd.Focus();
            }
            else if (e.CommandName == "Durum")
            {
                bool aktif = Convert.ToBoolean(r["Kayit_durum"]);
                Veritabani.Calistir("UPDATE BIRIMLER SET Kayit_durum = @d WHERE Birim_id = @id", "@d", !aktif, "@id", id);
                Gunluk.Islem(aktif ? "BIRIM_PASIF" : "BIRIM_AKTIF", "Birim #" + id + ": " + r["Birim_adi"]);
                Mesaj(aktif ? "Birim pasife alındı." : "Birim aktifleştirildi.");
                Listele();
            }
        }
    }
}
