using System.Globalization;
using System.Text;
using SporSalonu.Business.Servisler;
using SporSalonu.Core.Arayuzler;
using SporSalonu.Core.Istisnalar;
using SporSalonu.Core.Varliklar;

namespace SporSalonu.Business.YapayZeka
{
    public enum DeneyimSeviyesi
    {
        Baslangic,
        Orta,
        Ileri
    }

    // Arayüzdeki "Program oluştur" formundan gelen seçimler
    public class ProgramIstegi
    {
        public int UyeId { get; set; }
        public AntrenmanHedefi Hedef { get; set; }
        public int HaftalikGun { get; set; } = 3;
        public int SeansDakika { get; set; } = 60;
        public DeneyimSeviyesi Seviye { get; set; }
        public string? EkNot { get; set; } // ör. "dizlerinde ağrı var", "evde dambıl var"
    }

    // Üyenin bilgilerinden ve ölçüm geçmişinden kişisel antrenman programı üretir.
    // Gizlilik: yapay zekâya ad, soyad, telefon, e-posta gönderilmez; yalnızca yaş, cinsiyet ve ölçümler gider.
    public class AntrenmanProgramiServisi
    {
        public const int MaksimumIcerik = 8000; // veritabanındaki sütun uzunluğu
        private const int MaksimumEkNot = 300;

        private const string SistemTalimati =
            "Sen deneyimli bir spor salonu antrenörüsün. Üyeye Türkçe, kişisel ve güvenli bir haftalık antrenman programı hazırlarsın. " +
            "Kurallar: Yalnızca düz metin yaz (Markdown, tablo, ** veya # kullanma). " +
            "Her antrenman günü için başlık yaz (ör. \"1. Gün - Üst Vücut\"), ardından ısınmayı, egzersizleri " +
            "\"- Egzersiz adı: set x tekrar, dinlenme süresi\" biçiminde ve soğumayı yaz. " +
            "Programın sonuna kısa beslenme ve ilerleme önerileri ekle. Üyenin belirttiği sağlık sorunlarını dikkate al, " +
            "riskli hareketlerin yerine güvenli alternatif ver. Teşhis koyma veya ilaç önerme. " +
            "Son satırda ağrı veya rahatsızlık hissedilirse egzersizi bırakıp doktora danışması gerektiğini hatırlat. " +
            "Toplam uzunluk 3500 karakteri geçmesin.";

        private readonly IUyeRepository uyeler;
        private readonly IRepository<AntrenmanProgrami> programlar;
        private readonly OlcumServisi olcumServisi;
        private readonly IYapayZekaIstemcisi yapayZeka;
        private readonly Func<DateTime> simdi;

        public AntrenmanProgramiServisi(IUyeRepository uyeler, IRepository<AntrenmanProgrami> programlar, OlcumServisi olcumServisi,
            IYapayZekaIstemcisi yapayZeka, Func<DateTime>? simdi = null)
        {
            this.uyeler = uyeler;
            this.programlar = programlar;
            this.olcumServisi = olcumServisi;
            this.yapayZeka = yapayZeka;
            this.simdi = simdi ?? (() => DateTime.Now);
        }

        public string YapayZekaAdi
        {
            get { return yapayZeka.Ad; }
        }

        // Programı üretir ama kaydetmez; görevli metni okuyup düzenledikten sonra KaydetAsync çağrılır
        public async Task<string> OnerAsync(ProgramIstegi istek, CancellationToken iptal = default)
        {
            if (istek.HaftalikGun < 1 || istek.HaftalikGun > 7)
                throw new DogrulamaHatasi("Haftalık gün", "Haftada 1 ile 7 gün arasında antrenman seçilmeli.");
            if (istek.SeansDakika < 20 || istek.SeansDakika > 180)
                throw new DogrulamaHatasi("Seans süresi", "Seans süresi 20 ile 180 dakika arasında olmalı.");

            Uye uye = await uyeler.GetirAsync(istek.UyeId) ?? throw new KayitBulunamadiHatasi("Üye", istek.UyeId);
            OlcumOzeti ozet = await olcumServisi.OzetAsync(istek.UyeId);

            string istem = IstemOlustur(uye, ozet, istek, DateOnly.FromDateTime(simdi()));
            string metin = await yapayZeka.MetinUretAsync(SistemTalimati, istem, iptal);
            return Temizle(metin);
        }

        public async Task<AntrenmanProgrami> KaydetAsync(int uyeId, AntrenmanHedefi hedef, string icerik, bool yapayZekaIle)
        {
            if (!await uyeler.VarMiAsync(u => u.Id == uyeId))
                throw new KayitBulunamadiHatasi("Üye", uyeId);

            string temiz = (icerik ?? "").Trim();
            if (temiz.Length == 0)
                throw new DogrulamaHatasi("Program", "Program içeriği boş olamaz.");
            if (temiz.Length > MaksimumIcerik)
                throw new DogrulamaHatasi("Program", $"Program en fazla {MaksimumIcerik} karakter olabilir.");

            AntrenmanProgrami program = new AntrenmanProgrami
            {
                UyeId = uyeId,
                Hedef = hedef,
                Icerik = temiz,
                YapayZekaIleOlusturuldu = yapayZekaIle,
                OlusturmaTarihi = simdi()
            };
            await programlar.EkleAsync(program);
            return program;
        }

