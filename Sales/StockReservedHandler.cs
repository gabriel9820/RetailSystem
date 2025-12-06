using Inventory.Messages;
using Microsoft.Extensions.Logging;
using Sales.Messages;

namespace Sales
{
    public class StockReservedHandler(ILogger<StockReservedHandler> logger) : IHandleMessages<StockReserved>
    {
        public Task Handle(StockReserved message, IMessageHandlerContext context)
        {
            logger.LogInformation("Received StockReserved, OrderId = {orderId}", message.OrderId);

            var orderPlaced = new OrderPlaced
            {
                OrderId = message.OrderId
            };

            return context.Publish(orderPlaced);
        }
    }
}
