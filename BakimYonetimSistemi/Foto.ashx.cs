using System;
using System.Data;
using System.IO;
using System.Web;
using System.Web.SessionState;
using BakimYonetimSistemi.Altyapi;

namespace BakimYonetimSistemi
{
    /// <summary>
    /// Arıza fotoğraflarını yalnızca o kaydı görme yetkisi olan kullanıcılara gönderir.
    /// Dosyalar App_Data altında olduğundan doğrudan URL ile açılamaz.
    /// </summary>
    public class Foto : IHttpHandler, IReadOnlySessionState
    {
        public bool IsReusable { get { return false; } }

        public void ProcessRequest(HttpContext context)
        {
            var k = Oturum.Kullanici;
            int fotoId;
            if (k == null || !int.TryParse(context.Request.QueryString["id"], out fotoId))
            {
                context.Response.StatusCode = 404;
                return;
            }

            DataRow foto = Veritabani.Satir("SELECT IS_TALEBI_ID, DOSYA_ADI FROM TALEP_FOTOGRAFLARI WHERE FOTO_ID = @id", "@id", fotoId);
            if (foto == null || !Talep.GorebilirMi(Talep.Getir(Convert.ToInt32(foto["IS_TALEBI_ID"])), k))
            {
                context.Response.StatusCode = 404;
                return;
            }

            string yol = Fotograf.TamYol(foto["DOSYA_ADI"].ToString());
            if (!File.Exists(yol))
            {
                context.Response.StatusCode = 404;
                return;
            }

            context.Response.ContentType = "image/jpeg";
            context.Response.Cache.SetCacheability(HttpCacheability.Private);
            context.Response.Cache.SetMaxAge(TimeSpan.FromHours(1));
            context.Response.TransmitFile(yol);
        }
    }
}
