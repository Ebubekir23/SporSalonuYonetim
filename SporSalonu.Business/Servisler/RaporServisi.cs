using System.Globalization;
using SporSalonu.Core.Arayuzler;
using SporSalonu.Core.Istisnalar;
using SporSalonu.Core.Raporlar;
using SporSalonu.Core.Varliklar;

namespace SporSalonu.Business.Servisler
{
    // Yönetici raporları: gelir, borçlular, biten üyelikler, ders doluluğu, salon yoğunluğu ve ana ekran özeti
    public class RaporServisi
    {
        private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

        private readonly IRaporRepository raporlar;
        private readonly Func<DateTime> simdi;

        public RaporServisi(IRaporRepository raporlar, Func<DateTime>? simdi = null)
        {
            this.raporlar = raporlar;
            this.simdi = simdi ?? (() => DateTime.Now);
        }

        private DateOnly Bugun
        {
            get { return DateOnly.FromDateTime(simdi()); }
        }

        // Seçilen yılın 12 ayı (ödeme olmayan aylar 0 görünür, grafik boşluksuz çizilsin)
        public async Task<List<AylikGelirSatiri>> AylikGelirAsync(int yil)
        {
            if (yil < 2000 || yil > simdi().Year + 1)
                throw new DogrulamaHatasi("Yıl", $"Yıl 2000 ile {simdi().Year + 1} arasında olmalı.");

            List<OdemeKaydi> odemeler = await raporlar.OdemelerAsync(new DateTime(yil, 1, 1), new DateTime(yil + 1, 1, 1));

            Dictionary<int, AylikGelirSatiri> aylar = new Dictionary<int, AylikGelirSatiri>();
            for (int ay = 1; ay <= 12; ay++)
            {
                aylar[ay] = new AylikGelirSatiri
                {
                    Yil = yil,
                    Ay = ay,
                    AyAdi = Turkce.DateTimeFormat.GetMonthName(ay)
                };
            }

            foreach (OdemeKaydi odeme in odemeler)
            {
                AylikGelirSatiri satir = aylar[odeme.Tarih.Month];
                satir.OdemeSayisi++;
                switch (odeme.Yontem)
                {
                    case OdemeYontemi.Nakit:
                        satir.Nakit += odeme.Tutar;
                        break;
                    case OdemeYontemi.KrediKarti:
                        satir.KrediKarti += odeme.Tutar;
                        break;
                    default:
                        satir.Havale += odeme.Tutar;
                        break;
                }
            }

            return aylar.Values.ToList();
        }

        public Task<List<BorcluUyeSatiri>> BorcluUyelerAsync()
        {
            return raporlar.BorcluUyeliklerAsync();
        }

        // Önümüzdeki "gun" gün içinde bitecek ve henüz yenilenmemiş üyelikler (hatırlatma araması için)
        public async Task<List<UyelikBitisSatiri>> BitmekUzereOlanlarAsync(int gun = 7)
        {
            if (gun < 0 || gun > 90)
                throw new DogrulamaHatasi("Gün", "Gün sayısı 0 ile 90 arasında olmalı.");
            return Cevir(await raporlar.SonUyelikBitisleriAsync(Bugun, Bugun.AddDays(gun)));
        }

        // Son "gun" gün içinde bitmiş ve yenilenmemiş üyelikler (geri kazanma araması için)
        public async Task<List<UyelikBitisSatiri>> SuresiBitenlerAsync(int gun = 30)
        {
            if (gun < 1 || gun > 365)
                throw new DogrulamaHatasi("Gün", "Gün sayısı 1 ile 365 arasında olmalı.");
            List<UyelikBitisSatiri> liste = Cevir(await raporlar.SonUyelikBitisleriAsync(Bugun.AddDays(-gun), Bugun.AddDays(-1)));
            liste.Reverse(); // en son biten en üstte
            return liste;
        }

