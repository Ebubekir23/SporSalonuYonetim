using SporSalonu.Core.Raporlar;

namespace SporSalonu.Core.Arayuzler
{
    // Raporlar birden fazla tabloyu birleştirip özetler; sorgular veri katmanında,
    // tarih hesapları ve yorumlama iş katmanında (RaporServisi) yapılır.
    public interface IRaporRepository
    {
        Task<List<OdemeKaydi>> OdemelerAsync(DateTime baslangic, DateTime bitis);

        // Kalan borcu olan üyelikler (pasif üyeler dahil; borç silinmez)
        Task<List<BorcluUyeSatiri>> BorcluUyeliklerAsync();

        // Her aktif üyenin en son biten üyeliği, bitiş tarihi verilen aralıktaysa
        Task<List<SonUyelikKaydi>> SonUyelikBitisleriAsync(DateOnly baslangic, DateOnly bitis);

        Task<List<DersDolulukSatiri>> DersDolulukAsync();

        Task<List<DateTime>> GirisZamanlariAsync(DateTime baslangic, DateTime bitis);

        Task<int> UyeSayisiAsync();
        Task<int> AktifUyelikliUyeSayisiAsync(DateOnly bugun);
        Task<int> SalondakiUyeSayisiAsync(DateTime gunBaslangici);
    }
}
