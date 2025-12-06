using Inventory.Messages;
using Microsoft.Extensions.Logging;

namespace Sales
{
    public class StockUnavailableHandler(ILogger<StockUnavailableHandler> logger) : IHandleMessages<StockUnavailable>
    {
        public Task Handle(StockUnavailable message, IMessageHandlerContext context)
        {
            logger.LogInformation("Received StockUnavailable, OrderId = {orderId}", message.OrderId);

            return Task.CompletedTask;
        }
    }
}
