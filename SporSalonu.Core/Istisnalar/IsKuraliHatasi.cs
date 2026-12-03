namespace SporSalonu.Core.Istisnalar
{
    // Girdiler geçerli ama işlem salonun kurallarına aykırı
    // (ör. üyeliği bitmiş üyenin girişi, borçtan fazla ödeme, aynı telefonla ikinci kayıt).
    public class IsKuraliHatasi : Exception
    {
        public IsKuraliHatasi(string mesaj) : base(mesaj)
        {
        }
    }
}
