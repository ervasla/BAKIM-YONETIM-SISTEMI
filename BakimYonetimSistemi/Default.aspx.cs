using System;
using System.Web.UI;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    /// <summary>Kök adres: giriş yapılmışsa ana sayfaya, yapılmamışsa giriş ekranına yönlendirir.</summary>
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect(Oturum.GirisYapildi ? "~/Anasayfa" : "~/Giris", true);
        }
    }
}
