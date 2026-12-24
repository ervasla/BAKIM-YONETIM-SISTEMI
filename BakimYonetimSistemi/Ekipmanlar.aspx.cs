using System;
using System.Data;
using System.Globalization;
using System.Web.UI.WebControls;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class Ekipmanlar : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "EKIPMANLAR"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BirimleriDoldur(null);
                Listele();
            }
        }

        /// <summary>Aktif birimleri doldurur; düzenlenen ekipmanın birimi pasifse o da listeye eklenir.</summary>
        private void BirimleriDoldur(int? seciliBirim)
        {
            ddlBirim.Items.Clear();
            ddlBirim.Items.Add(new ListItem("-- Seçiniz --", ""));
            foreach (DataRow r in Veritabani.Tablo(
                "SELECT Birim_id, Birim_adi FROM BIRIMLER WHERE Kayit_durum = 1 OR Birim_id = @s ORDER BY Birim_adi",
                "@s", seciliBirim.HasValue ? (object)seciliBirim.Value : -1).Rows)
                ddlBirim.Items.Add(new ListItem(r["Birim_adi"].ToString(), r["Birim_id"].ToString()));
        }

        private void Listele()
        {
            string ara = txtAra.Text.Trim();
            DataTable dt = Veritabani.Tablo(@"
                SELECT E.*, B.Birim_adi,
                  (SELECT COUNT(*) FROM TALEPLER T WHERE T.EKIPMAN_ID = E.Ekipman_id AND T.KAYIT_DURUMU = 1) AS ARIZA_SAYISI
                FROM EKIPMANLAR E LEFT JOIN BIRIMLER B ON B.Birim_id = E.Birim_id
                WHERE (@ara IS NULL OR E.Ekipman_kodu LIKE @ara OR E.Ekipman_adi LIKE @ara)
                ORDER BY E.Kayit_durum DESC, E.Ekipman_kodu",
                "@ara", ara.Length > 0 ? "%" + ara + "%" : null);
            rptListe.DataSource = dt;
            rptListe.DataBind();
            pnlBos.Visible = dt.Rows.Count == 0;
        }

        private void FormuTemizle()
        {
            hfId.Value = "";
            txtKod.Text = "";
            txtAd.Text = "";
            txtKonum.Text = "";
            BirimleriDoldur(null);
            litFormBaslik.Text = "Yeni Ekipman";
            btnVazgec.Visible = false;
        }

        protected void btnKaydet_Click(object sender, EventArgs e)
        {
            string kod = txtKod.Text.Trim().ToUpper(new CultureInfo("tr-TR"));
            string ad = txtAd.Text.Trim();
            string konum = txtKonum.Text.Trim();
            object birim = ddlBirim.SelectedValue.Length > 0 ? (object)int.Parse(ddlBirim.SelectedValue) : null;

            if (kod.Length < 2 || ad.Length < 2)
            {
                Mesaj("Ekipman kodu ve adı en az 2 karakter olmalıdır.", MesajTuru.Hata);
                return;
            }

            int id;
            int.TryParse(hfId.Value, out id);

            int ayni = Convert.ToInt32(Veritabani.Deger(
                "SELECT COUNT(*) FROM EKIPMANLAR WHERE Ekipman_kodu = @k AND Ekipman_id <> @id", "@k", kod, "@id", id));
            if (ayni > 0)
            {
                Mesaj("\"" + kod + "\" kodlu bir ekipman zaten var. Ekipman kodları benzersiz olmalıdır.", MesajTuru.Hata);
                return;
            }

            if (id > 0)
            {
                Veritabani.Calistir(
                    "UPDATE EKIPMANLAR SET Ekipman_kodu = @k, Ekipman_adi = @a, Birim_id = @b, Konum = @kn WHERE Ekipman_id = @id",
                    "@k", kod, "@a", ad, "@b", birim, "@kn", konum, "@id", id);
                Gunluk.Islem("EKIPMAN_GUNCELLEME", "Ekipman #" + id + ": " + kod + " - " + ad);
                Mesaj("Ekipman güncellendi.");
            }
            else
            {
                int yeni = Veritabani.Ekle(
                    "INSERT INTO EKIPMANLAR (Ekipman_kodu, Ekipman_adi, Birim_id, Konum) VALUES (@k, @a, @b, @kn)",
                    "@k", kod, "@a", ad, "@b", birim, "@kn", konum);
                Gunluk.Islem("EKIPMAN_EKLEME", "Ekipman #" + yeni + ": " + kod + " - " + ad);
                Mesaj("Ekipman eklendi.");
            }

            FormuTemizle();
            Listele();
        }

        protected void btnVazgec_Click(object sender, EventArgs e)
        {
            FormuTemizle();
        }

        protected void btnAra_Click(object sender, EventArgs e)
        {
            Listele();
        }

        protected void rptListe_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            DataRow r = Veritabani.Satir("SELECT * FROM EKIPMANLAR WHERE Ekipman_id = @id", "@id", id);
            if (r == null) return;

            if (e.CommandName == "Arizalar")
            {
                litModalBaslik.Text = Bicim.Html(r["Ekipman_kodu"] + " - " + r["Ekipman_adi"]) + " — Arıza Kayıtları";
                litModalIcerik.Text = TanimDetay.ArizaTablosuHtml(this, "EKIPMAN_ID = @e", "@e", id);
                TanimDetay.ModalAc(this);
                return;
            }
            if (e.CommandName == "Duzenle")
            {
                int? birim = r["Birim_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["Birim_id"]);
                BirimleriDoldur(birim);
                hfId.Value = id.ToString();
                txtKod.Text = r["Ekipman_kodu"].ToString();
                txtAd.Text = r["Ekipman_adi"].ToString();
                txtKonum.Text = Convert.ToString(r["Konum"]);
                ddlBirim.SelectedValue = birim.HasValue ? birim.Value.ToString() : "";
                litFormBaslik.Text = "Ekipmanı Düzenle";
                btnVazgec.Visible = true;
                txtKod.Focus();
            }
            else if (e.CommandName == "Durum")
            {
                bool aktif = Convert.ToBoolean(r["Kayit_durum"]);
                Veritabani.Calistir("UPDATE EKIPMANLAR SET Kayit_durum = @d WHERE Ekipman_id = @id", "@d", !aktif, "@id", id);
                Gunluk.Islem(aktif ? "EKIPMAN_PASIF" : "EKIPMAN_AKTIF", "Ekipman #" + id + ": " + r["Ekipman_kodu"]);
                Mesaj(aktif ? "Ekipman pasife alındı." : "Ekipman aktifleştirildi.");
                Listele();
            }
        }
    }
}
