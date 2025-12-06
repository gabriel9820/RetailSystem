namespace Inventory.Messages
{
    public class StockUnavailable : IEvent
    {
        public string OrderId { get; set; }
    }
}
