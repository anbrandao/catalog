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