        // En dolu dersler üstte
        public async Task<List<DersDolulukSatiri>> DersDolulukAsync()
        {
            List<DersDolulukSatiri> liste = await raporlar.DersDolulukAsync();
            foreach (DersDolulukSatiri satir in liste)
                satir.GunAdi = Turkce.DateTimeFormat.GetDayName(satir.Gun);

            return liste
                .OrderByDescending(s => s.DolulukYuzdesi)
                .ThenBy(s => ((int)s.Gun + 6) % 7)
                .ThenBy(s => s.BaslangicSaati)
                .ToList();
        }

        // Son "gun" gündeki girişlerin saatlere göre dağılımı (salonun en kalabalık saatleri)
        public async Task<List<SaatlikYogunlukSatiri>> SaatlikYogunlukAsync(int gun = 30)
        {
            if (gun < 1 || gun > 365)
                throw new DogrulamaHatasi("Gün", "Gün sayısı 1 ile 365 arasında olmalı.");

            DateTime bitis = simdi().Date.AddDays(1);
            List<DateTime> girisler = await raporlar.GirisZamanlariAsync(bitis.AddDays(-gun), bitis);

            int[] sayilar = new int[24];
            foreach (DateTime giris in girisler)
                sayilar[giris.Hour]++;

            List<SaatlikYogunlukSatiri> liste = new List<SaatlikYogunlukSatiri>();
            for (int saat = 6; saat < 23; saat++) // salon 06:00 - 23:00 açık
            {
                liste.Add(new SaatlikYogunlukSatiri
                {
                    Saat = saat,
                    SaatAraligi = $"{saat:00}:00 - {saat + 1:00}:00",
                    GirisSayisi = sayilar[saat],
                    GunlukOrtalama = Math.Round((decimal)sayilar[saat] / gun, 2)
                });
            }
            return liste;
        }

        public async Task<GenelOzet> GenelOzetAsync()
        {
            DateTime an = simdi();
            DateTime bugun = an.Date;
            DateTime buAy = new DateTime(an.Year, an.Month, 1);

            List<OdemeKaydi> odemeler = await raporlar.OdemelerAsync(buAy.AddMonths(-1), buAy.AddMonths(1));
            List<BorcluUyeSatiri> borclular = await raporlar.BorcluUyeliklerAsync();

            return new GenelOzet
            {
                ToplamUye = await raporlar.UyeSayisiAsync(),
                AktifUyelikliUye = await raporlar.AktifUyelikliUyeSayisiAsync(Bugun),
                BuAyGelir = odemeler.Where(o => o.Tarih >= buAy).Sum(o => o.Tutar),
                GecenAyGelir = odemeler.Where(o => o.Tarih < buAy).Sum(o => o.Tutar),
                ToplamAlacak = borclular.Sum(b => b.KalanBorc),
                BorcluUyeSayisi = borclular.Select(b => b.UyeId).Distinct().Count(),
                BugunGiris = (await raporlar.GirisZamanlariAsync(bugun, bugun.AddDays(1))).Count,
                SuAnSalonda = await raporlar.SalondakiUyeSayisiAsync(bugun),
                BuHaftaBitecekUyelik = (await raporlar.SonUyelikBitisleriAsync(Bugun, Bugun.AddDays(7))).Count
            };
        }

        private List<UyelikBitisSatiri> Cevir(List<SonUyelikKaydi> kayitlar)
        {
            List<UyelikBitisSatiri> liste = new List<UyelikBitisSatiri>();
            foreach (SonUyelikKaydi k in kayitlar)
            {
                liste.Add(new UyelikBitisSatiri
                {
                    UyeId = k.UyeId,
                    UyelikId = k.UyelikId,
                    AdSoyad = $"{k.Ad} {k.Soyad}",
                    Telefon = k.Telefon,
                    Paket = k.Paket,
                    BitisTarihi = k.BitisTarihi,
                    KalanGun = k.BitisTarihi.DayNumber - Bugun.DayNumber
                });
            }
            return liste;
        }
    }
}
