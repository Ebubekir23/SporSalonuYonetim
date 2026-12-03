using SporSalonu.Core.Arayuzler;
using SporSalonu.Core.Istisnalar;
using SporSalonu.Core.Varliklar;

namespace SporSalonu.Business.Servisler
{
    // İlk ve son ölçüm arasındaki değişim (grafik ve yapay zekâ önerisi için)
    public class OlcumOzeti
    {
        public int OlcumSayisi { get; set; }
        public Olcum? Ilk { get; set; }
        public Olcum? Son { get; set; }
        public decimal? KiloDegisimi { get; set; }
        public decimal? YagDegisimi { get; set; }
        public decimal? GuncelVki { get; set; }
        public string? VkiDurumu { get; set; }
    }

    public class OlcumServisi
    {
        private readonly IRepository<Olcum> olcumler;
        private readonly IUyeRepository uyeler;
        private readonly Func<DateTime> simdi;

        public OlcumServisi(IRepository<Olcum> olcumler, IUyeRepository uyeler, Func<DateTime>? simdi = null)
        {
            this.olcumler = olcumler;
            this.uyeler = uyeler;
            this.simdi = simdi ?? (() => DateTime.Now);
        }

        public async Task<List<Olcum>> UyeninOlcumleriAsync(int uyeId)
        {
            List<Olcum> liste = await olcumler.BulAsync(o => o.UyeId == uyeId);
            return liste.OrderBy(o => o.Tarih).ToList();
        }

        public async Task<Olcum> EkleAsync(Olcum olcum)
        {
            if (!await uyeler.VarMiAsync(u => u.Id == olcum.UyeId))
                throw new KayitBulunamadiHatasi("Üye", olcum.UyeId);

            if (olcum.Tarih > DateOnly.FromDateTime(simdi()))
                throw new DogrulamaHatasi("Tarih", "Ölçüm tarihi bugünden sonra olamaz.");
            if (olcum.KiloKg < 30 || olcum.KiloKg > 300)
                throw new DogrulamaHatasi("Kilo", "Kilo 30 ile 300 kg arasında olmalı.");
            if (olcum.YagOrani.HasValue && (olcum.YagOrani < 3 || olcum.YagOrani > 60))
                throw new DogrulamaHatasi("Yağ oranı", "Yağ oranı %3 ile %60 arasında olmalı.");
            if (olcum.BelCevresiCm.HasValue && (olcum.BelCevresiCm < 40 || olcum.BelCevresiCm > 200))
                throw new DogrulamaHatasi("Bel çevresi", "Bel çevresi 40 ile 200 cm arasında olmalı.");

            int uyeId = olcum.UyeId;
            DateOnly tarih = olcum.Tarih;
            if (await olcumler.VarMiAsync(o => o.UyeId == uyeId && o.Tarih == tarih))
                throw new IsKuraliHatasi("Bu üye için aynı gün zaten bir ölçüm girilmiş.");

            await olcumler.EkleAsync(olcum);
            return olcum;
        }

        public async Task SilAsync(int id)
        {
            Olcum olcum = await olcumler.GetirAsync(id) ?? throw new KayitBulunamadiHatasi("Ölçüm", id);
            await olcumler.SilAsync(olcum);
        }

        public async Task<OlcumOzeti> OzetAsync(int uyeId)
        {
            Uye uye = await uyeler.GetirAsync(uyeId) ?? throw new KayitBulunamadiHatasi("Üye", uyeId);
            List<Olcum> liste = await UyeninOlcumleriAsync(uyeId);

            OlcumOzeti ozet = new OlcumOzeti { OlcumSayisi = liste.Count };
            if (liste.Count == 0)
                return ozet;

            ozet.Ilk = liste.First();
            ozet.Son = liste.Last();
            ozet.KiloDegisimi = ozet.Son.KiloKg - ozet.Ilk.KiloKg;
            if (ozet.Ilk.YagOrani.HasValue && ozet.Son.YagOrani.HasValue)
                ozet.YagDegisimi = ozet.Son.YagOrani - ozet.Ilk.YagOrani;

            ozet.GuncelVki = ozet.Son.VucutKitleIndeksi(uye.BoyCm);
            ozet.VkiDurumu = VkiDurumu(ozet.GuncelVki);
            return ozet;
        }

        // Dünya Sağlık Örgütü sınıflandırması
        public static string? VkiDurumu(decimal? vki)
        {
            if (vki == null) return null;
            if (vki < 18.5m) return "Zayıf";
            if (vki < 25m) return "Normal";
            if (vki < 30m) return "Fazla kilolu";
            return "Obez";
        }
    }
}
