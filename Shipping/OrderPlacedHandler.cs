using Microsoft.Extensions.Logging;
using Sales.Messages;

namespace Shipping
{
    public class OrderPlacedHandler(ILogger<OrderPlacedHandler> logger) : IHandleMessages<OrderPlaced>
    {
        public Task Handle(OrderPlaced message, IMessageHandlerContext context)
        {
            logger.LogInformation("Received OrderPlaced, OrderId: {orderId} - Should we ship now?", message.OrderId);

            return Task.CompletedTask;
        }
    }
}
