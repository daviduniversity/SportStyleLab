//Цей репозиторій універсальний. Він працює з будь-якою сутністю <T>, 
//що дозволяє уникнути дублювання коду для стандартних CRUD операцій

using Microsoft.EntityFrameworkCore;
using SportStyle.Catalog.Data;
using SportStyle.Catalog.Interfaces;
using SportStyle.Catalog.Specifications;

namespace SportStyle.Catalog.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly CatalogDbContext _context;
        public GenericRepository(CatalogDbContext context) => _context = context;

        public async Task<T> GetByIdAsync(object id) => await _context.Set<T>().FindAsync(id);
        public async Task<IReadOnlyList<T>> ListAllAsync() => await _context.Set<T>().ToListAsync();

        public async Task<IReadOnlyList<T>> ListAsync(ISpecification<T> spec) => await ApplySpecification(spec).ToListAsync();
        public async Task<int> CountAsync(ISpecification<T> spec) => await ApplySpecification(spec).CountAsync();
        public async Task<T> GetEntityWithSpec(ISpecification<T> spec) => await ApplySpecification(spec).FirstOrDefaultAsync();

        public void Add(T entity) => _context.Set<T>().Add(entity);
        public void Update(T entity) => _context.Set<T>().Attach(entity).State = EntityState.Modified;
        public void Delete(T entity) => _context.Set<T>().Remove(entity);

        private IQueryable<T> ApplySpecification(ISpecification<T> spec)
        {
            return SpecificationEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec);
        }
    }
}