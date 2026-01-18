namespace SportStyle.Catalog.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Метод для отримання репозиторію будь-якої сутності
        IGenericRepository<TEntity> Repository<TEntity>() where TEntity : class;
        
        // Метод для збереження змін (Commit)
        Task<int> Complete();
    }
}