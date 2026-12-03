namespace SporSalonu.Core.Istisnalar
{
    // Kullanıcının girdiği bir alan geçersiz (boş ad, hatalı telefon...).
    // Alan özelliği arayüzde ilgili kutuyu işaretlemek için kullanılır.
    public class DogrulamaHatasi : Exception
    {
        public string Alan { get; }

        public DogrulamaHatasi(string alan, string mesaj) : base(mesaj)
        {
            Alan = alan;
        }
    }
}
