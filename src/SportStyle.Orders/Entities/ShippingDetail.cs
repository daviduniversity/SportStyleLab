namespace SportStyle.Orders.Entities
{
    public class ShippingDetail
    {
        // У нашій схемі БД OrderId є одночасно Primary Key і Foreign Key (зв'язок 1:1)
        public long OrderId { get; set; }
        public string AddressLine { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PostalCode { get; set; } = string.Empty;
    }
}