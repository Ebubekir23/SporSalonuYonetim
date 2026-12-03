namespace SporSalonu.Core.Istisnalar
{
    public class KayitBulunamadiHatasi : Exception
    {
        public KayitBulunamadiHatasi(string kayitTuru, int id)
            : base($"{kayitTuru} bulunamadı (Id: {id}). Silinmiş olabilir.")
        {
        }
    }
}
