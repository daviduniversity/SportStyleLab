using System.Data;
using Microsoft.Data.SqlClient;
using SportStyle.Orders.Interfaces;

namespace SportStyle.Orders.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly IDbConnection _connection;
        private IDbTransaction _transaction;
        private ICustomerRepository? _customerRepository;
        private IOrderRepository? _orderRepository;

        public UnitOfWork(IConfiguration configuration)
        {
            _connection = new SqlConnection(configuration.GetConnectionString("OrdersDb"));
            _connection.Open();
            // Починаємо транзакцію відразу або в методі BeginTransaction
            _transaction = _connection.BeginTransaction();
        }

        // Лінива ініціалізація репозиторіїв
        public ICustomerRepository Customers => 
            _customerRepository ??= new CustomerRepository(_transaction);

        public IOrderRepository Orders => 
            _orderRepository ??= new OrderRepository(_transaction);

        public void BeginTransaction()
        {
            // В цьому прикладі ми відкриваємо транзакцію в конструкторі,
            // але тут можна додати логіку перезапуску
        }

        public void Commit()
        {
            try
            {
                _transaction.Commit();
            }
            catch
            {
                _transaction.Rollback();
                throw;
            }
            finally
            {
                // Перезапуск транзакції для наступних запитів в межах того ж скоупу
                _transaction.Dispose();
                _transaction = _connection.BeginTransaction();
                ResetRepositories();
            }
        }

        public void Rollback()
        {
            _transaction.Rollback();
            _transaction.Dispose();
            _transaction = _connection.BeginTransaction();
            ResetRepositories();
        }

        private void ResetRepositories()
        {
            _customerRepository = null;
            _orderRepository = null;
        }

        public void Dispose()
        {
            _transaction?.Dispose();
            _connection?.Dispose();
        }
    }
}