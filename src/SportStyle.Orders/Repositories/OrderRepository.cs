using System.Data;
using Dapper;
using SportStyle.Orders.Entities;
using SportStyle.Orders.Interfaces;

namespace SportStyle.Orders.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly IDbTransaction _transaction;
        private readonly IDbConnection _connection;

        public OrderRepository(IDbTransaction transaction)
        {
            _transaction = transaction;
            _connection = transaction.Connection!;
        }

        // Реалізація Generic методу через Dapper
      public async Task<Order?> GetByIdAsync(object id, CancellationToken ct)
      {
          // Виконуємо 3 SELECT запити одночасно
          var sql = @"
              SELECT * FROM Orders WHERE OrderId = @Id;
              SELECT * FROM ShippingDetails WHERE OrderId = @Id;
              SELECT * FROM OrderItems WHERE OrderId = @Id;";

          // Використовуємо QueryMultipleAsync
          using var multi = await _connection.QueryMultipleAsync(
              new CommandDefinition(sql, new { Id = id }, _transaction, cancellationToken: ct));

          // 1. Читаємо Замовлення
          var order = await multi.ReadSingleOrDefaultAsync<Order>();

          if (order != null)
          {
              // 2. Читаємо Деталі доставки (може бути null)
              order.ShippingDetail = await multi.ReadSingleOrDefaultAsync<ShippingDetail>();
              
              // 3. Читаємо Список товарів
              order.Items = (await multi.ReadAsync<OrderItem>()).ToList();
          }

          return order;
      }

        public async Task<object> AddAsync(Order entity, CancellationToken ct)
        {
            var sql = @"INSERT INTO Orders (CustomerId, OrderStatus, TotalPrice) 
                        VALUES (@CustomerId, @OrderStatus, @TotalPrice);
                        SELECT CAST(SCOPE_IDENTITY() as bigint);";
            
            var id = await _connection.QuerySingleAsync<long>(
                new CommandDefinition(sql, entity, _transaction, cancellationToken: ct));
            return id;
        }

        // Складний метод для транзакції (Замовлення + Деталі + Товари)
        public async Task<long> CreateOrderWithDetailsAsync(Order order, CancellationToken ct)
        {
            // 1. Створюємо Order
            var orderSql = @"INSERT INTO Orders (CustomerId, OrderStatus, TotalPrice) 
                             VALUES (@CustomerId, @OrderStatus, @TotalPrice);
                             SELECT CAST(SCOPE_IDENTITY() as bigint);";
                             
            var orderId = await _connection.QuerySingleAsync<long>(
                new CommandDefinition(orderSql, order, _transaction, cancellationToken: ct));

            // 2. Створюємо Shipping Details
            if (order.ShippingDetail != null)
            {
                order.ShippingDetail.OrderId = orderId;
                var shipSql = @"INSERT INTO ShippingDetails (OrderId, AddressLine, City, PostalCode)
                                VALUES (@OrderId, @AddressLine, @City, @PostalCode)";
                await _connection.ExecuteAsync(
                    new CommandDefinition(shipSql, order.ShippingDetail, _transaction, cancellationToken: ct));
            }

            // 3. Створюємо OrderItems (Mass Insert)
            if (order.Items != null && order.Items.Any())
            {
                foreach(var item in order.Items) { item.OrderId = orderId; }
                
                var itemSql = @"INSERT INTO OrderItems (OrderId, ProductId, ProductName, UnitPrice, Quantity)
                                VALUES (@OrderId, @ProductId, @ProductName, @UnitPrice, @Quantity)";
                
                await _connection.ExecuteAsync(
                    new CommandDefinition(itemSql, order.Items, _transaction, cancellationToken: ct));
            }

            return orderId;
        }

        // Заглушки для Generic
        public Task<IEnumerable<Order>> GetAllAsync(CancellationToken ct) => throw new NotImplementedException();
        public Task UpdateAsync(Order entity, CancellationToken ct) => throw new NotImplementedException();
        public Task DeleteAsync(object id, CancellationToken ct) => throw new NotImplementedException();
    }
}