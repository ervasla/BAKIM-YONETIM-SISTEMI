using System;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class GelenArizalar : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "GELEN_ARIZALAR"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
        }
    }
}