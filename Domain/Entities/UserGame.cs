
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;



namespace catalog_api.Domain.Entities
{

    public class UserGame
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = null!;

        public string UserId { get; set; } = string.Empty;
        public string GameId { get; set; } = string.Empty;
        public DateTime AddedAtUtc { get; set; } = DateTime.UtcNow;
    }












    //public class UserGame
    //{
    //    public Guid Id { get; set; }
    //    public string UserId { get; set; } = string.Empty;
    //    public string GameId { get; set; } = string.Empty;
    //    public DateTime AddedAtUtc { get; set; } = DateTime.UtcNow;
    //}
}
