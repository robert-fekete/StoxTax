using StoxTax.Core;

namespace StoxTax.View.Inventory
{
    class InventoryItem
    {
        public InventoryItem(string name,
                             string depotNumber,
                             int amount,
                             Price stockPrice)
        {
            Name = name;
            DepotNumber = depotNumber;
            Amount = amount;
            StockPrice = stockPrice;
        }

        public string Name { get; }
        public string DepotNumber { get; }
        public int Amount { get; }
        public Price StockPrice { get; }
    }
}