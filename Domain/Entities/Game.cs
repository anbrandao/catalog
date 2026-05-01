
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace catalog_api.Domain.Entities

{
    public class Game
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string Title { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
    }

}







//public class Game
//{
//    public Guid Id { get; set; }
//    public string Title { get; set; } = string.Empty;
//    public decimal Price { get; set; }
//    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
//}