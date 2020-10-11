using StoxTax.View.Inventory;
using System.Collections.Generic;

namespace StoxTax.Core.Accounting
{
    class InventoryCalculator
    {
        private readonly TransactionAggregator aggregator;

        public InventoryCalculator(TransactionAggregator aggregator)
        {
            this.aggregator = aggregator;
        }

        public InventoryItem? GetCurrentInventory(IEnumerable<Transaction> transactions)
        {
            (var inventoryItem, var _) = aggregator.Aggregate(transactions);

            return inventoryItem;
        }
    }
}
