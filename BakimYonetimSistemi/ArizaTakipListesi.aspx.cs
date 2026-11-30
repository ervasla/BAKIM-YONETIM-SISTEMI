using System;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    public partial class ArizaTakipListesi : YetkiliSayfa
    {
        protected override string EkranKodu { get { return "TUM_ARIZALAR"; } }

        protected void Page_Load(object sender, EventArgs e)
        {
        }
    }
}