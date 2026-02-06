namespace catalog_api.Domain.Entities
{
    public class UserGame
    {
        public Guid Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string GameId { get; set; } = string.Empty;
        public DateTime AddedAtUtc { get; set; } = DateTime.UtcNow;
    }
}
