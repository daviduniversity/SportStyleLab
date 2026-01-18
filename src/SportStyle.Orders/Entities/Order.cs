namespace SportStyle.Orders.Entities
{
    public class Order
    {
        public long OrderId { get; set; }
        public Guid CustomerId { get; set; }
        public DateTime OrderDate { get; set; }
        public string OrderStatus { get; set; } = "Pending";
        public decimal TotalPrice { get; set; }
        
        // Навігаційні властивості (не обов'язково для Dapper, але зручно)
        public List<OrderItem> Items { get; set; } = new();
        public ShippingDetail? ShippingDetail { get; set; }
    }
}