using SportStyle.Orders.Entities;
using SportStyle.Orders.Interfaces;
using SportStyle.Orders.Metrics; // 1. Додали namespace метрик

namespace SportStyle.Orders.Services
{
    public class OrderService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly OrderMetrics _metrics; // 2. Додали поле для метрик

        // 3. Оновили конструктор (впровадження залежності)
        public OrderService(IUnitOfWork unitOfWork, OrderMetrics metrics)
        {
            _unitOfWork = unitOfWork;
            _metrics = metrics;
        }

        // Метод створення замовлення (Транзакційний сценарій)
        public async Task<long> PlaceOrderAsync(Order order, Customer customer, CancellationToken ct)
        {
            try
            {
                // 1. Перевіряємо або створюємо клієнта (Pure ADO.NET)
                var existingCustomer = await _unitOfWork.Customers.GetByIdAsync(customer.CustomerId, ct);
                if (existingCustomer == null)
                {
                    await _unitOfWork.Customers.AddAsync(customer, ct);
                }

                // Ми повинні сказати замовленню, кому воно належить!
                order.CustomerId = customer.CustomerId; 
                
                // 2. Створюємо замовлення з деталями (Dapper)
                var orderId = await _unitOfWork.Orders.CreateOrderWithDetailsAsync(order, ct);

                // 3. Якщо все ок - комітимо транзакцію
                _unitOfWork.Commit();
                
                // 4. Збільшуємо лічильник (Custom Metric)
                // Це відбудеться тільки якщо транзакція пройшла успішно
                _metrics.IncreaseOrdersCount();

                return orderId;
            }
            catch (Exception)
            {
                // Якщо помилка - відкочуємо
                _unitOfWork.Rollback();
                throw;
            }
        }
        
        public async Task<Order?> GetOrderAsync(long id, CancellationToken ct)
        {
            return await _unitOfWork.Orders.GetByIdAsync(id, ct);
        }
    }
}