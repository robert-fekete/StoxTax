using StoxTax.Core;

namespace StoxTax.View.Inventory
{
    class InventoryItem
    {
        public InventoryItem(string name,
                             string depotNumber,
                             int amount,
                             string symbol,
                             Price stockPrice)
        {
            Name = name;
            DepotNumber = depotNumber;
            Amount = amount;
            Symbol = symbol;
            StockPrice = stockPrice;
        }

        public string Name { get; }
        public string DepotNumber { get; }
        public int Amount { get; }
        public string Symbol { get; }
        public Price StockPrice { get; }
    }
}