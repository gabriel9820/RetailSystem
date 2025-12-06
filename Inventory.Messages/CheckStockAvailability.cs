namespace Inventory.Messages
{
    public class CheckStockAvailability : ICommand
    {
        public int ProductId { get; set; }
        public decimal QuantityRequested { get; set; }
        public string OrderId { get; set; }
    }
}
