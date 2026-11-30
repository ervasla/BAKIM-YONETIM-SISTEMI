using System;
using System.Collections.Generic;
using System.Data;
using System.Web.UI.WebControls;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    /// <summary>
    /// Rol bazlı ekran yetkilerinin yönetimi (yalnızca Bakım Onarım Şefi).
    /// Şef rolü kodda her ekrana erişir; burada Personel, Bakım Personeli ve Dış Danışman rolleri düzenlenir.
    /// </summary>
    public partial class YetkiYonetimi : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "YETKILER"; } }

        /// <summary>Her rolün erişmesi gereken ekranlar; kaldırılamaz.</summary>
        private static readonly HashSet<string> ZorunluEkranlar =
            new HashSet<string> { "ANASAYFA", "OZET", "ARIZA_DETAY", "BILDIRIMLER", "PROFIL" };

        private static readonly int[] DuzenlenebilirRoller = { Roller.Personel, Roller.BakimPersoneli, Roller.Danisman };

        private string _sonGrup;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) Listele();
        }

        private void Listele()
        {
            _sonGrup = null;
            rptEkranlar.DataSource = Veritabani.Tablo(@"
                SELECT E.EKRAN_ID, E.EKRAN_KODU, E.EKRAN_ADI, E.IKON, E.GRUP,
                       CASE WHEN EXISTS(SELECT 1 FROM ROL_EKRAN_YETKI Y WHERE Y.EKRAN_ID = E.EKRAN_ID AND Y.ROL_ID = 1) THEN 1 ELSE 0 END AS R1,
                       CASE WHEN EXISTS(SELECT 1 FROM ROL_EKRAN_YETKI Y WHERE Y.EKRAN_ID = E.EKRAN_ID AND Y.ROL_ID = 2) THEN 1 ELSE 0 END AS R2,
                       CASE WHEN EXISTS(SELECT 1 FROM ROL_EKRAN_YETKI Y WHERE Y.EKRAN_ID = E.EKRAN_ID AND Y.ROL_ID = 4) THEN 1 ELSE 0 END AS R4
                FROM EKRANLAR E
                ORDER BY E.SIRA");
            rptEkranlar.DataBind();
        }

        protected bool Zorunlu(object ekranKodu)
        {
            return ZorunluEkranlar.Contains(Convert.ToString(ekranKodu));
        }

        /// <summary>Grup değiştiğinde tabloya bir ara başlık satırı ekler.</summary>
        protected string GrupSatiri(object grup)
        {
            string g = Convert.ToString(grup);
            if (g == _sonGrup) return "";
            _sonGrup = g;
            return "<tr class=\"grup-satiri\"><td colspan=\"5\">" + Bicim.Html(g) + "</td></tr>";
        }

        protected void btnKaydet_Click(object sender, EventArgs e)
        {
            // ekranId => o ekrana erişebilen roller
            var secimler = new List<int[]>();
            foreach (RepeaterItem item in rptEkranlar.Items)
            {
                int ekranId = int.Parse(((HiddenField)item.FindControl("hfEkranId")).Value);
                var p = (CheckBox)item.FindControl("chkPersonel");
                var b = (CheckBox)item.FindControl("chkBakim");
                var d = (CheckBox)item.FindControl("chkDanisman");
                // Devre dışı (zorunlu) kutular formla gönderilmez; bunlar her zaman yetkilidir
                bool zorunlu = !p.Enabled;

                if (zorunlu || p.Checked) secimler.Add(new[] { Roller.Personel, ekranId });
                if (zorunlu || b.Checked) secimler.Add(new[] { Roller.BakimPersoneli, ekranId });
                if (zorunlu || d.Checked) secimler.Add(new[] { Roller.Danisman, ekranId });
            }

            Veritabani.Islem(db =>
            {
                db.Calistir("DELETE FROM ROL_EKRAN_YETKI WHERE ROL_ID IN (1, 2, 4)");
                foreach (int[] s in secimler)
                    db.Calistir("INSERT INTO ROL_EKRAN_YETKI (ROL_ID, EKRAN_ID) VALUES (@r, @e)", "@r", s[0], "@e", s[1]);
            });

            Yetki.OnbellegiTemizle();
            Gunluk.Islem("YETKI_DEGISTI", "Rol-ekran yetkileri güncellendi (" + Ozet(secimler) + ")");
            Mesaj("Yetkiler kaydedildi. Değişiklikler kullanıcıların bir sonraki sayfa açılışında geçerli olur.");
            Listele();
        }

        private static string Ozet(List<int[]> secimler)
        {
            int p = 0, b = 0, d = 0;
            foreach (int[] s in secimler)
            {
                if (s[0] == Roller.Personel) p++;
                else if (s[0] == Roller.BakimPersoneli) b++;
                else d++;
            }
            return "Personel: " + p + ", Bakım Personeli: " + b + ", Dış Danışman: " + d + " ekran";
        }

        /// <summary>veritabani_kurulum.sql içindeki varsayılan yetki dağılımına döner.</summary>
        protected void btnVarsayilan_Click(object sender, EventArgs e)
        {
            Veritabani.Islem(db =>
            {
                db.Calistir("DELETE FROM ROL_EKRAN_YETKI WHERE ROL_ID IN (1, 2, 4)");
                db.Calistir(@"INSERT INTO ROL_EKRAN_YETKI (ROL_ID, EKRAN_ID)
                              SELECT 1, EKRAN_ID FROM EKRANLAR
                              WHERE EKRAN_KODU IN ('ANASAYFA','OZET','ARIZA_BILDIR','TALEPLERIM','ARIZA_DETAY','BILDIRIMLER','PROFIL')");
                db.Calistir(@"INSERT INTO ROL_EKRAN_YETKI (ROL_ID, EKRAN_ID)
                              SELECT 2, EKRAN_ID FROM EKRANLAR
                              WHERE EKRAN_KODU IN ('ANASAYFA','OZET','ARIZA_BILDIR','TALEPLERIM','GELEN_ARIZALAR','ISLERIM','ARIZA_DETAY','BILDIRIMLER','PROFIL')");
                db.Calistir(@"INSERT INTO ROL_EKRAN_YETKI (ROL_ID, EKRAN_ID)
                              SELECT 4, EKRAN_ID FROM EKRANLAR
                              WHERE EKRAN_KODU IN ('ANASAYFA','OZET','DANISMAN_ISLERIM','ARIZA_DETAY','BILDIRIMLER','PROFIL')");
                // Şef rolü kodda her ekrana erişir; tablo tutarlı kalsın diye tüm ekranlar eklenir
                db.Calistir(@"INSERT INTO ROL_EKRAN_YETKI (ROL_ID, EKRAN_ID) SELECT 3, E.EKRAN_ID FROM EKRANLAR E WHERE NOT EXISTS (SELECT 1 FROM ROL_EKRAN_YETKI Y WHERE Y.ROL_ID = 3 AND Y.EKRAN_ID = E.EKRAN_ID)");
            });

            Yetki.OnbellegiTemizle();
            Gunluk.Islem("YETKI_DEGISTI", "Rol-ekran yetkileri varsayılanlara döndürüldü");
            Mesaj("Yetkiler varsayılan ayarlara döndürüldü.");
            Listele();
        }
    }
}
