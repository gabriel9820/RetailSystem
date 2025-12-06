using Inventory.Messages;
using Microsoft.Extensions.Logging;

namespace Inventory
{
    public class CheckStockAvailabilityHandler(ILogger<CheckStockAvailabilityHandler> logger) : IHandleMessages<CheckStockAvailability>
    {
        public Task Handle(CheckStockAvailability message, IMessageHandlerContext context)
        {
            if (message.QuantityRequested <= 100)
            {
                logger.LogInformation($"Estoque disponível para o Produto: {message.ProductId}, Quantidade: {message.QuantityRequested}, Pedido: {message.OrderId}");

                var stockReverved = new StockReserved
                {
                    OrderId = message.OrderId
                };

                return context.Publish(stockReverved);
            }
            else
            {
                logger.LogInformation($"Estoque insuficiente para o Produto: {message.ProductId}, Quantidade: {message.QuantityRequested}, Pedido: {message.OrderId}");

                var stockUnavailable = new StockUnavailable
                {
                    OrderId = message.OrderId
                };

                return context.Publish(stockUnavailable);
            }
        }
    }
}
