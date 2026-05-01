//using catalog_api.Domain.Entities;
//using Microsoft.EntityFrameworkCore;

//namespace catalog_api.Infra.Ef
//{
//    public class CatalogDbContext : DbContext
//    {
//        public CatalogDbContext(DbContextOptions<CatalogDbContext> options) : base(options) { }

//        public DbSet<Game> Games => Set<Game>();
//        public DbSet<UserGame> UserGames => Set<UserGame>();

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            base.OnModelCreating(modelBuilder);
//            modelBuilder.Entity<Game>(b => {
//                b.ToTable("Game");
//                b.HasKey(x => x.Id);
//                b.Property(x => x.Title).HasMaxLength(100).IsRequired();
//                b.Property(x => x.Price).HasColumnType("decimal(10,2)");
//            });
//            modelBuilder.Entity<UserGame>(b => {
//                b.ToTable("UserGame");
//                b.HasKey(x => x.Id);
//                b.Property(x => x.UserId).IsRequired();
//                b.Property(x => x.GameId).IsRequired();
//            });
//        }
//    }
//}
