using SporSalonu.Core.Istisnalar;
using SporSalonu.Core.Varliklar;
using SporSalonu.Data;

namespace SporSalonu.Tests
{
    // Servisler gerçek PostgreSQL test veritabanı üzerinde denenir
    [Collection("Veritabani")]
    public class ServisTestleri
    {
        private const int AylikPaket = 1;   // seed: Aylık, 30 gün, 1200 TL
        private const int YillikPaket = 4;  // seed: Yıllık, 365 gün, 10500 TL

        private readonly TestVeritabani db;

        public ServisTestleri(TestVeritabani db)
        {
            this.db = db;
        }

        [Fact]
        public async Task UyeEkle_TelefonDuzenlenir_KayitTarihiBugun()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            var s = db.Servisler(baglam);

            Uye uye = db.OrnekUye();
            uye.Telefon = "+90 " + uye.Telefon.Substring(1);
            await s.Uye.EkleAsync(uye);

            Assert.True(uye.Id > 0);
            Assert.StartsWith("05", uye.Telefon);
            Assert.Equal(TestVeritabani.Bugun, uye.KayitTarihi);
        }

        [Fact]
        public async Task UyeEkle_AyniTelefon_IsKuraliHatasi()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            var s = db.Servisler(baglam);

            Uye ilk = await s.Uye.EkleAsync(db.OrnekUye());
            Uye ikinci = db.OrnekUye("Veli", "Demir");
            ikinci.Telefon = ilk.Telefon;

            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Uye.EkleAsync(ikinci));
        }

        [Fact]
        public async Task UyeAra_AdinBirParcasiyla_Bulur()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            var s = db.Servisler(baglam);
            await s.Uye.EkleAsync(db.OrnekUye("Zeynep", "Arslanoğlu"));

            List<Uye> sonuc = await s.Uye.AraAsync("arslan");

            Assert.Contains(sonuc, u => u.Soyad == "Arslanoğlu");
        }

        [Fact]
        public async Task PaketSat_BitisTarihiPaketSuresineGoreHesaplanir()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            var s = db.Servisler(baglam);
            Uye uye = await s.Uye.EkleAsync(db.OrnekUye());

            Uyelik uyelik = await s.Uyelik.SatAsync(uye.Id, AylikPaket, TestVeritabani.Bugun);

            Assert.Equal(TestVeritabani.Bugun, uyelik.BaslangicTarihi);
            Assert.Equal(TestVeritabani.Bugun.AddDays(29), uyelik.BitisTarihi);
            Assert.Equal(1200m, uyelik.Fiyat);
        }

        [Fact]
        public async Task PaketSat_DevamEdenUyelikVarsa_SonundanBaslar()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            var s = db.Servisler(baglam);
            Uye uye = await s.Uye.EkleAsync(db.OrnekUye());

            Uyelik ilk = await s.Uyelik.SatAsync(uye.Id, AylikPaket, TestVeritabani.Bugun);
            Uyelik uzatma = await s.Uyelik.SatAsync(uye.Id, YillikPaket, TestVeritabani.Bugun);

            Assert.Equal(ilk.BitisTarihi.AddDays(1), uzatma.BaslangicTarihi);
        }

        [Fact]
        public async Task PaketSat_PasifUye_IsKuraliHatasi()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            var s = db.Servisler(baglam);
            Uye uye = await s.Uye.EkleAsync(db.OrnekUye());
            await s.Uye.AktiflikDegistirAsync(uye.Id, false);

            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Uyelik.SatAsync(uye.Id, AylikPaket, TestVeritabani.Bugun));
        }

        [Fact]
        public async Task Odeme_TaksitliAlinir_BorcunUstuneCikilamaz()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            var s = db.Servisler(baglam);
            Uye uye = await s.Uye.EkleAsync(db.OrnekUye());
            Uyelik uyelik = await s.Uyelik.SatAsync(uye.Id, AylikPaket, TestVeritabani.Bugun);

            await s.Uyelik.OdemeAlAsync(uyelik.Id, 700m, OdemeYontemi.Nakit);
            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Uyelik.OdemeAlAsync(uyelik.Id, 600m, OdemeYontemi.Nakit));
            await s.Uyelik.OdemeAlAsync(uyelik.Id, 500m, OdemeYontemi.KrediKarti);

            List<Uyelik> liste = await s.Uyelik.UyeninUyelikleriAsync(uye.Id);
            Assert.Equal(0m, liste.Single().KalanBorc);
            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Uyelik.OdemeAlAsync(uyelik.Id, 1m, OdemeYontemi.Nakit));
        }

        [Fact]
        public async Task Odeme_SifirTutar_DogrulamaHatasi()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            var s = db.Servisler(baglam);
            Uye uye = await s.Uye.EkleAsync(db.OrnekUye());
            Uyelik uyelik = await s.Uyelik.SatAsync(uye.Id, AylikPaket, TestVeritabani.Bugun);

            await Assert.ThrowsAsync<DogrulamaHatasi>(() => s.Uyelik.OdemeAlAsync(uyelik.Id, 0m, OdemeYontemi.Nakit));
        }

        [Fact]
        public async Task Giris_UyeligiOlmayan_GiremezOlan_GirerVeCikar()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            var s = db.Servisler(baglam);
            Uye uye = await s.Uye.EkleAsync(db.OrnekUye());

            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Giris.GirisYapAsync(uye.Id));

            await s.Uyelik.SatAsync(uye.Id, AylikPaket, TestVeritabani.Bugun);
            await s.Giris.GirisYapAsync(uye.Id);
            Assert.True(await s.Giris.IcerideMiAsync(uye.Id));

            // içerideyken ikinci giriş olmaz
            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Giris.GirisYapAsync(uye.Id));

            await s.Giris.CikisYapAsync(uye.Id);
            Assert.False(await s.Giris.IcerideMiAsync(uye.Id));
        }

        [Fact]
        public async Task UyeSil_UyelikGecmisiVarsa_Silinmez()
        {
            using SporSalonuDbContext baglam = db.YeniBaglam();
            var s = db.Servisler(baglam);
            Uye bos = await s.Uye.EkleAsync(db.OrnekUye());
            Uye uyelikli = await s.Uye.EkleAsync(db.OrnekUye());
            await s.Uyelik.SatAsync(uyelikli.Id, AylikPaket, TestVeritabani.Bugun);

            await s.Uye.SilAsync(bos.Id);
            await Assert.ThrowsAsync<KayitBulunamadiHatasi>(() => s.Uye.DetayliGetirAsync(bos.Id));
            await Assert.ThrowsAsync<IsKuraliHatasi>(() => s.Uye.SilAsync(uyelikli.Id));
        }
    }
}
