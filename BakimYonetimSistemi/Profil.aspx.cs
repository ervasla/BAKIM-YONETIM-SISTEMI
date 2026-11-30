using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Text.RegularExpressions;
using BakimYonetimSistemi.Altyapi;
using Newtonsoft.Json;

namespace BakimYonetimSistemi
{
    public partial class Profil : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "PROFIL"; } }

        private const string KullaniciSorgusu = @"
            SELECT K.KULLANICI_ID, K.KULLANICI_ADI, K.ADI, K.SOYADI, K.EPOSTA, K.TELEFON, K.ROL_ID,
                   K.FIRMA_ADI, K.UZMANLIK, K.SON_GIRIS, K.OLUSTURMA_TARIHI, B.Birim_adi
            FROM KULLANICI K LEFT JOIN BIRIMLER B ON B.Birim_id = K.BIRIM_ID
            WHERE K.KULLANICI_ID = @id";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Doldur();
        }

        private void Doldur()
        {
            DataRow k = Veritabani.Satir(KullaniciSorgusu, "@id", Kullanici.KullaniciId);
            if (k == null) return;

            litBasharf.Text = Bicim.Html(Kullanici.Basharfler);
            litAdSoyad.Text = Bicim.Html(k["ADI"] + " " + k["SOYADI"]);
            litRol.Text = Bicim.Html(Roller.Ad(Convert.ToInt32(k["ROL_ID"])));
            litKullaniciAdi.Text = Bicim.Html(k["KULLANICI_ADI"]);

            if (Convert.ToInt32(k["ROL_ID"]) == Roller.Danisman)
            {
                litBirimEtiket.Text = "Firma";
                litBirim.Text = Bicim.BosIse(k["FIRMA_ADI"]);
                phUzmanlik.Visible = true;
                litUzmanlik.Text = Bicim.BosIse(k["UZMANLIK"]);
            }
            else
            {
                litBirim.Text = Bicim.BosIse(k["Birim_adi"]);
            }

            litSonGiris.Text = Bicim.TarihSaat(k["SON_GIRIS"]);
            litOlusturma.Text = Bicim.Tarih(k["OLUSTURMA_TARIHI"]);
            txtEposta.Text = Convert.ToString(k["EPOSTA"]);
            txtTelefon.Text = Convert.ToString(k["TELEFON"]);

            DataRow onay = Veritabani.Satir(
                "SELECT TOP 1 METIN_SURUMU, ONAY_TARIHI FROM KVKK_ONAYLARI WHERE KULLANICI_ID = @id ORDER BY ONAY_ID DESC",
                "@id", Kullanici.KullaniciId);
            litKvkkTarih.Text = onay == null ? "-" : Bicim.TarihSaat(onay["ONAY_TARIHI"]);
            litKvkkSurum.Text = onay == null ? "-" : Bicim.Html(onay["METIN_SURUMU"]);
        }

        protected void btnKaydet_Click(object sender, EventArgs e)
        {
            string eposta = txtEposta.Text.Trim();
            string telefon = txtTelefon.Text.Trim();

            if (eposta.Length > 0 && !Regex.IsMatch(eposta, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                Mesaj("Geçerli bir e-posta adresi girin.", MesajTuru.Hata);
                return;
            }
            if (telefon.Length > 0 && !Regex.IsMatch(telefon, @"^\+?[0-9 ()\-]{10,20}$"))
            {
                Mesaj("Telefon numarası yalnızca rakam, boşluk, +, ( ) ve - içerebilir (10-20 karakter).", MesajTuru.Hata);
                return;
            }

            Veritabani.Calistir("UPDATE KULLANICI SET EPOSTA = @e, TELEFON = @t WHERE KULLANICI_ID = @id",
                "@e", eposta, "@t", telefon, "@id", Kullanici.KullaniciId);
            Gunluk.Islem("PROFIL_GUNCELLEME", "İletişim bilgileri güncellendi");
            Mesaj("İletişim bilgileriniz kaydedildi.");
            Doldur();
        }

        /// <summary>KVKK m.11 kapsamında kullanıcının kendi kişisel verilerinin dökümü (şifre özeti hariç).</summary>
        protected void btnVeriIndir_Click(object sender, EventArgs e)
        {
            int id = Kullanici.KullaniciId;
            DataRow k = Veritabani.Satir(KullaniciSorgusu, "@id", id);
            if (k == null) return;

            var onaylar = new List<object>();
            foreach (DataRow r in Veritabani.Tablo(
                "SELECT METIN_SURUMU, ONAY_TARIHI, IP_ADRESI FROM KVKK_ONAYLARI WHERE KULLANICI_ID = @id ORDER BY ONAY_ID", "@id", id).Rows)
                onaylar.Add(new { Surum = r["METIN_SURUMU"], Tarih = Bicim.TarihSaat(r["ONAY_TARIHI"]), IpAdresi = r["IP_ADRESI"] });

            var islemler = new List<object>();
            foreach (DataRow r in Veritabani.Tablo(
                "SELECT TOP 50 TARIH, ISLEM, DETAY, IP_ADRESI FROM ISLEM_KAYITLARI WHERE KULLANICI_ID = @id ORDER BY LOG_ID DESC", "@id", id).Rows)
                islemler.Add(new { Tarih = Bicim.TarihSaat(r["TARIH"]), Islem = r["ISLEM"], Detay = r["DETAY"], IpAdresi = r["IP_ADRESI"] });

            int arizaSayisi = Convert.ToInt32(Veritabani.Deger(
                "SELECT COUNT(*) FROM TALEPLER WHERE OLUSTURAN_ID = @id AND KAYIT_DURUMU = 1", "@id", id));
            int fotoSayisi = Convert.ToInt32(Veritabani.Deger(
                "SELECT COUNT(*) FROM TALEP_FOTOGRAFLARI WHERE YUKLEYEN_ID = @id", "@id", id));

            var dokum = new
            {
                Aciklama = "6698 sayılı KVKK m.11 kapsamında kişisel veri dökümü. Şifre geri döndürülemez özet olarak saklandığından dökümde yer almaz.",
                OlusturmaTarihi = DateTime.Now.ToString("dd.MM.yyyy HH:mm"),
                Kullanici = new
                {
                    KullaniciAdi = k["KULLANICI_ADI"],
                    Ad = k["ADI"],
                    Soyad = k["SOYADI"],
                    Eposta = k["EPOSTA"],
                    Telefon = k["TELEFON"],
                    Rol = Roller.Ad(Convert.ToInt32(k["ROL_ID"])),
                    Birim = k["Birim_adi"],
                    Firma = k["FIRMA_ADI"],
                    Uzmanlik = k["UZMANLIK"],
                    SonGiris = Bicim.TarihSaat(k["SON_GIRIS"]),
                    HesapOlusturma = Bicim.TarihSaat(k["OLUSTURMA_TARIHI"])
                },
                OlusturdugumArizaKaydiSayisi = arizaSayisi,
                YukledigimFotografSayisi = fotoSayisi,
                KvkkOnaylari = onaylar,
                SonIslemKayitlari = islemler
            };

            // DBNull değerleri JSON'da null olarak yazılır
            string json = JsonConvert.SerializeObject(dokum, Formatting.Indented);

            Gunluk.Islem("KVKK_VERI_DOKUMU", "Kullanıcı kendi kişisel veri dökümünü indirdi");

            Response.Clear();
            Response.ContentType = "application/json";
            Response.ContentEncoding = new UTF8Encoding(false);
            Response.AddHeader("Content-Disposition",
                "attachment; filename=kisisel-verilerim-" + DateTime.Now.ToString("yyyyMMdd") + ".json");
            Response.Write(json);
            Response.End();
        }
    }
}
