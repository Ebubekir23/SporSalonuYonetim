namespace SporSalonu.Core.Arayuzler
{
    // Metin üreten bir dil modeli. Şu an Gemini kullanılıyor; testlerde sahte istemci verilebiliyor.
    public interface IYapayZekaIstemcisi
    {
        string Ad { get; }

        // sistemTalimati: modelin rolü ve kuralları, istem: kullanıcının isteği
        Task<string> MetinUretAsync(string sistemTalimati, string istem, CancellationToken iptal = default);
    }
}
