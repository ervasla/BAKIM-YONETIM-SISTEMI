using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi.Kontroller
{
    public enum ListeModu
    {
        /// <summary>Kullanıcının kendi bildirdiği arızalar</summary>
        Bildirdiklerim,
        /// <summary>Henüz kimseye atanmamış yeni arızalar (bakım havuzu)</summary>
        GelenArizalar,
        /// <summary>Bakım personeline atanmış arızalar</summary>
        Islerim,
        /// <summary>Dış danışmana aktarılmış arızalar</summary>
        Danisman,
        /// <summary>Tüm arızalar (Bakım Onarım Şefi)</summary>
        Tumu
    }

    /// <summary>
    /// Arıza listesi: filtreleme, sayfalama ve (yönetim modunda) Excel'e aktarma.
    /// Aynı kontrol, role göre farklı ekranlarda farklı modlarla kullanılır.
    /// </summary>
    public partial class TalepListesi : UserControl
    {
        private const int SayfaBoyutu = 15;
        private const string AktifKodu = "AKTIF";

        public ListeModu Mod { get; set; }

        private int Sayfa
        {
            get { return ViewState["Sayfa"] == null ? 0 : (int)ViewState["Sayfa"]; }
            set { ViewState["Sayfa"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            bool yonetim = Mod == ListeModu.Tumu;
            phYonetimFiltreleri.Visible = yonetim;
            btnDisaAktar.Visible = yonetim;

            if (!IsPostBack)
            {
                FiltreleriDoldur();
                Listele();
            }
        }

        private void FiltreleriDoldur()
        {
            ddlDurum.Items.Clear();
            ddlDurum.Items.Add(new ListItem("Tümü", ""));
            ddlDurum.Items.Add(new ListItem("Aktif (sonuçlanmamış)", AktifKodu));
            foreach (string d in TalepDurumu.Tumu)
                ddlDurum.Items.Add(new ListItem(TalepDurumu.Ad(d), d));

            // Üzerinde çalışılan listelerde varsayılan olarak yalnızca aktif kayıtlar gösterilir
            if (Mod == ListeModu.Islerim || Mod == ListeModu.Danisman)
                ddlDurum.SelectedValue = AktifKodu;
            if (Mod == ListeModu.GelenArizalar)
                ddlDurum.Enabled = false;

            if (Mod == ListeModu.Tumu)
            {
                ddlBirim.Items.Clear();
                ddlBirim.Items.Add(new ListItem("Tümü", ""));
                foreach (DataRow r in Veritabani.Tablo("SELECT Birim_id, Birim_adi FROM BIRIMLER ORDER BY Birim_adi").Rows)
                    ddlBirim.Items.Add(new ListItem(r["Birim_adi"].ToString(), r["Birim_id"].ToString()));

                ddlPersonel.Items.Clear();
                ddlPersonel.Items.Add(new ListItem("Tümü", ""));
                ddlPersonel.Items.Add(new ListItem("Atanmamış", "0"));
                foreach (DataRow r in Veritabani.Tablo(
                    "SELECT KULLANICI_ID, CONCAT(ADI, ' ', SOYADI) AD FROM KULLANICI WHERE ROL_ID IN (2, 3) ORDER BY ADI",
                    new object[0]).Rows)
                    ddlPersonel.Items.Add(new ListItem(r["AD"].ToString(), r["KULLANICI_ID"].ToString()));
            }
        }

        /// <summary>Moda ve filtrelere göre WHERE koşulunu ve parametreleri oluşturur.</summary>
        private string Kosul(List<object> p)
        {
            var k = Oturum.Kullanici;
            var sb = new StringBuilder(" WHERE T.KAYIT_DURUMU = 1");

            switch (Mod)
            {
                case ListeModu.Bildirdiklerim:
                    sb.Append(" AND T.OLUSTURAN_ID = @kul");
                    p.AddRange(new object[] { "@kul", k.KullaniciId });
                    break;
                case ListeModu.GelenArizalar:
                    sb.Append(" AND T.DURUM = 'ACIK' AND T.ATANAN_PERSONEL_ID IS NULL");
                    break;
                case ListeModu.Islerim:
                    sb.Append(" AND T.ATANAN_PERSONEL_ID = @kul");
                    p.AddRange(new object[] { "@kul", k.KullaniciId });
                    break;
                case ListeModu.Danisman:
                    sb.Append(" AND T.DANISMAN_ID = @kul");
                    p.AddRange(new object[] { "@kul", k.KullaniciId });
                    break;
            }

            string ara = txtAra.Text.Trim();
            if (ara.Length > 0)
            {
                sb.Append(" AND (T.IS_TALEP_NO LIKE @ara OR T.ACIKLAMA LIKE @ara OR E.Ekipman_adi LIKE @ara OR E.Ekipman_kodu LIKE @ara)");
                p.AddRange(new object[] { "@ara", "%" + ara + "%" });
            }

            if (ddlDurum.Enabled && ddlDurum.SelectedValue == AktifKodu)
                sb.Append(" AND T.DURUM NOT IN ('COZULDU', 'KAPATILDI', 'IPTAL')");
            else if (ddlDurum.Enabled && ddlDurum.SelectedValue.Length > 0)
            {
                sb.Append(" AND T.DURUM = @durum");
                p.AddRange(new object[] { "@durum", ddlDurum.SelectedValue });
            }

            if (ddlOncelik.SelectedValue.Length > 0)
            {
                sb.Append(" AND T.ONCELIK_DURUMU = @oncelik");
                p.AddRange(new object[] { "@oncelik", ddlOncelik.SelectedValue });
            }

            if (Mod == ListeModu.Tumu)
            {
                if (ddlBirim.SelectedValue.Length > 0)
                {
                    sb.Append(" AND T.TALEP_EDILEN_BIRIM_ID = @birim");
                    p.AddRange(new object[] { "@birim", int.Parse(ddlBirim.SelectedValue) });
                }
                if (ddlPersonel.SelectedValue == "0")
                    sb.Append(" AND T.ATANAN_PERSONEL_ID IS NULL");
                else if (ddlPersonel.SelectedValue.Length > 0)
                {
                    sb.Append(" AND T.ATANAN_PERSONEL_ID = @personel");
                    p.AddRange(new object[] { "@personel", int.Parse(ddlPersonel.SelectedValue) });
                }
            }
            return sb.ToString();
        }

        private const string Kaynak = @"
            FROM TALEPLER T
            LEFT JOIN BIRIMLER B   ON B.Birim_id = T.TALEP_EDILEN_BIRIM_ID
            LEFT JOIN EKIPMANLAR E ON E.Ekipman_id = T.EKIPMAN_ID
            LEFT JOIN KULLANICI P  ON P.KULLANICI_ID = T.ATANAN_PERSONEL_ID
            LEFT JOIN KULLANICI O  ON O.KULLANICI_ID = T.OLUSTURAN_ID
            LEFT JOIN KULLANICI D  ON D.KULLANICI_ID = T.DANISMAN_ID
            LEFT JOIN ARIZA_KODLARI A ON A.Ariza_id = T.ARIZA_KODU_ID";

        private void Listele()
        {
            var p = new List<object>();
            string kosul = Kosul(p);

            int toplam = Convert.ToInt32(Veritabani.Deger("SELECT COUNT(*) " + Kaynak + kosul, p.ToArray()));
            int sayfaSayisi = Math.Max(1, (int)Math.Ceiling(toplam / (double)SayfaBoyutu));
            if (Sayfa >= sayfaSayisi) Sayfa = sayfaSayisi - 1;

            // Acil ve aktif kayıtlar her zaman en üstte
            string sql = @"SELECT T.IS_TALEBI_ID, T.IS_TALEP_NO, T.ACIKLAMA, T.ONCELIK_DURUMU, T.DURUM, T.OLUSTURMA_TARIHI,
                                  B.Birim_adi, E.Ekipman_kodu + ' - ' + E.Ekipman_adi AS EKIPMAN,
                                  P.ADI + ' ' + P.SOYADI AS ATANAN_ADI " + Kaynak + kosul + @"
                           ORDER BY CASE WHEN T.DURUM IN ('COZULDU','KAPATILDI','IPTAL') THEN 1 ELSE 0 END,
                                    CASE WHEN T.ONCELIK_DURUMU = 'Acil' THEN 1 ELSE 0 END DESC, T.IS_TALEBI_ID DESC
                           OFFSET @offset ROWS FETCH NEXT @limit ROWS ONLY";
            p.AddRange(new object[] { "@limit", SayfaBoyutu, "@offset", Sayfa * SayfaBoyutu });

            DataTable dt = Veritabani.Tablo(sql, p.ToArray());
            rptTalepler.DataSource = dt;
            rptTalepler.DataBind();

            pnlBos.Visible = toplam == 0;
            litBosMesaj.Text = BosMesaji();
            litToplam.Text = toplam > 0 ? "Toplam <strong>" + toplam + "</strong> kayıt" : "";
            pnlSayfalama.Visible = sayfaSayisi > 1;
            litSayfa.Text = (Sayfa + 1) + " / " + sayfaSayisi;
            btnOnceki.Enabled = Sayfa > 0;
            btnSonraki.Enabled = Sayfa < sayfaSayisi - 1;
        }

        private string BosMesaji()
        {
            bool filtreli = txtAra.Text.Trim().Length > 0 || ddlOncelik.SelectedValue.Length > 0;
            if (filtreli) return "Filtrelere uygun kayıt bulunamadı.";
            switch (Mod)
            {
                case ListeModu.Bildirdiklerim: return "Henüz bir arıza bildirmediniz.";
                case ListeModu.GelenArizalar: return "Bekleyen yeni arıza yok. Harika!";
                case ListeModu.Islerim: return "Üzerinizde bekleyen iş bulunmuyor.";
                case ListeModu.Danisman: return "Size aktarılmış bir arıza kaydı bulunmuyor.";
                default: return "Kayıt bulunamadı.";
            }
        }

        protected void btnFiltrele_Click(object sender, EventArgs e)
        {
            Sayfa = 0;
            Listele();
        }

        protected void btnTemizle_Click(object sender, EventArgs e)
        {
            txtAra.Text = "";
            ddlOncelik.SelectedIndex = 0;
            FiltreleriDoldur();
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

        /// <summary>Filtrelenmiş listeyi Excel'in Türkçe ayarlarında doğru açılan CSV olarak indirir.</summary>
        protected void btnDisaAktar_Click(object sender, EventArgs e)
        {
            if (Mod != ListeModu.Tumu || !Oturum.Kullanici.SefMi) return;

            var p = new List<object>();
            string sql = @"SELECT T.IS_TALEP_NO, T.OLUSTURMA_TARIHI, T.DURUM, T.ONCELIK_DURUMU, B.Birim_adi,
                                  E.Ekipman_kodu + ' - ' + E.Ekipman_adi AS EKIPMAN, A.Ariza_adi,
                                  O.ADI + ' ' + O.SOYADI AS OLUSTURAN, P.ADI + ' ' + P.SOYADI AS ATANAN,
                                  D.ADI + ' ' + D.SOYADI AS DANISMAN, T.COZUM_TARIHI, T.KAPANIS_TARIHI, T.ACIKLAMA "
                         + Kaynak + Kosul(p) + " ORDER BY T.IS_TALEBI_ID DESC";
            DataTable dt = Veritabani.Tablo(sql, p.ToArray());

            var sb = new StringBuilder();
            sb.AppendLine("Kayıt No;Oluşturma;Durum;Öncelik;Birim;Ekipman;Arıza Türü;Bildiren;Atanan;Dış Danışman;Çözüm Tarihi;Kapanış Tarihi;Açıklama");
            foreach (DataRow r in dt.Rows)
            {
                sb.AppendLine(string.Join(";", new[]
                {
                    Csv(r["IS_TALEP_NO"]), Csv(Bicim.TarihSaat(r["OLUSTURMA_TARIHI"])), Csv(TalepDurumu.Ad(r["DURUM"].ToString())),
                    Csv(r["ONCELIK_DURUMU"]), Csv(r["Birim_adi"]), Csv(r["EKIPMAN"]), Csv(r["Ariza_adi"]),
                    Csv(r["OLUSTURAN"]), Csv(r["ATANAN"]), Csv(r["DANISMAN"]),
                    Csv(r["COZUM_TARIHI"] == DBNull.Value ? "" : Bicim.TarihSaat(r["COZUM_TARIHI"])),
                    Csv(r["KAPANIS_TARIHI"] == DBNull.Value ? "" : Bicim.TarihSaat(r["KAPANIS_TARIHI"])),
                    Csv(r["ACIKLAMA"])
                }));
            }

            Gunluk.Islem("DISA_AKTARMA", dt.Rows.Count + " arıza kaydı CSV olarak indirildi");

            Response.Clear();
            Response.ContentType = "text/csv";
            Response.ContentEncoding = new UTF8Encoding(true);
            Response.AddHeader("Content-Disposition", "attachment; filename=arizalar-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".csv");
            Response.BinaryWrite(new UTF8Encoding(true).GetPreamble());
            Response.Write(sb.ToString());
            Response.End();
        }

        private static string Csv(object deger)
        {
            string s = deger == null || deger == DBNull.Value ? "" : deger.ToString();
            // Excel formül enjeksiyonuna karşı (=, +, -, @ ile başlayan hücreler)
            if (s.Length > 0 && "=+-@".IndexOf(s[0]) >= 0) s = "'" + s;
            s = s.Replace("\r", " ").Replace("\n", " ");
            return "\"" + s.Replace("\"", "\"\"") + "\"";
        }
    }
}
