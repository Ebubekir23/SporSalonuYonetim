using SporSalonu.Core.Istisnalar;
using SporSalonu.Core.Varliklar;
using SporSalonu.Data;

namespace SporSalonu.Tests
{
    [Collection("Veritabani")]
    public class DersVeOlcumTestleri
    {
        private const int AylikPaket = 1;
        private readonly TestVeritabani db;

        public DersVeOlcumTestleri(TestVeritabani db)
        {
            this.db = db;
        }

        private static GrupDersi Ders(string ad, int antrenorId, DayOfWeek gun, int saat, int dakika = 60, int kontenjan = 10)
        {
            return new GrupDersi
            {
                Ad = ad,
                AntrenorId = antrenorId,
                Gun = gun,
                BaslangicSaati = new TimeOnly(saat, 0),
                SureDakika = dakika,
                Kontenjan = kontenjan
            };
        }

        private static async Task<Uye> UyelikliUye(TestVeritabani db, ServisSeti s)
        {
            Uye uye = await s.Uye.EkleAsync(db.OrnekUye());
            await s.Uyelik.SatAsync(uye.Id, AylikPaket, TestVeritabani.Bugun);
            return uye;
        }

        [Fact]
        public async Task Antrenor_AyniSaatteIkiDers_Verilemez()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            ServisSeti s = db.Servisler(baglam);
            Antrenor antrenor = await s.Antrenor.EkleAsync(db.OrnekAntrenor());

            await s.Ders.EkleAsync(Ders("Pilates", antrenor.Id, DayOfWeek.Monday, 18));
            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Ders.EkleAsync(Ders("Yoga", antrenor.Id, DayOfWeek.Monday, 18, 30)));

