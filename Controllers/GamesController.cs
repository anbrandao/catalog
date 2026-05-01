using catalog_api.Domain.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("games")]
public class GamesController : ControllerBase
{
    private readonly CatalogService _service;

    public GamesController(CatalogService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> Get() =>
        Ok(await _service.GetGamesAsync());

    public record CreateGameDto(string Title, decimal Price);

    [HttpPost]
    public async Task<IActionResult> Post(CreateGameDto dto)
    {
        var game = await _service.CreateGameAsync(dto.Title, dto.Price);
        return Created($"/games/{game.Id}", game);
    }
}


































//using catalog_api.Domain.Entities;
//using catalog_api.Infra.Ef;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace catalog_api.Controllers
//{
//    [ApiController]
//    [Route("[controller]")]
//    public class GamesController : ControllerBase
//    {
//        private readonly CatalogDbContext _db;
//        public GamesController(CatalogDbContext db) { _db = db; }

//        [HttpGet]
//        public async Task<IActionResult> Get() => Ok(await _db.Games.AsNoTracking().ToListAsync());

//        public record CreateGameDto(string Title, decimal Price);

//        [HttpPost]
//        public async Task<IActionResult> Post([FromBody] CreateGameDto dto)
//        {
//            var game = new Game { Id = Guid.NewGuid(), Title = dto.Title, Price = dto.Price };
//            _db.Games.Add(game);
//            await _db.SaveChangesAsync();
//            return Created($"/games/{game.Id}", game);
//        }
//    }
//}
