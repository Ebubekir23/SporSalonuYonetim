using Npgsql;
using SporSalonu.Business.Servisler;
using SporSalonu.Core.Varliklar;
using SporSalonu.Data;
using SporSalonu.Data.Depolar;
using SporSalonu.Data.Yapilandirma;
using Microsoft.EntityFrameworkCore;

namespace SporSalonu.Tests
{
    // Testler asıl veritabanına dokunmaz: aynı sunucuda ayrı bir "sporsalonu_test" veritabanı
    // her test çalıştırmasında silinip migration'larla baştan kurulur.
    public class TestVeritabani
    {
        public static readonly DateTime Simdi = new DateTime(2026, 12, 3, 10, 0, 0);
        public static DateOnly Bugun => DateOnly.FromDateTime(Simdi);

        private readonly string baglanti;
        private int telefonSayaci = 1000000;

        public TestVeritabani()
        {
            NpgsqlConnectionStringBuilder b = new NpgsqlConnectionStringBuilder(AyarOkuyucu.BaglantiDizesi());
            b.Database = b.Database + "_test";
            baglanti = b.ConnectionString;

            using SporSalonuDbContext baglam = YeniBaglam();
            baglam.Database.EnsureDeleted();
            baglam.Database.Migrate();
        }

        public SporSalonuDbContext YeniBaglam()
        {
            return new SporSalonuDbContext(baglanti);
        }

        // Her test kendi üyesini oluşturduğu için telefonlar çakışmasın
        public string YeniTelefon()
        {
            return "0532" + Interlocked.Increment(ref telefonSayaci).ToString("0000000");
        }

        public Uye OrnekUye(string ad = "Ali", string soyad = "Kaya")
        {
            return new Uye
            {
                Ad = ad,
                Soyad = soyad,
                Telefon = YeniTelefon(),
                DogumTarihi = new DateOnly(2000, 5, 10),
                Cinsiyet = Cinsiyet.Erkek
            };
        }

        public (UyeServisi uye, UyelikServisi uyelik, GirisServisi giris) Servisler(SporSalonuDbContext baglam)
        {
            UyeRepository uyeler = new UyeRepository(baglam);
            UyelikRepository uyelikler = new UyelikRepository(baglam);
            Func<DateTime> saat = () => Simdi;

            return (
                new UyeServisi(uyeler, saat),
                new UyelikServisi(uyeler, uyelikler, new Repository<UyelikPaketi>(baglam), new Repository<Odeme>(baglam), saat),
                new GirisServisi(uyeler, new Repository<GirisKaydi>(baglam), saat)
            );
        }
    }

    [CollectionDefinition("Veritabani")]
    public class VeritabaniKoleksiyonu : ICollectionFixture<TestVeritabani>
    {
    }
}
