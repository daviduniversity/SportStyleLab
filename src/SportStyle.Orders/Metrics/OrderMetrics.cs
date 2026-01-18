using System.Diagnostics.Metrics;

namespace SportStyle.Orders.Metrics
{
    public class OrderMetrics
    {
        public const string MeterName = "SportStyle.Orders";
        private readonly Counter<int> _ordersCreatedCounter;

        public OrderMetrics(IMeterFactory meterFactory)
        {
            var meter = meterFactory.Create(MeterName);
            _ordersCreatedCounter = meter.CreateCounter<int>("orders.created", "Order", "Number of orders created");
        }

        public void IncreaseOrdersCount()
        {
            _ordersCreatedCounter.Add(1);
        }
    }
}