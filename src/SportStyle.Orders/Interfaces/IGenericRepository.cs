namespace SportStyle.Orders.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(object id, CancellationToken ct);
        Task<IEnumerable<T>> GetAllAsync(CancellationToken ct);
        Task<object> AddAsync(T entity, CancellationToken ct); // Повертає ID
        Task UpdateAsync(T entity, CancellationToken ct);
        Task DeleteAsync(object id, CancellationToken ct);
    }
}