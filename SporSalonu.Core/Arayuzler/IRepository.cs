using System.Linq.Expressions;
using SporSalonu.Core.Varliklar;

namespace SporSalonu.Core.Arayuzler
{
    // Tüm tablolar için ortak veri erişimi (generic). İş katmanı veritabanını bu arayüz üzerinden görür;
    // Entity Framework'e doğrudan bağlı değildir.
    public interface IRepository<T> where T : VarlikTabani
    {
        Task<T?> GetirAsync(int id);
        Task<List<T>> TumunuGetirAsync();
        Task<List<T>> BulAsync(Expression<Func<T, bool>> kosul);
        Task<bool> VarMiAsync(Expression<Func<T, bool>> kosul);
        Task EkleAsync(T varlik);
        Task GuncelleAsync(T varlik);
        Task SilAsync(T varlik);
    }
}
