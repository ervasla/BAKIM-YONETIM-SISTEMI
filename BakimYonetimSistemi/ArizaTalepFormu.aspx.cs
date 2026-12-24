using System;
using System.Data;
using System.Web.UI.WebControls;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class ArizaTalepFormu : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "ARIZA_BILDIR"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Cache.SetCacheability(System.Web.HttpCacheability.NoCache);
            Response.Cache.SetNoStore();
            Response.Cache.SetExpires(DateTime.UtcNow.AddDays(-1));

            if (IsPostBack)
            {
                string seciliEkipman = Request.Form[ddlEkipman.UniqueID];
                EkipmanlariDoldur();
                if (!string.IsNullOrEmpty(seciliEkipman) && ddlEkipman.Items.FindByValue(seciliEkipman) != null)
                    ddlEkipman.SelectedValue = seciliEkipman;

                string seciliAriza = Request.Form[ddlArizaKodu.UniqueID];
                ArizaKodlariniDoldur();
                if (!string.IsNullOrEmpty(seciliAriza) && ddlArizaKodu.Items.FindByValue(seciliAriza) != null)
                    ddlArizaKodu.SelectedValue = seciliAriza;
                return;
            }

            ListeDoldur(ddlBirim, "SELECT Birim_id ID, Birim_adi AD FROM BIRIMLER WHERE Kayit_durum = 1 ORDER BY Birim_adi", "Birim seçiniz");
            ArizaKodlariniDoldur();
            EkipmanlariDoldur();

            // Kullanıcının kendi birimi varsayılan olarak seçilir
            object birim = Veritabani.Deger("SELECT BIRIM_ID FROM KULLANICI WHERE KULLANICI_ID = @k", "@k", Kullanici.KullaniciId);
            if (birim != null && ddlBirim.Items.FindByValue(birim.ToString()) != null)
                ddlBirim.SelectedValue = birim.ToString();

            txtArizaTarihi.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtArizaSaati.Text = DateTime.Now.ToString("HH:mm");
        }

        private void ArizaKodlariniDoldur()
        {
            ddlArizaKodu.Items.Clear();
            ddlArizaKodu.Items.Add(new ListItem("Arıza türü seçiniz", ""));
            foreach (DataRow r in Veritabani.Tablo(
                "SELECT Ariza_id ID, Ariza_kodu KOD, CONCAT(Ariza_kodu, ' - ', Ariza_adi) AD FROM ARIZA_KODLARI WHERE Kayit_durum = 1 ORDER BY Ariza_kodu").Rows)
            {
                var item = new ListItem(r["AD"].ToString(), r["ID"].ToString());
                item.Attributes["data-kod"] = r["KOD"].ToString();
                ddlArizaKodu.Items.Add(item);
            }
        }

        private void EkipmanlariDoldur()
        {
            ddlEkipman.Items.Clear();
            ddlEkipman.Items.Add(new ListItem("-- Ekipman bağımsız / Genel alan --", ""));
            foreach (DataRow r in Veritabani.Tablo(
                "SELECT Ekipman_id ID, CONCAT(Ekipman_kodu, ' - ', Ekipman_adi) AD, Birim_id FROM EKIPMANLAR WHERE Kayit_durum = 1 ORDER BY Ekipman_kodu").Rows)
            {
                var item = new ListItem(r["AD"].ToString(), r["ID"].ToString());
                item.Attributes["data-birim"] = r["Birim_id"] == DBNull.Value ? "" : r["Birim_id"].ToString();
                ddlEkipman.Items.Add(item);
            }
        }

        private static void ListeDoldur(DropDownList ddl, string sql, string bosMetin)
        {
            ddl.Items.Clear();
            ddl.Items.Add(new ListItem(bosMetin, ""));
            foreach (DataRow r in Veritabani.Tablo(sql).Rows)
                ddl.Items.Add(new ListItem(r["AD"].ToString(), r["ID"].ToString()));
        }

        protected void btnGonder_Click(object sender, EventArgs e)
        {
            string aciklama = txtAciklama.Text.Trim();
            if (ddlBirim.SelectedValue == "" || ddlArizaKodu.SelectedValue == "")
            {
                Hata("Lütfen birim ve arıza türünü seçin.");
                return;
            }
            if (aciklama.Length < 10)
            {
                Hata("Arıza açıklaması en az 10 karakter olmalıdır.");
                return;
            }

            DateTime arizaTarihi, beklenen;
            TimeSpan arizaSaati;
            object pArizaTarihi = DateTime.TryParse(txtArizaTarihi.Text, out arizaTarihi) ? (object)arizaTarihi.Date : DateTime.Today;
            object pArizaSaati = TimeSpan.TryParse(txtArizaSaati.Text, out arizaSaati) ? (object)arizaSaati : null;
            object pBeklenen = DateTime.TryParse(txtBeklenenTarih.Text, out beklenen) ? (object)beklenen.Date : null;

            string fotoHatasi = Fotograf.Dogrula(fuFoto.PostedFiles);
            if (fotoHatasi != null)
            {
                Hata(fotoHatasi);
                return;
            }

            bool acil = rblOncelik.SelectedValue == "Acil";
            int talepId = 0;
            string talepNo = null;

            Veritabani.Islem(db =>
            {
                talepId = db.Ekle(@"INSERT INTO TALEPLER
                    (IS_TALEP_NO, TALEP_EDILEN_BIRIM_ID, ACIKLAMA, KARTLAMA_ACIKLAMASI, BEKLENEN_BAKIM_TARIHI, TALEP_TARIHI, TALEP_SAATI,
                     ARIZA_KODU_ID, EKIPMAN_ID, ONCELIK_DURUMU, EKIPMAN_DURUMU, UNITE_DURUMU, DURUM, OLUSTURAN_ID)
                    VALUES ('-', @birim, @aciklama, @kartlama, @beklenen, @tarih, @saat, @ariza, @ekipman, @oncelik, @ekDurum, @uniteDurum, 'ACIK', @olusturan)",
                    "@birim", int.Parse(ddlBirim.SelectedValue),
                    "@aciklama", aciklama,
                    "@kartlama", txtKartlama.Text.Trim(),
                    "@beklenen", pBeklenen,
                    "@tarih", pArizaTarihi,
                    "@saat", pArizaSaati,
                    "@ariza", int.Parse(ddlArizaKodu.SelectedValue),
                    "@ekipman", ddlEkipman.SelectedValue == "" ? null : (object)int.Parse(ddlEkipman.SelectedValue),
                    "@oncelik", acil ? "Acil" : "Normal",
                    "@ekDurum", rblEkipmanDurdu.SelectedValue,
                    "@uniteDurum", rblUniteDurdu.SelectedValue,
                    "@olusturan", Kullanici.KullaniciId);

                // Okunabilir kayıt numarası: ARZ-2026-00001
                talepNo = "ARZ-" + DateTime.Now.Year + "-" + talepId.ToString("00000");
                db.Calistir("UPDATE TALEPLER SET IS_TALEP_NO = @no WHERE IS_TALEBI_ID = @id", "@no", talepNo, "@id", talepId);

                db.Calistir(@"INSERT INTO TALEP_HAREKETLERI (IS_TALEBI_ID, KULLANICI_ID, ISLEM_TURU, YENI_DURUM, ACIKLAMA)
                              VALUES (@t, @k, @i, 'ACIK', @a)",
                    "@t", talepId, "@k", Kullanici.KullaniciId, "@i", IslemTuru.Olusturma, "@a", aciklama);
            });

            try
            {
                Talep.FotograflariKaydet(talepId, null, fuFoto.PostedFiles);
            }
            catch (Exception ex)
            {
                Gunluk.Hata(ex, "Fotoğraf kaydedilemedi");
                SonrakiSayfadaMesaj("Kayıt oluşturuldu ancak fotoğraflar kaydedilemedi.", MesajTuru.Uyari);
            }

            Gunluk.Islem("ARIZA_OLUSTURULDU", talepNo + (acil ? " (ACİL)" : ""));

            string bildirim = (acil ? "ACİL! " : "") + "Yeni arıza kaydı: " + talepNo + " - " +
                              (aciklama.Length > 80 ? aciklama.Substring(0, 80) + "..." : aciklama);
            Bildirim.Gonder(Bildirim.RoldekiKullanicilar(Roller.BakimPersoneli), talepId, bildirim);
            Bildirim.Gonder(Bildirim.RoldekiKullanicilar(Roller.Sef), talepId, bildirim);

            if (Session["BekleyenMesaj"] == null)
                SonrakiSayfadaMesaj("Arıza kaydınız oluşturuldu. Kayıt numarası: " + talepNo);
            Yonlendir("~/ArizaTalepDetay?id=" + talepId);
        }

        private void Hata(string mesaj)
        {
            pnlHata.Visible = true;
            litHata.Text = Server.HtmlEncode(mesaj);
        }
    }
}
