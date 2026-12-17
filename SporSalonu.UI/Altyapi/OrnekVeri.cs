using SporSalonu.Core.Istisnalar;
using SporSalonu.Core.Varliklar;

namespace SporSalonu.UI.Altyapi
{
    // Boş veritabanını demo için gerçekçi verilerle doldurur: üyeler, geçmiş üyelikler ve ödemeler,
    // antrenörler, grup dersleri, son 30 günün girişleri ve ölçümler.
    // Veriler doğrudan tabloya yazılmaz; programın kendi servisleri kullanılır, yani tüm iş kuralları burada da geçerlidir.
    // Servislerin "şimdi" bilgisi değiştirilerek kayıtlar geçmiş tarihlerde yapılmış gibi oluşturulur.
    public class OrnekVeri
    {
        private static readonly string[] KadinAdlari = { "Ayşe", "Elif", "Zeynep", "Merve", "Esra", "Büşra", "Selin", "Deniz", "Ece", "Gizem", "Sena", "İrem", "Derya", "Melis", "Nazlı", "Ceren", "Hande", "Pınar" };
        private static readonly string[] ErkekAdlari = { "Mehmet", "Ahmet", "Mustafa", "Emre", "Burak", "Can", "Kerem", "Murat", "Oğuz", "Serkan", "Tolga", "Yusuf", "Onur", "Barış", "Furkan", "Kaan", "Umut", "Arda" };
        private static readonly string[] Soyadlari = { "Yılmaz", "Kaya", "Demir", "Şahin", "Çelik", "Yıldız", "Aydın", "Öztürk", "Arslan", "Doğan", "Kılıç", "Aslan", "Koç", "Kurt", "Özdemir", "Polat", "Erdoğan", "Güneş", "Aksoy", "Tekin" };

        private readonly Random rastgele = new Random(2026); // her seferinde aynı veri üretilsin
        private readonly DateTime simdi;
        private DateTime saat;
        private int telefonSayaci = 1000;

        // Üyenin üyelik dönemleri (girişleri yalnızca geçerli üyelik günlerinde üretmek için)
        private readonly Dictionary<int, List<(DateOnly Bas, DateOnly Bit)>> donemler = new();

        public OrnekVeri(DateTime simdi)
        {
            this.simdi = simdi;
            saat = simdi;
        }

        private DateOnly Bugun => DateOnly.FromDateTime(simdi);

        public async Task<string> OlusturAsync(IProgress<string>? ilerleme = null)
        {
            using Oturum oturum = new Oturum(() => saat);

            if ((await oturum.Uyeler.TumunuGetirAsync()).Count > 0)
                throw new IsKuraliHatasi("Veritabanında zaten üye var. Örnek veri yalnızca boş veritabanına yüklenebilir.");

            ilerleme?.Report("Antrenörler ve dersler...");
            List<Antrenor> antrenorler = await AntrenorleriEkleAsync(oturum);
            List<GrupDersi> dersler = await DersleriEkleAsync(oturum, antrenorler);

            ilerleme?.Report("Üyeler, üyelikler ve ödemeler...");
            List<Uye> uyeler = new List<Uye>();
            for (int i = 0; i < 48; i++)
                uyeler.Add(await UyeVeUyelikleriEkleAsync(oturum, i));

            ilerleme?.Report("Girişler...");
            int girisSayisi = await GirisleriEkleAsync(oturum, uyeler);

            ilerleme?.Report("Ders kayıtları ve ölçümler...");
            int dersKaydi = await DersKayitlariniEkleAsync(oturum, uyeler, dersler);
            int olcumSayisi = await OlcumleriEkleAsync(oturum, uyeler);

            return $"{uyeler.Count} üye, {antrenorler.Count} antrenör, {dersler.Count} grup dersi, {dersKaydi} ders kaydı, " +
                   $"{girisSayisi} giriş ve {olcumSayisi} ölçüm eklendi.";
        }

        private string Telefon()
        {
            return "0532" + (8000000 + telefonSayaci++).ToString();
        }

        private T Sec<T>(IReadOnlyList<T> liste)
        {
            return liste[rastgele.Next(liste.Count)];
        }

        private async Task<List<Antrenor>> AntrenorleriEkleAsync(Oturum oturum)
        {
            saat = simdi;
            (string ad, string soyad, string uzmanlik)[] bilgiler =
            {
                ("Selin", "Aksoy", "Pilates ve esneklik"),
                ("Kerem", "Polat", "Fitness ve vücut geliştirme"),
                ("Derya", "Güneş", "Yoga"),
                ("Tolga", "Kurt", "Spinning ve kardiyo")
            };

            List<Antrenor> liste = new List<Antrenor>();
            foreach (var (ad, soyad, uzmanlik) in bilgiler)
            {
                liste.Add(await oturum.Antrenorler.EkleAsync(new Antrenor
                {
                    Ad = ad,
                    Soyad = soyad,
                    Uzmanlik = uzmanlik,
                    Telefon = Telefon(),
                    IseBaslamaTarihi = new DateOnly(2024, rastgele.Next(1, 13), 1)
                }));
            }
            return liste;
        }

