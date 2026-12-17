using System.Net.Sockets;
using DevExpress.XtraEditors;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SporSalonu.Core.Istisnalar;

namespace SporSalonu.UI.Altyapi
{
    // Kullanıcıya gösterilen tüm mesaj kutuları buradan geçer.
    // Hatalar türüne göre ayrılır: doğrulama ve iş kuralı hataları "uyarı", bağlantı sorunları "hata" olarak gösterilir.
    public static class Mesaj
    {
        public static void Bilgi(IWin32Window? sahip, string metin)
        {
            XtraMessageBox.Show(sahip, metin, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Uyari(IWin32Window? sahip, string metin)
        {
            XtraMessageBox.Show(sahip, metin, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Onay(IWin32Window? sahip, string soru)
        {
            return XtraMessageBox.Show(sahip, soru, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void Hata(IWin32Window? sahip, Exception hata)
        {
            // Asıl hata çoğu zaman bir sarmalayıcı hatanın içinde gelir
            while ((hata is System.Reflection.TargetInvocationException || hata is AggregateException) && hata.InnerException != null)
                hata = hata.InnerException;

            switch (hata)
            {
                case DogrulamaHatasi:
                case IsKuraliHatasi:
                    Uyari(sahip, hata.Message);
                    break;

                case KayitBulunamadiHatasi:
                    XtraMessageBox.Show(sahip, hata.Message + "\nListeyi yenileyin.", "Kayıt bulunamadı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    break;

                case YapayZekaHatasi:
                    XtraMessageBox.Show(sahip, hata.Message, "Yapay zekâ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    break;

                default:
                    XtraMessageBox.Show(sahip, HataAciklamasi(hata), "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
            }
        }

        // Teknik hataları kullanıcının anlayacağı ve ne yapacağını bileceği bir cümleye çevirir
        private static string HataAciklamasi(Exception hata)
        {
            Exception ic = hata;
            while (ic.InnerException != null && ic is not NpgsqlException)
                ic = ic.InnerException;

            if (ic is NpgsqlException { InnerException: SocketException } || ic is SocketException)
                return "Veritabanına bağlanılamadı. PostgreSQL'in (Docker'daki sporsalonu-db) çalıştığından emin olun.\n\n" +
                       "Proje klasöründe: docker compose up -d";
            if (ic is PostgresException pg && pg.SqlState == "28P01")
                return "Veritabanı kullanıcı adı veya parolası hatalı. appsettings.json dosyasındaki bağlantı bilgilerini kontrol edin.";
            if (ic is NpgsqlException)
                return "Veritabanı hatası: " + ic.Message;
            if (hata is DbUpdateConcurrencyException)
                return "Kayıt bu arada başka bir yerde değiştirilmiş veya silinmiş. Listeyi yenileyip tekrar deneyin.";
            if (hata is InvalidOperationException && hata.Message.Contains("appsettings"))
                return hata.Message;

            return "Beklenmeyen bir hata oluştu:\n" + hata.Message;
        }
    }
}
