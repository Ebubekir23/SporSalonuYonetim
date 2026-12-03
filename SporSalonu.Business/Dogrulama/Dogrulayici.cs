using System.Text.RegularExpressions;
using SporSalonu.Core.Istisnalar;

namespace SporSalonu.Business.Dogrulama
{
    // Formlardan gelen değerleri kontrol eder; geçersizse DogrulamaHatasi fırlatır
    public static class Dogrulayici
    {
        private static readonly Regex EpostaDeseni = new Regex(@"^[\w\.\-]+@[\w\-]+(\.[\w\-]+)+$");

        public static string ZorunluMetin(string? deger, string alan, int maksUzunluk)
        {
            string temiz = (deger ?? "").Trim();
            if (temiz.Length == 0)
                throw new DogrulamaHatasi(alan, $"{alan} boş bırakılamaz.");
            if (temiz.Length > maksUzunluk)
                throw new DogrulamaHatasi(alan, $"{alan} en fazla {maksUzunluk} karakter olabilir.");
            return temiz;
        }

        // Boşluk, tire, parantez temizlenir; +90 / 90 / 0 ile başlayan cep numarası 05XXXXXXXXX biçimine getirilir
        public static string Telefon(string? deger)
        {
            string rakamlar = Regex.Replace(deger ?? "", @"[^\d]", "");
            if (rakamlar.StartsWith("90") && rakamlar.Length == 12)
                rakamlar = rakamlar.Substring(2);
            if (rakamlar.Length == 10 && rakamlar.StartsWith("5"))
                rakamlar = "0" + rakamlar;

            if (!Regex.IsMatch(rakamlar, @"^05\d{9}$"))
                throw new DogrulamaHatasi("Telefon", "Telefon 05XX XXX XX XX biçiminde bir cep numarası olmalı.");
            return rakamlar;
        }

        // E-posta isteğe bağlıdır; boşsa null döner
        public static string? Eposta(string? deger)
        {
            string temiz = (deger ?? "").Trim();
            if (temiz.Length == 0)
                return null;
            if (temiz.Length > 100 || !EpostaDeseni.IsMatch(temiz))
                throw new DogrulamaHatasi("E-posta", "E-posta adresi geçerli değil.");
            return temiz.ToLowerInvariant();
        }

        public static void DogumTarihi(DateOnly tarih, DateOnly bugun)
        {
            int yas = bugun.Year - tarih.Year - (bugun < tarih.AddYears(bugun.Year - tarih.Year) ? 1 : 0);
            if (tarih > bugun)
                throw new DogrulamaHatasi("Doğum tarihi", "Doğum tarihi bugünden sonra olamaz.");
            if (yas < 14)
                throw new DogrulamaHatasi("Doğum tarihi", "Salona 14 yaşından küçükler üye olamaz.");
            if (yas > 100)
                throw new DogrulamaHatasi("Doğum tarihi", "Doğum tarihi geçerli görünmüyor.");
        }

        public static void Pozitif(decimal deger, string alan)
        {
            if (deger <= 0)
                throw new DogrulamaHatasi(alan, $"{alan} sıfırdan büyük olmalı.");
        }
    }
}
