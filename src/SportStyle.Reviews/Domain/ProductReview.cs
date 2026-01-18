using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SportStyle.Reviews.Domain
{
    // Агрегат: Відгук на товар
    public class ProductReview
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = string.Empty;

        [BsonElement("productId")]
        [BsonRepresentation(BsonType.String)]
        public Guid ProductId { get; set; } // Зовнішній ID (Reference)

        [BsonElement("author")]
        public ReviewAuthor Author { get; set; } = null!; // Value Object

        [BsonElement("rating")]
        public int Rating { get; set; }

        [BsonElement("content")]
        public string Content { get; set; } = string.Empty;

        [BsonElement("createdAt")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}