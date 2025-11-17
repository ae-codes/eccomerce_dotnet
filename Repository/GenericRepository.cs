using ecommerce_dotnet_api.Data;
using ecommerce_dotnet_api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ecommerce_dotnet_api.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly AppDbContext _ctx;
        protected readonly DbSet<T> _db;
        public GenericRepository(AppDbContext ctx) { _ctx = ctx; _db = ctx.Set<T>(); }

        public async Task AddAsync(T entity) => await _db.AddAsync(entity);
        public async Task<IEnumerable<T>> GetAllAsync() => await _db.ToListAsync();
        public async Task<T?> GetByIdAsync(object id) => await _db.FindAsync(id);
        public void Remove(T entity) => _db.Remove(entity);
        public void Update(T entity) => _db.Update(entity);
        public async Task SaveChangesAsync() => await _ctx.SaveChangesAsync();
    }
}
