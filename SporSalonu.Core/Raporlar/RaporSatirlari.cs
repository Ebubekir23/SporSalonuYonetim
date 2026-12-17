using SporSalonu.Core.Varliklar;

namespace SporSalonu.Core.Raporlar
{
    // Rapor ekranlarındaki tabloların (GridControl) satırları. Sadece veri taşır, veritabanına kaydedilmez.

    public class AylikGelirSatiri
    {
        public int Yil { get; set; }
        public int Ay { get; set; }
        public string AyAdi { get; set; } = "";
        public int OdemeSayisi { get; set; }
        public decimal Nakit { get; set; }
        public decimal KrediKarti { get; set; }
        public decimal Havale { get; set; }

        public decimal Toplam
        {
            get { return Nakit + KrediKarti + Havale; }
        }
    }

    public class BorcluUyeSatiri
    {
        public int UyeId { get; set; }
        public int UyelikId { get; set; }
        public string AdSoyad { get; set; } = "";
        public string Telefon { get; set; } = "";
        public string Paket { get; set; } = "";
        public DateOnly BaslangicTarihi { get; set; }
        public DateOnly BitisTarihi { get; set; }
        public decimal Fiyat { get; set; }
        public decimal Odenen { get; set; }
        public DateTime? SonOdemeTarihi { get; set; }

        public decimal KalanBorc
        {
            get { return Fiyat - Odenen; }
        }
    }

    public class UyelikBitisSatiri
    {
        public int UyeId { get; set; }
        public int UyelikId { get; set; }
        public string AdSoyad { get; set; } = "";
        public string Telefon { get; set; } = "";
        public string Paket { get; set; } = "";
        public DateOnly BitisTarihi { get; set; }

        // Pozitif: kalan gün, negatif: kaç gün önce bitti (rapor oluşturulurken hesaplanır)
        public int KalanGun { get; set; }

        public string Durum
        {
            get
            {
                if (KalanGun < 0)
                    return $"{-KalanGun} gün önce bitti";
                if (KalanGun == 0)
                    return "Bugün bitiyor";
                return $"{KalanGun} gün kaldı";
            }
        }
    }

    public class DersDolulukSatiri
    {
        public int DersId { get; set; }
        public string Ders { get; set; } = "";
        public string Antrenor { get; set; } = "";
        public DayOfWeek Gun { get; set; }
        public string GunAdi { get; set; } = "";
        public TimeOnly BaslangicSaati { get; set; }
        public int Kontenjan { get; set; }
        public int KayitliUye { get; set; }

        public int BosYer
        {
            get { return Math.Max(0, Kontenjan - KayitliUye); }
        }

        public decimal DolulukYuzdesi
        {
            get { return Kontenjan == 0 ? 0 : Math.Round(100m * KayitliUye / Kontenjan, 1); }
        }
    }

    public class SaatlikYogunlukSatiri
    {
        public int Saat { get; set; }
        public string SaatAraligi { get; set; } = "";
        public int GirisSayisi { get; set; }
        public decimal GunlukOrtalama { get; set; }
    }

    // Ana ekrandaki özet kutuları
    public class GenelOzet
    {
        public int ToplamUye { get; set; }
        public int AktifUyelikliUye { get; set; }
        public decimal BuAyGelir { get; set; }
        public decimal GecenAyGelir { get; set; }
        public decimal ToplamAlacak { get; set; }
        public int BorcluUyeSayisi { get; set; }
        public int BugunGiris { get; set; }
        public int SuAnSalonda { get; set; }
        public int BuHaftaBitecekUyelik { get; set; }
    }

    // Veritabanından gelen ham satırlar (servis bunları rapor satırlarına çevirir)
    public record OdemeKaydi(DateTime Tarih, decimal Tutar, OdemeYontemi Yontem);

    public record SonUyelikKaydi(int UyeId, int UyelikId, string Ad, string Soyad, string Telefon, string Paket, DateOnly BitisTarihi);
}
