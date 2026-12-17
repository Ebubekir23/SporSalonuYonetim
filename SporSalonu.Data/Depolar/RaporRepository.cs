using Microsoft.EntityFrameworkCore;
using SporSalonu.Core.Arayuzler;
using SporSalonu.Core.Raporlar;

namespace SporSalonu.Data.Depolar
{
    // Raporlar sadece okur; AsNoTracking ile değişiklik takibi yapılmaz (daha hızlı)
    public class RaporRepository : IRaporRepository
    {
        private readonly SporSalonuDbContext baglam;

        public RaporRepository(SporSalonuDbContext baglam)
        {
            this.baglam = baglam;
        }

        public async Task<List<OdemeKaydi>> OdemelerAsync(DateTime baslangic, DateTime bitis)
        {
            return await baglam.Odemeler.AsNoTracking()
                .Where(o => o.Tarih >= baslangic && o.Tarih < bitis)
                .Select(o => new OdemeKaydi(o.Tarih, o.Tutar, o.Yontem))
                .ToListAsync();
        }

        public async Task<List<BorcluUyeSatiri>> BorcluUyeliklerAsync()
        {
            return await baglam.Uyelikler.AsNoTracking()
                .Where(u => u.Fiyat > u.Odemeler.Sum(o => o.Tutar))
                .Select(u => new BorcluUyeSatiri
                {
                    UyeId = u.UyeId,
                    UyelikId = u.Id,
                    AdSoyad = u.Uye.Ad + " " + u.Uye.Soyad,
                    Telefon = u.Uye.Telefon,
                    Paket = u.Paket.Ad,
                    BaslangicTarihi = u.BaslangicTarihi,
                    BitisTarihi = u.BitisTarihi,
                    Fiyat = u.Fiyat,
                    Odenen = u.Odemeler.Sum(o => o.Tutar),
                    SonOdemeTarihi = u.Odemeler.Max(o => (DateTime?)o.Tarih)
                })
                .OrderByDescending(s => s.Fiyat - s.Odenen)
                .ToListAsync();
        }

        public async Task<List<SonUyelikKaydi>> SonUyelikBitisleriAsync(DateOnly baslangic, DateOnly bitis)
        {
            // Üyenin daha geç biten bir üyeliği varsa (yenilemiş) listede çıkmaz
            return await baglam.Uyelikler.AsNoTracking()
                .Where(u => u.Uye.Aktif
                    && u.BitisTarihi >= baslangic && u.BitisTarihi <= bitis
                    && !baglam.Uyelikler.Any(d => d.UyeId == u.UyeId && d.BitisTarihi > u.BitisTarihi))
                .OrderBy(u => u.BitisTarihi)
                .Select(u => new SonUyelikKaydi(u.UyeId, u.Id, u.Uye.Ad, u.Uye.Soyad, u.Uye.Telefon, u.Paket.Ad, u.BitisTarihi))
                .ToListAsync();
        }

        public async Task<List<DersDolulukSatiri>> DersDolulukAsync()
        {
            return await baglam.GrupDersleri.AsNoTracking()
                .Select(d => new DersDolulukSatiri
                {
                    DersId = d.Id,
                    Ders = d.Ad,
                    Antrenor = d.Antrenor.Ad + " " + d.Antrenor.Soyad,
                    Gun = d.Gun,
                    BaslangicSaati = d.BaslangicSaati,
                    Kontenjan = d.Kontenjan,
                    KayitliUye = d.Kayitlar.Count
                })
                .ToListAsync();
        }

        public async Task<List<DateTime>> GirisZamanlariAsync(DateTime baslangic, DateTime bitis)
        {
            return await baglam.GirisKayitlari.AsNoTracking()
                .Where(g => g.GirisZamani >= baslangic && g.GirisZamani < bitis)
                .Select(g => g.GirisZamani)
                .ToListAsync();
        }

        public Task<int> UyeSayisiAsync()
        {
            return baglam.Uyeler.CountAsync(u => u.Aktif);
        }

        public Task<int> AktifUyelikliUyeSayisiAsync(DateOnly bugun)
        {
            return baglam.Uyeler.CountAsync(u => u.Aktif
                && u.Uyelikler.Any(m => m.BaslangicTarihi <= bugun && m.BitisTarihi >= bugun));
        }

        // Bugün giriş yapıp henüz çıkış yapmamış üyeler
        public Task<int> SalondakiUyeSayisiAsync(DateTime gunBaslangici)
        {
            return baglam.GirisKayitlari.CountAsync(g => g.GirisZamani >= gunBaslangici && g.CikisZamani == null);
        }
    }
}
