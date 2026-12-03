using SporSalonu.Business.Dogrulama;
using SporSalonu.Core.Arayuzler;
using SporSalonu.Core.Istisnalar;
using SporSalonu.Core.Varliklar;

namespace SporSalonu.Business.Servisler
{
    public class AntrenorServisi
    {
        private readonly IRepository<Antrenor> antrenorler;
        private readonly IRepository<GrupDersi> dersler;
        private readonly Func<DateTime> simdi;

        public AntrenorServisi(IRepository<Antrenor> antrenorler, IRepository<GrupDersi> dersler, Func<DateTime>? simdi = null)
        {
            this.antrenorler = antrenorler;
            this.dersler = dersler;
            this.simdi = simdi ?? (() => DateTime.Now);
        }

        public Task<List<Antrenor>> TumunuGetirAsync()
        {
            return antrenorler.TumunuGetirAsync();
        }

        public Task<List<Antrenor>> AktifleriGetirAsync()
        {
            return antrenorler.BulAsync(a => a.Aktif);
        }

        public async Task<Antrenor> EkleAsync(Antrenor antrenor)
        {
            await DogrulaVeDuzenleAsync(antrenor);
            await antrenorler.EkleAsync(antrenor);
            return antrenor;
        }

        public async Task GuncelleAsync(Antrenor antrenor)
        {
            if (!await antrenorler.VarMiAsync(a => a.Id == antrenor.Id))
                throw new KayitBulunamadiHatasi("Antrenör", antrenor.Id);

            await DogrulaVeDuzenleAsync(antrenor);
            await antrenorler.GuncelleAsync(antrenor);
        }

        // Dersi olan antrenör silinemez; önce dersleri başka antrenöre verilmeli
        public async Task SilAsync(int id)
        {
            Antrenor antrenor = await antrenorler.GetirAsync(id) ?? throw new KayitBulunamadiHatasi("Antrenör", id);
            if (await dersler.VarMiAsync(d => d.AntrenorId == id))
                throw new IsKuraliHatasi($"{antrenor.AdSoyad} adına kayıtlı grup dersleri var. Önce dersleri başka antrenöre verin.");
            await antrenorler.SilAsync(antrenor);
        }

        public async Task AktiflikDegistirAsync(int id, bool aktif)
        {
            Antrenor antrenor = await antrenorler.GetirAsync(id) ?? throw new KayitBulunamadiHatasi("Antrenör", id);
            if (!aktif && await dersler.VarMiAsync(d => d.AntrenorId == id))
                throw new IsKuraliHatasi($"{antrenor.AdSoyad} adına kayıtlı grup dersleri var, pasif yapılamaz.");
            antrenor.Aktif = aktif;
            await antrenorler.GuncelleAsync(antrenor);
        }

        private async Task DogrulaVeDuzenleAsync(Antrenor antrenor)
        {
            antrenor.Ad = Dogrulayici.ZorunluMetin(antrenor.Ad, "Ad", 50);
            antrenor.Soyad = Dogrulayici.ZorunluMetin(antrenor.Soyad, "Soyad", 50);
            antrenor.Uzmanlik = Dogrulayici.ZorunluMetin(antrenor.Uzmanlik, "Uzmanlık", 100);
            antrenor.Telefon = Dogrulayici.Telefon(antrenor.Telefon);
            antrenor.Eposta = Dogrulayici.Eposta(antrenor.Eposta);

            if (antrenor.IseBaslamaTarihi > DateOnly.FromDateTime(simdi()))
                throw new DogrulamaHatasi("İşe başlama tarihi", "İşe başlama tarihi bugünden sonra olamaz.");

            string telefon = antrenor.Telefon;
            if (await antrenorler.VarMiAsync(a => a.Telefon == telefon && a.Id != antrenor.Id))
                throw new IsKuraliHatasi($"{telefon} numarasıyla kayıtlı başka bir antrenör var.");
        }
    }
}
