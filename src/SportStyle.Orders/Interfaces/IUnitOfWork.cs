using System.Data;

namespace SportStyle.Orders.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        // Репозиторії
        ICustomerRepository Customers { get; } // Чистий ADO.NET
        IOrderRepository Orders { get; }       // Dapper
        
        // Управління транзакціями
        void BeginTransaction();
        void Commit();
        void Rollback();
    }
    
    // Специфічні інтерфейси для репозиторіїв
    public interface ICustomerRepository : IGenericRepository<Entities.Customer> { }
    
    public interface IOrderRepository : IGenericRepository<Entities.Order> 
    {
        // Додатковий метод для створення складного замовлення
        Task<long> CreateOrderWithDetailsAsync(Entities.Order order, CancellationToken ct);
    }
}