using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using SporSalonu.Core.Arayuzler;
using SporSalonu.Core.Varliklar;

namespace SporSalonu.Data.Depolar
{
    // IRepository<T>'nin Entity Framework ile genel uygulaması. Özel depolar bundan türer.
    public class Repository<T> : IRepository<T> where T : VarlikTabani
    {
        protected readonly SporSalonuDbContext Baglam;
        protected readonly DbSet<T> Tablo;

        public Repository(SporSalonuDbContext baglam)
        {
            Baglam = baglam;
            Tablo = baglam.Set<T>();
        }

        public async Task<T?> GetirAsync(int id)
        {
            return await Tablo.FindAsync(id);
        }

        public async Task<List<T>> TumunuGetirAsync()
        {
            return await Tablo.OrderBy(v => v.Id).ToListAsync();
        }

        public async Task<List<T>> BulAsync(Expression<Func<T, bool>> kosul)
        {
            return await Tablo.Where(kosul).ToListAsync();
        }

        public async Task<bool> VarMiAsync(Expression<Func<T, bool>> kosul)
        {
            return await Tablo.AnyAsync(kosul);
        }

        public async Task EkleAsync(T varlik)
        {
            await Tablo.AddAsync(varlik);
            await Baglam.SaveChangesAsync();
        }

        public async Task GuncelleAsync(T varlik)
        {
            Tablo.Update(varlik);
            await Baglam.SaveChangesAsync();
        }

        public async Task SilAsync(T varlik)
        {
            Tablo.Remove(varlik);
            await Baglam.SaveChangesAsync();
        }
    }
}
