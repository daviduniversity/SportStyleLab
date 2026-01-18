using Microsoft.Extensions.Options;
using MongoDB.Driver;
using SportStyle.Reviews.Domain;

namespace SportStyle.Reviews.Infrastructure
{
    public class ReviewRepository
    {
        private readonly IMongoCollection<ProductReview> _collection;

        public ReviewRepository(IOptions<MongoSettings> settings)
        {
            var client = new MongoClient(settings.Value.ConnectionString);
            var database = client.GetDatabase(settings.Value.DatabaseName);
            _collection = database.GetCollection<ProductReview>(settings.Value.CollectionName);
        }

        public async Task AddAsync(ProductReview review) => 
            await _collection.InsertOneAsync(review);

        public async Task<List<ProductReview>> GetByProductIdAsync(Guid productId) =>
            await _collection.Find(r => r.ProductId == productId).ToListAsync();

        // --- AGGREGATION (Вимога) ---
        // Рахуємо середній рейтинг та кількість відгуків через Mongo Pipeline
        public async Task<(double Average, int Count)> GetStatisticsAsync(Guid productId)
        {
            var pipeline = new EmptyPipelineDefinition<ProductReview>()
                .Match(r => r.ProductId == productId)
                .Group(r => r.ProductId, g => new 
                { 
                    ProductId = g.Key, 
                    AverageRating = g.Average(r => r.Rating), 
                    Count = g.Count() 
                });

            var result = await _collection.Aggregate(pipeline).FirstOrDefaultAsync();
            
            return result == null ? (0, 0) : (result.AverageRating, result.Count);
        }
    }
}