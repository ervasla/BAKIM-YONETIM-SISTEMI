using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;

namespace BakimYonetimSistemi.Altyapi
{
    /// <summary>
    /// Arıza fotoğraflarının güvenli şekilde kaydedilmesi.
    /// - Yalnızca JPG/PNG kabul edilir; dosya içeriği (imza baytları) kontrol edilir.
    /// - Görsel yeniden kodlanır: EXIF/konum bilgisi silinir (KVKK), boyut küçültülür.
    /// - Dosyalar App_Data altında saklanır; tarayıcıdan doğrudan açılamaz,
    ///   yalnızca yetkili kullanıcılar Foto.ashx üzerinden görüntüleyebilir.
    /// </summary>
    public static class Fotograf
    {
        public const int AzamiDosyaSayisi = 3;
        public const int AzamiBoyutMb = 8;
        private const int AzamiKenar = 1600;

        public static string Klasor
        {
            get
            {
                string k = HostingEnvironment.MapPath("~/App_Data/Fotograflar");
                Directory.CreateDirectory(k);
                return k;
            }
        }

        /// <summary>Yüklenen dosyaları doğrular; sorun varsa hata metni, yoksa null döner.</summary>
        public static string Dogrula(IList<HttpPostedFile> dosyalar)
        {
            var dolu = dosyalar.Where(d => d != null && d.ContentLength > 0).ToList();
            if (dolu.Count > AzamiDosyaSayisi)
                return "En fazla " + AzamiDosyaSayisi + " fotoğraf yükleyebilirsiniz.";

            foreach (var d in dolu)
            {
                if (d.ContentLength > AzamiBoyutMb * 1024 * 1024)
                    return "\"" + Path.GetFileName(d.FileName) + "\" dosyası " + AzamiBoyutMb + " MB sınırını aşıyor.";
                if (!GorselMi(d.InputStream))
                    return "\"" + Path.GetFileName(d.FileName) + "\" geçerli bir JPG veya PNG fotoğrafı değil.";
            }
            return null;
        }

        private static bool GorselMi(Stream s)
        {
            byte[] b = new byte[8];
            long konum = s.Position;
            int okunan = s.Read(b, 0, 8);
            s.Position = konum;
            if (okunan < 4) return false;

            bool jpg = b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF;
            bool png = b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47;
            return jpg || png;
        }

        /// <summary>Görseli temizleyip kaydeder ve oluşturulan dosya adını döner.</summary>
        public static string Kaydet(HttpPostedFile dosya)
        {
            string ad = Guid.NewGuid().ToString("N") + ".jpg";
            string yol = Path.Combine(Klasor, ad);

            using (var kaynak = Image.FromStream(dosya.InputStream, true, true))
            {
                YonuDuzelt(kaynak);

                double oran = Math.Min(1.0, (double)AzamiKenar / Math.Max(kaynak.Width, kaynak.Height));
                int g = Math.Max(1, (int)(kaynak.Width * oran));
                int y = Math.Max(1, (int)(kaynak.Height * oran));

                // Yeni bir bitmap'e çizmek, EXIF dahil tüm üst verileri dışarıda bırakır
                using (var hedef = new Bitmap(g, y))
                using (var cizim = Graphics.FromImage(hedef))
                {
                    cizim.Clear(Color.White);
                    cizim.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    cizim.SmoothingMode = SmoothingMode.HighQuality;
                    cizim.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    cizim.DrawImage(kaynak, 0, 0, g, y);

                    var kodlayici = ImageCodecInfo.GetImageEncoders().First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                    using (var p = new EncoderParameters(1))
                    {
                        p.Param[0] = new EncoderParameter(Encoder.Quality, 82L);
                        hedef.Save(yol, kodlayici, p);
                    }
                }
            }
            return ad;
        }

        // Telefonla çekilen fotoğraflar EXIF'teki yön bilgisine göre döndürülür
        private static void YonuDuzelt(Image img)
        {
            const int YonEtiketi = 0x0112;
            if (!img.PropertyIdList.Contains(YonEtiketi)) return;

            int yon = img.GetPropertyItem(YonEtiketi).Value[0];
            switch (yon)
            {
                case 3: img.RotateFlip(RotateFlipType.Rotate180FlipNone); break;
                case 6: img.RotateFlip(RotateFlipType.Rotate90FlipNone); break;
                case 8: img.RotateFlip(RotateFlipType.Rotate270FlipNone); break;
            }
        }

        public static string TamYol(string dosyaAdi)
        {
            // Dizin dışına çıkma (../) girişimlerine karşı yalnızca dosya adı kullanılır
            return Path.Combine(Klasor, Path.GetFileName(dosyaAdi));
        }
    }
}