        private async Task<List<GrupDersi>> DersleriEkleAsync(Oturum oturum, List<Antrenor> a)
        {
            (string ad, int antrenor, DayOfWeek gun, int saat, int dakika, int kontenjan)[] bilgiler =
            {
                ("Pilates", 0, DayOfWeek.Monday, 19, 50, 12),
                ("Pilates", 0, DayOfWeek.Thursday, 19, 50, 12),
                ("Fonksiyonel Antrenman", 1, DayOfWeek.Tuesday, 18, 60, 15),
                ("Vücut Geliştirme Temel", 1, DayOfWeek.Saturday, 11, 60, 10),
                ("Yoga", 2, DayOfWeek.Wednesday, 9, 60, 14),
                ("Yoga", 2, DayOfWeek.Sunday, 10, 75, 14),
                ("Spinning", 3, DayOfWeek.Monday, 7, 45, 8),
                ("Spinning", 3, DayOfWeek.Friday, 20, 45, 8)
            };

            List<GrupDersi> liste = new List<GrupDersi>();
            foreach (var b in bilgiler)
            {
                liste.Add(await oturum.Dersler.EkleAsync(new GrupDersi
                {
                    Ad = b.ad,
                    AntrenorId = a[b.antrenor].Id,
                    Gun = b.gun,
                    BaslangicSaati = new TimeOnly(b.saat, 0),
                    SureDakika = b.dakika,
                    Kontenjan = b.kontenjan
                }));
            }
            return liste;
        }

        private async Task<Uye> UyeVeUyelikleriEkleAsync(Oturum oturum, int sira)
        {
            bool kadin = sira % 2 == 0;
            int yas = rastgele.Next(17, 56);
            DateOnly kayitGunu = new DateOnly(simdi.Year, 1, 2).AddDays(rastgele.Next(0, Bugun.DayOfYear - 3));
            saat = kayitGunu.ToDateTime(new TimeOnly(rastgele.Next(9, 21), rastgele.Next(0, 60)));

            Uye uye = await oturum.Uyeler.EkleAsync(new Uye
            {
                Ad = kadin ? Sec(KadinAdlari) : Sec(ErkekAdlari),
                Soyad = Sec(Soyadlari),
                Telefon = Telefon(),
                DogumTarihi = new DateOnly(simdi.Year - yas, rastgele.Next(1, 13), rastgele.Next(1, 29)),
                Cinsiyet = kadin ? Cinsiyet.Kadin : Cinsiyet.Erkek,
                BoyCm = kadin ? rastgele.Next(155, 178) : rastgele.Next(168, 192)
            });
            if (rastgele.NextDouble() < 0.4)
            {
                uye.Eposta = $"{Ascii(uye.Ad)}.{Ascii(uye.Soyad)}{sira}@ornek.com";
                await oturum.Uyeler.GuncelleAsync(uye);
            }

            List<(DateOnly, DateOnly)> uyeDonemleri = new List<(DateOnly, DateOnly)>();
            donemler[uye.Id] = uyeDonemleri;

            DateOnly baslangic = kayitGunu;
            while (baslangic <= Bugun)
            {
                saat = baslangic.ToDateTime(new TimeOnly(rastgele.Next(9, 21), rastgele.Next(0, 60)));
                Uyelik uyelik = await oturum.Uyelikler.SatAsync(uye.Id, PaketSec(yas), baslangic);
                uyeDonemleri.Add((uyelik.BaslangicTarihi, uyelik.BitisTarihi));
                await OdemeleriAlAsync(oturum, uyelik);

                baslangic = uyelik.BitisTarihi.AddDays(1);
                if (rastgele.NextDouble() < 0.18)
                    break; // üye yenilemedi
            }

            // Bazı üyeler bir süre sonra pasif yapılmış
            if (rastgele.NextDouble() < 0.06)
                await oturum.Uyeler.AktiflikDegistirAsync(uye.Id, false);
            return uye;
        }

        private int PaketSec(int yas)
        {
            double r = rastgele.NextDouble();
            if (yas <= 24 && r < 0.45) return 5; // Öğrenci aylık
            if (r < 0.62) return 1;              // Aylık
            if (r < 0.80) return 2;              // 3 aylık
            if (r < 0.90) return 3;              // 6 aylık
            return 4;                            // Yıllık
        }

