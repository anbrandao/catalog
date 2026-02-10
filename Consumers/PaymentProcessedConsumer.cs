//using catalog_api.Domain.Services;
//using Contracts;
//using MassTransit;

//namespace catalog_api.Consumers
//{
//    public class PaymentProcessedConsumer : IConsumer<PaymentProcessedEvent>
//    {
//        private readonly CatalogService _service;
//        private readonly ILogger<PaymentProcessedConsumer> _logger;
//        public PaymentProcessedConsumer(CatalogService service, ILogger<PaymentProcessedConsumer> logger)
//        { _service = service; _logger = logger; }

//        public async Task Consume(ConsumeContext<PaymentProcessedEvent> context)
//        {
//            var msg = context.Message;
//            if (msg.Status == PaymentStatus.Approved)
//            {
//                await _service.AddGameToUserLibraryAsync(msg.UserId, msg.GameId);
//                _logger.LogInformation("Game {GameId} adicionado à biblioteca do usuário {UserId}", msg.GameId, msg.UserId);
//            }
//            else
//            {
//                _logger.LogInformation("Pagamento rejeitado para Order {OrderId}", msg.OrderId);
//            }
//        }
//    }
//}
