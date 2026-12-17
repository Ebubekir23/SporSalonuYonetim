using DevExpress.Images;
using DevExpress.XtraBars;

namespace SporSalonu.UI.Altyapi
{
    // DevExpress'in hazır SVG simge kütüphanesinden (Image Gallery) simge atar
    public static class Ikonlar
    {
        public static void Ata(BarItem dugme, string simge)
        {
            try
            {
                dugme.ImageOptions.SvgImage = ImageResourceCache.Default.GetSvgImage("svgimages/" + simge.Replace(" ", "%20"));
            }
            catch (Exception)
            {
                // Simge bulunamazsa düğme yazısıyla görünür; programın çalışmasını etkilemez
            }
        }
    }
}
