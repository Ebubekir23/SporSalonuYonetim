using SporSalonu.Business.Dogrulama;
using SporSalonu.Core.Istisnalar;

namespace SporSalonu.Tests
{
    public class DogrulayiciTestleri
    {
        [Theory]
        [InlineData("0532 123 45 67", "05321234567")]
        [InlineData("532-123-4567", "05321234567")]
        [InlineData("+90 (532) 123 45 67", "05321234567")]
        public void Telefon_FarkliYazimlar_AyniBicimeGetirilir(string girdi, string beklenen)
        {
            Assert.Equal(beklenen, Dogrulayici.Telefon(girdi));
        }

        [Theory]
        [InlineData("")]
        [InlineData("0212 123 45 67")]
        [InlineData("0532123")]
        public void Telefon_Gecersiz_HataVerir(string girdi)
        {
            DogrulamaHatasi hata = Assert.Throws<DogrulamaHatasi>(() => Dogrulayici.Telefon(girdi));
            Assert.Equal("Telefon", hata.Alan);
        }

        [Fact]
        public void Eposta_BosIseNull_DoluIseKucukHarf()
        {
            Assert.Null(Dogrulayici.Eposta("  "));
            Assert.Equal("ali@ornek.com", Dogrulayici.Eposta(" Ali@Ornek.com "));
            Assert.Throws<DogrulamaHatasi>(() => Dogrulayici.Eposta("ali@ornek"));
        }

        [Fact]
        public void DogumTarihi_14YasindanKucuk_HataVerir()
        {
            DateOnly bugun = new DateOnly(2026, 12, 3);
            Assert.Throws<DogrulamaHatasi>(() => Dogrulayici.DogumTarihi(new DateOnly(2013, 1, 1), bugun));
            Dogrulayici.DogumTarihi(new DateOnly(2012, 12, 3), bugun); // tam 14 yaş: geçerli
        }

        [Fact]
        public void ZorunluMetin_BoslukluMetin_Kirpilir()
        {
            Assert.Equal("Ali", Dogrulayici.ZorunluMetin("  Ali ", "Ad", 50));
            Assert.Throws<DogrulamaHatasi>(() => Dogrulayici.ZorunluMetin("   ", "Ad", 50));
        }
    }
}
