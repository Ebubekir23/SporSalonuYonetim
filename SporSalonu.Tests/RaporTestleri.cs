using SporSalonu.Core.Istisnalar;
using SporSalonu.Core.Raporlar;
using SporSalonu.Core.Varliklar;
using SporSalonu.Data;

namespace SporSalonu.Tests
{
    // Test veritabanını diğer testler de kullandığı için her rapor testi ya kendi üyelerini arar
    // ya da başka testlerin kullanmadığı bir yıla/tarihe ait veri oluşturur.
    [Collection("Veritabani")]
    public class RaporTestleri
    {
        private const int AylikPaket = 1; // seed: Aylık, 30 gün, 1200 TL

        private readonly TestVeritabani db;

        public RaporTestleri(TestVeritabani db)
        {
            this.db = db;
        }

        // Verilen tarihte üye ekler ve ona aylık paket satar
        private async Task<(Uye uye, Uyelik uyelik)> UyelikliUye(SporSalonuDbContext baglam, DateTime tarih, string ad = "Rapor")
        {
            var s = db.Servisler(baglam, tarih);
            Uye uye = await s.Uye.EkleAsync(db.OrnekUye(ad, "Test"));
            Uyelik uyelik = await s.Uyelik.SatAsync(uye.Id, AylikPaket, DateOnly.FromDateTime(tarih));
            return (uye, uyelik);
        }

        [Fact]
        public async Task AylikGelir_OnIkiAy_OdemeYontemineGoreToplanir()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            DateTime mart = new DateTime(2024, 3, 15, 11, 0, 0);
            var (_, uyelik) = await UyelikliUye(baglam, mart);

            var s = db.Servisler(baglam, mart);
            await s.Uyelik.OdemeAlAsync(uyelik.Id, 500, OdemeYontemi.Nakit);
            await s.Uyelik.OdemeAlAsync(uyelik.Id, 300, OdemeYontemi.KrediKarti);
            await db.Servisler(baglam, new DateTime(2024, 5, 2)).Uyelik.OdemeAlAsync(uyelik.Id, 400, OdemeYontemi.Havale);

            List<AylikGelirSatiri> rapor = await s.Rapor.AylikGelirAsync(2024);

            Assert.Equal(12, rapor.Count);
            AylikGelirSatiri marts = rapor[2];
            Assert.Equal("Mart", marts.AyAdi);
            Assert.Equal(2, marts.OdemeSayisi);
            Assert.Equal(500, marts.Nakit);
            Assert.Equal(300, marts.KrediKarti);
            Assert.Equal(800, marts.Toplam);
            Assert.Equal(400, rapor[4].Havale);
            Assert.Equal(0, rapor[0].Toplam); // ödeme olmayan ay da listede
            Assert.Equal(1200, rapor.Sum(r => r.Toplam));
        }

        [Fact]
        public async Task AylikGelir_GecersizYil_DogrulamaHatasi()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();

