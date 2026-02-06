using System.Security.Claims;
using catalog_api.Infra.Ef;
using Contracts;
using MassTransit;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace catalog_api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    [Authorize]
    public class OrdersController : ControllerBase
    {
        private readonly IBus _bus;
        private readonly CatalogDbContext _db;
        private readonly ILogger<OrdersController> _logger;

        public OrdersController(IBus bus, CatalogDbContext db, ILogger<OrdersController> logger)
        {
            _bus = bus;
            _db = db;
            _logger = logger;
        }

        public record PlaceOrderDto(string GameId);

        [HttpPost]
        public async Task<IActionResult> Place([FromBody] PlaceOrderDto dto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrWhiteSpace(userId)) return Unauthorized();

            if (!Guid.TryParse(dto.GameId, out var gameGuid)) return BadRequest("GameId inválido.");

            var game = await _db.Games.AsNoTracking().FirstOrDefaultAsync(g => g.Id == gameGuid);
            if (game is null) return NotFound("Game not found");

            var orderId = Guid.NewGuid().ToString();
            await _bus.Publish(new OrderPlacedEvent(orderId, userId, dto.GameId, game.Price, DateTime.UtcNow));
            _logger.LogInformation("Order {OrderId} placed by User {UserId} for Game {GameId}", orderId, userId, dto.GameId);
            return Accepted(new { message = "Order placed", orderId });
        }
    }
}