        private async Task OdemeleriAlAsync(Oturum oturum, Uyelik uyelik)
        {
            OdemeYontemi yontem = (OdemeYontemi)rastgele.Next(0, 3);
            double r = rastgele.NextDouble();

            if (r < 0.72)
            {
                await oturum.Uyelikler.OdemeAlAsync(uyelik.Id, uyelik.Fiyat, yontem);
                return;
            }

            // Taksit: yarısı şimdi, kalanı 20 gün sonra (o gün henüz gelmediyse borç kalır)
            decimal ilk = Math.Round(uyelik.Fiyat / 2, 0);
            await oturum.Uyelikler.OdemeAlAsync(uyelik.Id, ilk, yontem, "1. taksit");

            DateTime ikinciTarih = saat.AddDays(20);
            if (r < 0.9 && ikinciTarih <= simdi)
            {
                saat = ikinciTarih;
                await oturum.Uyelikler.OdemeAlAsync(uyelik.Id, uyelik.Fiyat - ilk, (OdemeYontemi)rastgele.Next(0, 3), "2. taksit");
            }
        }

        private async Task<int> GirisleriEkleAsync(Oturum oturum, List<Uye> uyeler)
        {
            // Spor salonunun yoğun saatleri: sabah erken ve iş çıkışı
            int[] saatler = { 7, 7, 8, 8, 9, 10, 11, 12, 13, 14, 15, 16, 17, 17, 18, 18, 18, 19, 19, 19, 20, 20, 21 };
            int sayi = 0;

            for (int gunFarki = 29; gunFarki >= 0; gunFarki--)
            {
                DateOnly gun = Bugun.AddDays(-gunFarki);
                foreach (Uye uye in uyeler.Where(u => u.Aktif))
                {
                    if (!donemler[uye.Id].Any(d => gun >= d.Bas && gun <= d.Bit) || rastgele.NextDouble() > 0.33)
                        continue;

                    DateTime giris = gun.ToDateTime(new TimeOnly(Sec(saatler), rastgele.Next(0, 60)));
                    if (giris > simdi)
                        continue;

                    saat = giris;
                    await oturum.Girisler.GirisYapAsync(uye.Id);
                    sayi++;

                    DateTime cikis = giris.AddMinutes(rastgele.Next(50, 130));
                    if (cikis <= simdi)
                    {
                        saat = cikis;
                        await oturum.Girisler.CikisYapAsync(uye.Id);
                    }
                }
            }
            return sayi;
        }

        private async Task<int> DersKayitlariniEkleAsync(Oturum oturum, List<Uye> uyeler, List<GrupDersi> dersler)
        {
            saat = simdi;
            int sayi = 0;
            foreach (Uye uye in uyeler.Where(u => u.Aktif && donemler[u.Id].Any(d => Bugun >= d.Bas && Bugun <= d.Bit)))
            {
                int kac = rastgele.NextDouble() < 0.55 ? rastgele.Next(1, 3) : 0;
                for (int i = 0; i < kac; i++)
                {
                    try
                    {
                        await oturum.Dersler.KayitOlAsync(uye.Id, Sec(dersler).Id);
                        sayi++;
                    }
                    catch (IsKuraliHatasi)
                    {
                        // ders dolu, zaten kayıtlı veya saat çakışıyor: bu kaydı atla
                    }
                }
            }
            return sayi;
        }

        private async Task<int> OlcumleriEkleAsync(Oturum oturum, List<Uye> uyeler)
        {
            int sayi = 0;
            foreach (Uye uye in uyeler)
            {
                DateOnly ilk = donemler[uye.Id][0].Bas;
                if (Bugun.DayNumber - ilk.DayNumber < 45 || rastgele.NextDouble() < 0.4)
                    continue;

                decimal boyM = (uye.BoyCm ?? 170) / 100m;
                decimal kilo = Math.Round(boyM * boyM * (decimal)(21 + rastgele.NextDouble() * 9), 1);
                decimal yag = uye.Cinsiyet == Cinsiyet.Kadin ? 24 + rastgele.Next(0, 10) : 16 + rastgele.Next(0, 10);
                decimal bel = Math.Round(kilo * 0.9m + 10, 0);
                decimal egilim = (decimal)(rastgele.NextDouble() * 1.6 - 1.1); // çoğu üye kilo veriyor

                for (DateOnly tarih = ilk.AddDays(3); tarih <= Bugun; tarih = tarih.AddDays(30))
                {
                    saat = tarih.ToDateTime(new TimeOnly(18, 0));
                    await oturum.Olcumler.EkleAsync(new Olcum
                    {
                        UyeId = uye.Id,
                        Tarih = tarih,
                        KiloKg = kilo,
                        YagOrani = Math.Clamp(yag, 8, 45),
                        BelCevresiCm = bel
                    });
                    sayi++;

                    kilo = Math.Round(kilo + egilim + (decimal)(rastgele.NextDouble() - 0.5), 1);
                    yag = Math.Round(yag + egilim * 0.5m + (decimal)(rastgele.NextDouble() * 0.6 - 0.3), 1);
                    bel = Math.Round(bel + egilim * 0.8m, 0);
                }
            }
            return sayi;
        }

        private static string Ascii(string metin)
        {
            return metin.ToLower(new System.Globalization.CultureInfo("tr-TR"))
                .Replace('ç', 'c').Replace('ğ', 'g').Replace('ı', 'i').Replace('ö', 'o').Replace('ş', 's').Replace('ü', 'u');
        }
    }
}
