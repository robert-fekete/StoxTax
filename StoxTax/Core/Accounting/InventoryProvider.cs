using Common.Database;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.Core.Accounting
{
    class InventoryProvider
    {
        private readonly IDatabaseComponent<Transaction> transactionComponent;
        private readonly InventoryCalculator calculator;

        public InventoryProvider(IDatabaseComponent<Transaction> transactionComponent, InventoryCalculator calculator)
        {
            this.transactionComponent = transactionComponent;
            this.calculator = calculator;
        }

        public async Task<IReadOnlyCollection<InventoryItem>> CalculateInventoryAsync(CancellationToken cancellationToken)
        {
            var transactions = await transactionComponent.GetAllItemsAsync(cancellationToken);
            var groups = transactions.Where(t => t.Type != TransactionType.Dividend)
                                     .GroupBy(t => (t.DepotNumber, t.IsinCode));

            var inventory = new List<InventoryItem>();
            foreach (var group in groups)
            {
                if (!group.Any())
                {
                    continue;
                }

                var item = calculator.GetCurrentInventory(group);
                if (item != null)
                {
                    inventory.Add(item);
                }
            }

            return inventory;
        }
    }
}
