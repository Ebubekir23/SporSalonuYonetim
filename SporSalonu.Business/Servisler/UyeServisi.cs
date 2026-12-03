using SporSalonu.Business.Dogrulama;
using SporSalonu.Core.Arayuzler;
using SporSalonu.Core.Istisnalar;
using SporSalonu.Core.Varliklar;

namespace SporSalonu.Business.Servisler
{
    public class UyeServisi
    {
        private readonly IUyeRepository uyeler;
        private readonly Func<DateTime> simdi; // testlerde sabit tarih verilebilsin diye

        public UyeServisi(IUyeRepository uyeler, Func<DateTime>? simdi = null)
        {
            this.uyeler = uyeler;
            this.simdi = simdi ?? (() => DateTime.Now);
        }

        public Task<List<Uye>> TumunuGetirAsync()
        {
            return uyeler.TumunuGetirAsync();
        }

        public Task<List<Uye>> AraAsync(string metin)
        {
            return string.IsNullOrWhiteSpace(metin) ? uyeler.TumunuGetirAsync() : uyeler.AraAsync(metin);
        }

        public async Task<Uye> DetayliGetirAsync(int id)
        {
            return await uyeler.DetayliGetirAsync(id) ?? throw new KayitBulunamadiHatasi("Üye", id);
        }

        public async Task<Uye> EkleAsync(Uye uye)
        {
            await DogrulaVeDuzenleAsync(uye);
            uye.KayitTarihi = DateOnly.FromDateTime(simdi());
            await uyeler.EkleAsync(uye);
            return uye;
        }

        public async Task GuncelleAsync(Uye uye)
        {
            if (!await uyeler.VarMiAsync(u => u.Id == uye.Id))
                throw new KayitBulunamadiHatasi("Üye", uye.Id);

            await DogrulaVeDuzenleAsync(uye);
            await uyeler.GuncelleAsync(uye);
        }

        // Üyelik veya ödeme geçmişi olan üye silinmez; pasif yapılması önerilir
        public async Task SilAsync(int id)
        {
            Uye uye = await DetayliGetirAsync(id);
            if (uye.Uyelikler.Count > 0)
                throw new IsKuraliHatasi("Bu üyenin üyelik ve ödeme geçmişi var, silinemez. Bunun yerine üyeyi pasif yapın.");
            await uyeler.SilAsync(uye);
        }

        public async Task AktiflikDegistirAsync(int id, bool aktif)
        {
            Uye uye = await uyeler.GetirAsync(id) ?? throw new KayitBulunamadiHatasi("Üye", id);
            uye.Aktif = aktif;
            await uyeler.GuncelleAsync(uye);
        }

        private async Task DogrulaVeDuzenleAsync(Uye uye)
        {
            uye.Ad = Dogrulayici.ZorunluMetin(uye.Ad, "Ad", 50);
            uye.Soyad = Dogrulayici.ZorunluMetin(uye.Soyad, "Soyad", 50);
            uye.Telefon = Dogrulayici.Telefon(uye.Telefon);
            uye.Eposta = Dogrulayici.Eposta(uye.Eposta);
            Dogrulayici.DogumTarihi(uye.DogumTarihi, DateOnly.FromDateTime(simdi()));

            if (uye.BoyCm.HasValue && (uye.BoyCm < 100 || uye.BoyCm > 250))
                throw new DogrulamaHatasi("Boy", "Boy 100 ile 250 cm arasında olmalı.");

            string telefon = uye.Telefon;
            if (await uyeler.VarMiAsync(u => u.Telefon == telefon && u.Id != uye.Id))
                throw new IsKuraliHatasi($"{telefon} numarasıyla kayıtlı başka bir üye var.");
        }
    }
}
