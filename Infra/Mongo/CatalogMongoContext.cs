using catalog_api.Domain.Entities;
using MongoDB.Driver;

namespace catalog_api.Infra.Mongo;

public class CatalogMongoContext
{
    private readonly IMongoDatabase _database;

    public CatalogMongoContext(IConfiguration cfg)
    {
        var client = new MongoClient(cfg["MongoSettings:ConnectionString"]);
        _database = client.GetDatabase(cfg["MongoSettings:Database"]);
    }

    public IMongoCollection<Game> Games =>
        _database.GetCollection<Game>("games");

    public IMongoCollection<UserGame> UserGames =>
        _database.GetCollection<UserGame>("user_games");
}