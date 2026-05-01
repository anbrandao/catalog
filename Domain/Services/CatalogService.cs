using catalog_api.Domain.Entities;
using catalog_api.Infra.Mongo;
using MongoDB.Driver;

namespace catalog_api.Domain.Services;

public class CatalogService
{
    private readonly CatalogMongoContext _ctx;

    public CatalogService(CatalogMongoContext ctx)
    {
        _ctx = ctx;
    }

    public async Task<List<Game>> GetGamesAsync() =>
        await _ctx.Games.Find(_ => true).ToListAsync();

    public async Task<Game> CreateGameAsync(string title, decimal price)
    {
        var game = new Game { Title = title, Price = price };
        await _ctx.Games.InsertOneAsync(game);
        return game;
    }

    public async Task AddGameToUserLibraryAsync(string userId, string gameId)
    {
        var entity = new UserGame
        {
            UserId = userId,
            GameId = gameId
        };
        await _ctx.UserGames.InsertOneAsync(entity);
    }

    public async Task<Game?> GetGameByIdAsync(string id) =>
        await _ctx.Games.Find(x => x.Id == id).FirstOrDefaultAsync();
}




//using catalog_api.Domain.Entities;
//using catalog_api.Infra.Ef;

//namespace catalog_api.Domain.Services
//{
//    public class CatalogService
//    {
//        private readonly CatalogDbContext _db;
//        public CatalogService(CatalogDbContext db) { _db = db; }

//        public async Task AddGameToUserLibraryAsync(string userId, string gameId)
//        {
//            var entity = new UserGame
//            {
//                Id = Guid.NewGuid(),
//                UserId = userId,
//                GameId = gameId,
//                AddedAtUtc = DateTime.UtcNow
//            };
//            await _db.UserGames.AddAsync(entity);
//            await _db.SaveChangesAsync();
//        }
//    }
//}
