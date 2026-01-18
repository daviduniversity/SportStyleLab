using System.Data;
using Microsoft.Data.SqlClient; // Для чистого ADO.NET
using SportStyle.Orders.Entities;
using SportStyle.Orders.Interfaces;

namespace SportStyle.Orders.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly IDbTransaction _transaction;
        private readonly SqlConnection _connection;

        public CustomerRepository(IDbTransaction transaction)
        {
            _transaction = transaction;
            _connection = (SqlConnection)_transaction.Connection!;
        }

        public async Task<Customer?> GetByIdAsync(object id, CancellationToken ct)
        {
            // Вимога: Параметризовані запити (SQL Injection protection)
            string sql = "SELECT * FROM Customers WHERE CustomerId = @Id";
            
            using var cmd = new SqlCommand(sql, _connection, (SqlTransaction)_transaction);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = await cmd.ExecuteReaderAsync(ct);
            if (await reader.ReadAsync(ct))
            {
                return new Customer
                {
                    CustomerId = (Guid)reader["CustomerId"],
                    FullName = reader["FullName"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    CreatedAt = (DateTime)reader["CreatedAt"]
                };
            }
            return null;
        }

        public async Task<object> AddAsync(Customer entity, CancellationToken ct)
        {
            string sql = "INSERT INTO Customers (CustomerId, FullName, Email) VALUES (@Id, @Name, @Email)";
            
            using var cmd = new SqlCommand(sql, _connection, (SqlTransaction)_transaction);
            // Вимога: Параметризація
            cmd.Parameters.AddWithValue("@Id", entity.CustomerId); 
            cmd.Parameters.AddWithValue("@Name", entity.FullName);
            cmd.Parameters.AddWithValue("@Email", entity.Email);

            await cmd.ExecuteNonQueryAsync(ct);
            return entity.CustomerId;
        }

        // (Решту методів GetAll, Update, Delete можна залишити заглушками або реалізувати так само)
        public Task<IEnumerable<Customer>> GetAllAsync(CancellationToken ct) => throw new NotImplementedException();
        public Task UpdateAsync(Customer entity, CancellationToken ct) => throw new NotImplementedException();
        public Task DeleteAsync(object id, CancellationToken ct) => throw new NotImplementedException();
    }
}