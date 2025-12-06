using Inventory.Messages;
using Microsoft.Extensions.Logging;
using Sales.Messages;

namespace Sales
{
    public class PlaceOrderHandler(ILogger<PlaceOrderHandler> logger) : IHandleMessages<PlaceOrder>
    {
        public Task Handle(PlaceOrder message, IMessageHandlerContext context)
        {
            logger.LogInformation("Received PlaceOrder, OrderId = {orderId}", message.OrderId);

            // Regras de negócio

            //throw new Exception("BOOM");

            //if (Random.Shared.Next(0, 5) == 0)
            //{
            //    throw new Exception("Oops");
            //}

            var checkStockAvailability = new CheckStockAvailability
            {
                ProductId = Random.Shared.Next(1, 100),
                QuantityRequested = Random.Shared.Next(10, 150),
                OrderId = message.OrderId
            };

            return context.Send(checkStockAvailability);
        }
    }
}
