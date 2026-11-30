using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web.UI.WebControls;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class IslemKayitlari : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "ISLEM_KAYITLARI"; } }

        private const int SayfaBoyutu = 50;

        private int Sayfa
        {
            get { return ViewState["Sayfa"] == null ? 0 : (int)ViewState["Sayfa"]; }
            set { ViewState["Sayfa"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                IslemTurleriniDoldur();
                Listele();
            }
        }

        private void IslemTurleriniDoldur()
        {
            ddlIslem.Items.Clear();
            ddlIslem.Items.Add(new ListItem("Tümü", ""));
            foreach (DataRow r in Veritabani.Tablo("SELECT DISTINCT ISLEM FROM ISLEM_KAYITLARI ORDER BY ISLEM").Rows)
                ddlIslem.Items.Add(new ListItem(r["ISLEM"].ToString(), r["ISLEM"].ToString()));
        }

        private static DateTime? Tarih(string deger)
        {
            DateTime t;
            return DateTime.TryParseExact(deger, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out t)
                ? t : (DateTime?)null;
        }

        private void Listele()
        {
            var sb = new StringBuilder(" FROM ISLEM_KAYITLARI WHERE 1 = 1");
            var p = new List<object>();

            DateTime? bas = Tarih(txtBaslangic.Text);
            DateTime? bit = Tarih(txtBitis.Text);
            if (bas.HasValue) { sb.Append(" AND TARIH >= @bas"); p.AddRange(new object[] { "@bas", bas.Value }); }
            if (bit.HasValue) { sb.Append(" AND TARIH < @bit"); p.AddRange(new object[] { "@bit", bit.Value.AddDays(1) }); }
            if (ddlIslem.SelectedValue.Length > 0) { sb.Append(" AND ISLEM = @islem"); p.AddRange(new object[] { "@islem", ddlIslem.SelectedValue }); }
            string kul = txtKullanici.Text.Trim();
            if (kul.Length > 0) { sb.Append(" AND KULLANICI_ADI LIKE @kul"); p.AddRange(new object[] { "@kul", "%" + kul + "%" }); }

            int toplam = Convert.ToInt32(Veritabani.Deger("SELECT COUNT(*)" + sb, p.ToArray()));
            int sayfaSayisi = Math.Max(1, (int)Math.Ceiling(toplam / (double)SayfaBoyutu));
            if (Sayfa >= sayfaSayisi) Sayfa = sayfaSayisi - 1;

            p.AddRange(new object[] { "@limit", SayfaBoyutu, "@offset", Sayfa * SayfaBoyutu });
            DataTable dt = Veritabani.Tablo("SELECT *" + sb + " ORDER BY LOG_ID DESC OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY", p.ToArray());

            rptKayitlar.DataSource = dt;
            rptKayitlar.DataBind();
            pnlBos.Visible = toplam == 0;
            litToplam.Text = toplam + " kayıt";
            pnlSayfalama.Visible = sayfaSayisi > 1;
            litSayfa.Text = (Sayfa + 1) + " / " + sayfaSayisi;
            btnOnceki.Enabled = Sayfa > 0;
            btnSonraki.Enabled = Sayfa < sayfaSayisi - 1;
        }

        protected string IslemRengi(object islem)
        {
            string s = Convert.ToString(islem);
            if (s.Contains("BASARISIZ") || s.Contains("KILIT") || s.Contains("YETKISIZ")) return "oncelik-acil";
            if (s == "GIRIS" || s == "CIKIS") return "durum-acik";
            if (s.Contains("SIL") || s.Contains("PASIF") || s.Contains("TEMIZ") || s.Contains("ANONIM")) return "durum-devam";
            if (s.Contains("YETKI") || s.Contains("SIFRE") || s.Contains("KVKK")) return "durum-danisman";
            return "oncelik-normal";
        }

        protected void btnFiltrele_Click(object sender, EventArgs e)
        {
            Sayfa = 0;
            Listele();
        }

        protected void btnTemizle_Click(object sender, EventArgs e)
        {
            txtBaslangic.Text = "";
            txtBitis.Text = "";
            txtKullanici.Text = "";
            ddlIslem.SelectedIndex = 0;
            Sayfa = 0;
            Listele();
        }

        protected void btnOnceki_Click(object sender, EventArgs e)
        {
            if (Sayfa > 0) Sayfa--;
            Listele();
        }

        protected void btnSonraki_Click(object sender, EventArgs e)
        {
            Sayfa++;
            Listele();
        }

        protected void btnEskileriTemizle_Click(object sender, EventArgs e)
        {
            int silinen = Veritabani.Calistir("DELETE FROM ISLEM_KAYITLARI WHERE TARIH < DATEADD(YEAR, -2, GETDATE())");
            Gunluk.Islem("LOG_TEMIZLEME", "2 yıldan eski " + silinen + " işlem kaydı silindi (KVKK saklama süresi)");
            Mesaj(silinen > 0 ? silinen + " eski kayıt silindi." : "2 yıldan eski kayıt bulunmuyor.", silinen > 0 ? MesajTuru.Basari : MesajTuru.Bilgi);
            IslemTurleriniDoldur();
            Listele();
        }
    }
}