            await Assert.ThrowsAsync<DogrulamaHatasi>(() => db.Servisler(baglam).Rapor.AylikGelirAsync(1990));
        }

        [Fact]
        public async Task BorcluUyeler_KalanBorcGosterilir_BorcuBitenCikmaz()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            var s = db.Servisler(baglam);
            var (borclu, borcluUyelik) = await UyelikliUye(baglam, TestVeritabani.Simdi, "Borçlu");
            var (_, odenmis) = await UyelikliUye(baglam, TestVeritabani.Simdi, "Ödemiş");
            await s.Uyelik.OdemeAlAsync(borcluUyelik.Id, 200, OdemeYontemi.Nakit);
            await s.Uyelik.OdemeAlAsync(odenmis.Id, 1200, OdemeYontemi.Havale);

            List<BorcluUyeSatiri> rapor = await s.Rapor.BorcluUyelerAsync();

            BorcluUyeSatiri satir = Assert.Single(rapor, r => r.UyelikId == borcluUyelik.Id);
            Assert.Equal(borclu.AdSoyad, satir.AdSoyad);
            Assert.Equal("Aylık", satir.Paket);
            Assert.Equal(200, satir.Odenen);
            Assert.Equal(1000, satir.KalanBorc);
            Assert.Equal(TestVeritabani.Simdi, satir.SonOdemeTarihi);
            Assert.DoesNotContain(rapor, r => r.UyelikId == odenmis.Id);
            Assert.Equal(rapor.OrderByDescending(r => r.KalanBorc).Select(r => r.KalanBorc), rapor.Select(r => r.KalanBorc));
        }

        [Fact]
        public async Task BitmekUzereVeSuresiBitenler_YenileyenUyeCikmaz()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            // Simdi = 3 Aralık 2026. 8 Kasım'da başlayan aylık üyelik 7 Aralık'ta biter (4 gün kaldı).
            var (yakinda, _) = await UyelikliUye(baglam, new DateTime(2026, 11, 8), "Yakında");
            var (yenileyen, _) = await UyelikliUye(baglam, new DateTime(2026, 11, 8), "Yenileyen");
            await db.Servisler(baglam).Uyelik.SatAsync(yenileyen.Id, AylikPaket, TestVeritabani.Bugun);
            // 20 Ekim'de başlayan 18 Kasım'da bitti (15 gün önce)
            var (biten, _) = await UyelikliUye(baglam, new DateTime(2026, 10, 20), "Biten");

            var rapor = db.Servisler(baglam).Rapor;
            List<UyelikBitisSatiri> yaklasan = await rapor.BitmekUzereOlanlarAsync(7);
            List<UyelikBitisSatiri> bitenler = await rapor.SuresiBitenlerAsync(30);

            UyelikBitisSatiri satir = Assert.Single(yaklasan, r => r.UyeId == yakinda.Id);
            Assert.Equal(4, satir.KalanGun);
            Assert.Equal("4 gün kaldı", satir.Durum);
            Assert.DoesNotContain(yaklasan, r => r.UyeId == yenileyen.Id);
            Assert.DoesNotContain(yaklasan, r => r.UyeId == biten.Id);

            UyelikBitisSatiri bitti = Assert.Single(bitenler, r => r.UyeId == biten.Id);
            Assert.Equal(-15, bitti.KalanGun);
            Assert.Equal("15 gün önce bitti", bitti.Durum);
            Assert.DoesNotContain(bitenler, r => r.UyeId == yakinda.Id);
        }

        [Fact]
        public async Task DersDoluluk_KayitVeYuzdeHesaplanir()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            var s = db.Servisler(baglam);
            Antrenor antrenor = await s.Antrenor.EkleAsync(db.OrnekAntrenor("Doluluk", "Hoca"));
            GrupDersi ders = await s.Ders.EkleAsync(new GrupDersi
            {
                Ad = "Rapor Pilates",
                AntrenorId = antrenor.Id,
                Gun = DayOfWeek.Wednesday,
                BaslangicSaati = new TimeOnly(19, 0),
                SureDakika = 50,
                Kontenjan = 4
            });
            var (uye, _) = await UyelikliUye(baglam, TestVeritabani.Simdi);
            await s.Ders.KayitOlAsync(uye.Id, ders.Id);

            List<DersDolulukSatiri> rapor = await s.Rapor.DersDolulukAsync();

            DersDolulukSatiri satir = Assert.Single(rapor, r => r.DersId == ders.Id);
            Assert.Equal("Çarşamba", satir.GunAdi);
            Assert.Equal("Doluluk Hoca", satir.Antrenor);
            Assert.Equal(1, satir.KayitliUye);
            Assert.Equal(3, satir.BosYer);
            Assert.Equal(25m, satir.DolulukYuzdesi);
            Assert.Equal(rapor.OrderByDescending(r => r.DolulukYuzdesi).Select(r => r.DolulukYuzdesi), rapor.Select(r => r.DolulukYuzdesi));
        }

        [Fact]
        public async Task SaatlikYogunluk_GirislerSaatlereDagitilir()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            DateTime aksam = new DateTime(2023, 6, 10, 18, 30, 0);
            var (uye1, _) = await UyelikliUye(baglam, aksam, "Akşam");
            var (uye2, _) = await UyelikliUye(baglam, aksam, "Akşam");
            // Sabah girip çıkan üye akşam tekrar gelir
            var sabah = db.Servisler(baglam, new DateTime(2023, 6, 10, 7, 5, 0));
            await sabah.Giris.GirisYapAsync(uye1.Id);
            await sabah.Giris.CikisYapAsync(uye1.Id);
            var s = db.Servisler(baglam, aksam);
            await s.Giris.GirisYapAsync(uye1.Id);
            await s.Giris.GirisYapAsync(uye2.Id);

            List<SaatlikYogunlukSatiri> rapor = await s.Rapor.SaatlikYogunlukAsync(1);

            Assert.Equal(17, rapor.Count); // 06:00 - 23:00
            Assert.Equal(2, rapor.Single(r => r.Saat == 18).GirisSayisi);
            Assert.Equal("18:00 - 19:00", rapor.Single(r => r.Saat == 18).SaatAraligi);
            Assert.Equal(1, rapor.Single(r => r.Saat == 7).GirisSayisi);
            Assert.Equal(3, rapor.Sum(r => r.GirisSayisi));
        }

        [Fact]
        public async Task GenelOzet_BuAyVeGecenAyGeliriAyrilir()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            DateTime subat = new DateTime(2022, 2, 10, 9, 0, 0);
            var (_, uyelik) = await UyelikliUye(baglam, new DateTime(2022, 1, 20), "Özet");
            await db.Servisler(baglam, new DateTime(2022, 1, 25)).Uyelik.OdemeAlAsync(uyelik.Id, 300, OdemeYontemi.Nakit);
            await db.Servisler(baglam, subat).Uyelik.OdemeAlAsync(uyelik.Id, 700, OdemeYontemi.KrediKarti);

            var rapor = db.Servisler(baglam, subat).Rapor;
            GenelOzet ozet = await rapor.GenelOzetAsync();
            List<BorcluUyeSatiri> borclular = await rapor.BorcluUyelerAsync();

            Assert.Equal(700, ozet.BuAyGelir);
            Assert.Equal(300, ozet.GecenAyGelir);
            Assert.Equal(borclular.Sum(b => b.KalanBorc), ozet.ToplamAlacak);
            Assert.True(ozet.AktifUyelikliUye >= 1); // 20 Ocak - 18 Şubat arası geçerli
            Assert.True(ozet.ToplamUye >= ozet.AktifUyelikliUye);
        }
    }
}
