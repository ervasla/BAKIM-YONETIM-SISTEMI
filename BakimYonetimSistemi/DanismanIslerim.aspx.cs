using System;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class DanismanIslerim : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "DANISMAN_ISLERIM"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
        }
    }
}