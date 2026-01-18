using MongoDB.Bson.Serialization.Attributes;

namespace SportStyle.Reviews.Domain
{
    // Value Object: не має власного ID, є частиною сутності
    public class ReviewAuthor
    {
        [BsonElement("userId")]
        public string UserId { get; set; } = string.Empty;

        [BsonElement("userName")]
        public string UserName { get; set; } = string.Empty;
    }
}