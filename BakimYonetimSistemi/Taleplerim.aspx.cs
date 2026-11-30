using System;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class Taleplerim : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "TALEPLERIM"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
        }
    }
}