        public async Task<List<AntrenmanProgrami>> UyeninProgramlariAsync(int uyeId)
        {
            List<AntrenmanProgrami> liste = await programlar.BulAsync(p => p.UyeId == uyeId);
            return liste.OrderByDescending(p => p.OlusturmaTarihi).ToList();
        }

        public async Task SilAsync(int id)
        {
            AntrenmanProgrami program = await programlar.GetirAsync(id) ?? throw new KayitBulunamadiHatasi("Antrenman programı", id);
            await programlar.SilAsync(program);
        }

        // Yapay zekâya giden metin. Kimlik bilgisi içermez.
        public static string IstemOlustur(Uye uye, OlcumOzeti ozet, ProgramIstegi istek, DateOnly bugun)
        {
            CultureInfo tr = CultureInfo.GetCultureInfo("tr-TR");
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Aşağıdaki üye için haftalık antrenman programı hazırla.");
            sb.AppendLine();
            sb.AppendLine($"Yaş: {uye.Yas(bugun)}");
            sb.AppendLine($"Cinsiyet: {CinsiyetMetni(uye.Cinsiyet)}");
            if (uye.BoyCm.HasValue)
                sb.AppendLine($"Boy: {uye.BoyCm} cm");

            if (ozet.Son != null)
            {
                sb.AppendLine($"Güncel kilo: {ozet.Son.KiloKg.ToString("0.#", tr)} kg");
                if (ozet.GuncelVki.HasValue)
                    sb.AppendLine($"Vücut kitle indeksi: {ozet.GuncelVki.Value.ToString("0.0", tr)} ({ozet.VkiDurumu})");
                if (ozet.Son.YagOrani.HasValue)
                    sb.AppendLine($"Yağ oranı: %{ozet.Son.YagOrani.Value.ToString("0.#", tr)}");
                if (ozet.Son.BelCevresiCm.HasValue)
                    sb.AppendLine($"Bel çevresi: {ozet.Son.BelCevresiCm.Value.ToString("0.#", tr)} cm");
                if (ozet.OlcumSayisi > 1 && ozet.KiloDegisimi.HasValue)
                    sb.AppendLine($"İlk ölçümden bu yana kilo değişimi: {ozet.KiloDegisimi.Value.ToString("+0.#;-0.#;0", tr)} kg ({ozet.OlcumSayisi} ölçüm)");
            }
            else
            {
                sb.AppendLine("Ölçüm bilgisi yok.");
            }

            sb.AppendLine();
            sb.AppendLine($"Hedef: {HedefMetni(istek.Hedef)}");
            sb.AppendLine($"Deneyim seviyesi: {SeviyeMetni(istek.Seviye)}");
            sb.AppendLine($"Haftada {istek.HaftalikGun} gün, her seans yaklaşık {istek.SeansDakika} dakika");

            string not = (istek.EkNot ?? "").Trim();
            if (not.Length > 0)
            {
                if (not.Length > MaksimumEkNot)
                    not = not.Substring(0, MaksimumEkNot);
                sb.AppendLine($"Antrenörün notu: {not}");
            }
            return sb.ToString();
        }

        // Model kurala rağmen Markdown işaretleri koyarsa temizlenir, sütun sınırı aşılmaz
        private static string Temizle(string metin)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string satir in metin.Replace("\r\n", "\n").Split('\n'))
            {
                string s = satir.Replace("**", "").Replace("__", "").TrimEnd();
                string bosluksuz = s.TrimStart();
                if (bosluksuz.StartsWith('#'))
                    s = bosluksuz.TrimStart('#').TrimStart();      // "## 1. Gün" -> "1. Gün"
                else if (bosluksuz.StartsWith("* "))
                    s = s.Substring(0, s.Length - bosluksuz.Length) + "- " + bosluksuz.Substring(2); // "* madde" -> "- madde"
                sb.AppendLine(s);
            }
            string sonuc = sb.ToString().Trim();
            return sonuc.Length > MaksimumIcerik ? sonuc.Substring(0, MaksimumIcerik) : sonuc;
        }

        public static string HedefMetni(AntrenmanHedefi hedef)
        {
            return hedef switch
            {
                AntrenmanHedefi.KiloVerme => "Kilo verme",
                AntrenmanHedefi.KasKazanma => "Kas kazanma",
                AntrenmanHedefi.Dayaniklilik => "Dayanıklılık",
                _ => "Genel sağlık ve form"
            };
        }

        public static string SeviyeMetni(DeneyimSeviyesi seviye)
        {
            return seviye switch
            {
                DeneyimSeviyesi.Baslangic => "Başlangıç (düzenli spor geçmişi yok)",
                DeneyimSeviyesi.Orta => "Orta (6 aydan fazla düzenli antrenman)",
                _ => "İleri (yıllardır düzenli antrenman)"
            };
        }

        private static string CinsiyetMetni(Cinsiyet cinsiyet)
        {
            return cinsiyet switch
            {
                Cinsiyet.Kadin => "Kadın",
                Cinsiyet.Erkek => "Erkek",
                _ => "Belirtilmedi"
            };
        }
    }
}
