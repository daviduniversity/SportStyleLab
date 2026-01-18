using System.Collections;
using SportStyle.Catalog.Data;
using SportStyle.Catalog.Interfaces;

namespace SportStyle.Catalog.Repositories
{
    public class UnitOfWork : IUnitOfWork // Додайте інтерфейс IUnitOfWork в Interfaces
    {
        private readonly CatalogDbContext _context;
        private Hashtable _repositories;

        public UnitOfWork(CatalogDbContext context) => _context = context;

        public async Task<int> Complete() => await _context.SaveChangesAsync();
        public void Dispose() => _context.Dispose();

        public IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class
        {
            if (_repositories == null) _repositories = new Hashtable();

            var type = typeof(TEntity).Name;
            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(GenericRepository<>);
                var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(TEntity)), _context);
                _repositories.Add(type, repositoryInstance);
            }
            return (IGenericRepository<TEntity>)_repositories[type];
        }
    }
}