            // ders bitince başlayan ders sorun değil
            await s.Ders.EkleAsync(Ders("Yoga", antrenor.Id, DayOfWeek.Monday, 19));
        }

        [Theory]
        [InlineData(5, 60)]   // salon açılmadan
        [InlineData(22, 90)]  // kapanıştan sonra biter
        [InlineData(10, 10)]  // çok kısa
        public async Task Ders_GecersizSaatVeyaSure_DogrulamaHatasi(int saat, int dakika)
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            ServisSeti s = db.Servisler(baglam);
            Antrenor antrenor = await s.Antrenor.EkleAsync(db.OrnekAntrenor());

            await Assert.ThrowsAsync<DogrulamaHatasi>(() => s.Ders.EkleAsync(Ders("Spinning", antrenor.Id, DayOfWeek.Tuesday, saat, dakika)));
        }

        [Fact]
        public async Task DersKaydi_KontenjanDolunca_Alinmaz()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            ServisSeti s = db.Servisler(baglam);
            Antrenor antrenor = await s.Antrenor.EkleAsync(db.OrnekAntrenor());
            GrupDersi ders = await s.Ders.EkleAsync(Ders("Zumba", antrenor.Id, DayOfWeek.Wednesday, 20, kontenjan: 2));

            await s.Ders.KayitOlAsync((await UyelikliUye(db, s)).Id, ders.Id);
            Uye ikinci = await UyelikliUye(db, s);
            await s.Ders.KayitOlAsync(ikinci.Id, ders.Id);

            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Ders.KayitOlAsync(ikinci.Id, ders.Id)); // zaten kayıtlı
            Uye ucuncu = await UyelikliUye(db, s);
            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Ders.KayitOlAsync(ucuncu.Id, ders.Id)); // kontenjan dolu
        }

        [Fact]
        public async Task DersKaydi_UyeligiYoksa_VeyaSaatCakisirsa_Alinmaz()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            ServisSeti s = db.Servisler(baglam);
            Antrenor a1 = await s.Antrenor.EkleAsync(db.OrnekAntrenor());
            Antrenor a2 = await s.Antrenor.EkleAsync(db.OrnekAntrenor("Ayşe", "Çelik"));
            GrupDersi box = await s.Ders.EkleAsync(Ders("Kickbox", a1.Id, DayOfWeek.Friday, 18));
            GrupDersi yoga = await s.Ders.EkleAsync(Ders("Yoga", a2.Id, DayOfWeek.Friday, 18, 45));

            Uye uyeligiYok = await s.Uye.EkleAsync(db.OrnekUye());
            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Ders.KayitOlAsync(uyeligiYok.Id, box.Id));

            Uye uye = await UyelikliUye(db, s);
            await s.Ders.KayitOlAsync(uye.Id, box.Id);
            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Ders.KayitOlAsync(uye.Id, yoga.Id));

            await s.Ders.KaydiSilAsync(uye.Id, box.Id);
            await s.Ders.KayitOlAsync(uye.Id, yoga.Id);
        }

        [Fact]
        public async Task Antrenor_DersiVarken_SilinemezPasifYapilamaz()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            ServisSeti s = db.Servisler(baglam);
            Antrenor antrenor = await s.Antrenor.EkleAsync(db.OrnekAntrenor());
            GrupDersi ders = await s.Ders.EkleAsync(Ders("Crossfit", antrenor.Id, DayOfWeek.Saturday, 10));

            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Antrenor.SilAsync(antrenor.Id));
            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Antrenor.AktiflikDegistirAsync(antrenor.Id, false));

            await s.Ders.SilAsync(ders.Id);
            await s.Antrenor.SilAsync(antrenor.Id);
        }

        [Fact]
        public async Task HaftalikProgram_PazartesidenBaslarSaateGoreSiralanir()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            ServisSeti s = db.Servisler(baglam);
            Antrenor antrenor = await s.Antrenor.EkleAsync(db.OrnekAntrenor());
            await s.Ders.EkleAsync(Ders("Pazar Yoga", antrenor.Id, DayOfWeek.Sunday, 9));
            await s.Ders.EkleAsync(Ders("Pzt Akşam", antrenor.Id, DayOfWeek.Monday, 21));
            await s.Ders.EkleAsync(Ders("Pzt Sabah", antrenor.Id, DayOfWeek.Monday, 7));

            List<string> sira = (await s.Ders.HaftalikProgramAsync())
                .Where(d => d.AntrenorId == antrenor.Id).Select(d => d.Ad).ToList();

            Assert.Equal(new[] { "Pzt Sabah", "Pzt Akşam", "Pazar Yoga" }, sira);
        }

        [Fact]
        public async Task Olcum_Ozet_KiloDegisimiVeVkiHesaplanir()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            ServisSeti s = db.Servisler(baglam);
            Uye uye = db.OrnekUye();
            uye.BoyCm = 180;
            await s.Uye.EkleAsync(uye);

            await s.Olcum.EkleAsync(new Olcum { UyeId = uye.Id, Tarih = TestVeritabani.Bugun.AddDays(-60), KiloKg = 90m, YagOrani = 25m });
            await s.Olcum.EkleAsync(new Olcum { UyeId = uye.Id, Tarih = TestVeritabani.Bugun, KiloKg = 81m, YagOrani = 21.5m });

            var ozet = await s.Olcum.OzetAsync(uye.Id);

            Assert.Equal(2, ozet.OlcumSayisi);
            Assert.Equal(-9m, ozet.KiloDegisimi);
            Assert.Equal(-3.5m, ozet.YagDegisimi);
            Assert.Equal(25.0m, ozet.GuncelVki);   // 81 / 1.8^2
            Assert.Equal("Fazla kilolu", ozet.VkiDurumu);
        }

        [Fact]
        public async Task Olcum_AyniGunIkinciVeyaGelecekTarih_Girilemez()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            ServisSeti s = db.Servisler(baglam);
            Uye uye = await s.Uye.EkleAsync(db.OrnekUye());

            await s.Olcum.EkleAsync(new Olcum { UyeId = uye.Id, Tarih = TestVeritabani.Bugun, KiloKg = 70m });
            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Olcum.EkleAsync(new Olcum { UyeId = uye.Id, Tarih = TestVeritabani.Bugun, KiloKg = 71m }));
            await Assert.ThrowsAsync<DogrulamaHatasi>(() => s.Olcum.EkleAsync(new Olcum { UyeId = uye.Id, Tarih = TestVeritabani.Bugun.AddDays(1), KiloKg = 70m }));
            await Assert.ThrowsAsync<DogrulamaHatasi>(() => s.Olcum.EkleAsync(new Olcum { UyeId = uye.Id, Tarih = TestVeritabani.Bugun.AddDays(-1), KiloKg = 20m }));
        }
    }
}
