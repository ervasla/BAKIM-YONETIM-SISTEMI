using System;
using System.Configuration;
using System.Web.UI;

namespace BakimYonetimSistemi
{
    /// <summary>Herkese açık KVKK aydınlatma metni ve çerez politikası (giriş gerektirmez).</summary>
    public partial class KvkkAydinlatma : Page
    {
        protected string VeriSorumlusu
        {
            get { return ConfigurationManager.AppSettings["VeriSorumlusu"] ?? "Veri Sorumlusu"; }
        }

        protected string Adres
        {
            get { return ConfigurationManager.AppSettings["VeriSorumlusuAdres"]; }
        }

        protected string Eposta
        {
            get { return ConfigurationManager.AppSettings["KvkkEposta"]; }
        }

        protected string SonGuncelleme
        {
            get { return ConfigurationManager.AppSettings["KvkkSonGuncelleme"] ?? "-"; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }
    }
}
