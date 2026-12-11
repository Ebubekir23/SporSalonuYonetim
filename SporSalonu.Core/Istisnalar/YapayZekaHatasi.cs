namespace SporSalonu.Core.Istisnalar
{
    // Yapay zekâ servisine ulaşılamadı, anahtar geçersiz, kota doldu veya cevap kullanılamaz durumda
    public class YapayZekaHatasi : Exception
    {
        public YapayZekaHatasi(string mesaj, Exception? icHata = null) : base(mesaj, icHata)
        {
        }
    }
}
