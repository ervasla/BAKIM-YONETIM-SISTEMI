using System;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class Islerim : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "ISLERIM"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
        }
    }
}