namespace Inventory.Messages
{
    public class StockReserved : IEvent
    {
        public string OrderId { get; set; }
    }
}
