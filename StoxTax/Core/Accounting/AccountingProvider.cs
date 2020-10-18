using Common.Database;
using StoxTax.Core.Accounting.InventoryEvents;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.Core.Accounting
{
    class AccountingProvider
    {
        private readonly IDatabaseComponent<Transaction> transactionComponent;

        public AccountingProvider(IDatabaseComponent<Transaction> transactionComponent)
        {
            this.transactionComponent = transactionComponent;
        }

        public async Task<IReadOnlyCollection<InventoryItem>> CalculateInventoryAsync(CancellationToken cancellationToken)
        {
            var inventory = new List<InventoryItem>();
            await AggregateAsync((visitor, transaction) =>
            {
                var inventoryItem = visitor.CreateInventoryItem(transaction.Symbol, transaction.OriginalCurrency);
                if (inventoryItem.Amount > 0)
                {
                    inventory.Add(inventoryItem);
                }
            }, cancellationToken);

            return inventory;
        }

        public async Task<IReadOnlyCollection<SalesItem>> CalculateSalesAsync(CancellationToken cancellationToken)
        {
            var sales = new List<SalesItem>();
            await AggregateAsync((visitor, transaction) =>
            {
                sales.AddRange(visitor.Sales);
            }, cancellationToken);

            return sales;
        }

        public async Task<IReadOnlyCollection<InventoryItem>> AggregateAsync(Action<InventoryVisitor, Transaction> callback, CancellationToken cancellationToken)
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

                var transaction = group.First();
                var visitor = new InventoryVisitor(transaction.Name, transaction.DepotNumber);

                var inventoryEvents = GetInventoryEvents(group);
                foreach (var inventoryEvent in inventoryEvents.OrderBy(e => e.TimeStamp))
                {
                    inventoryEvent.Process(visitor);
                }

                callback(visitor, transaction);
            }

            return inventory;
        }

        private IEnumerable<IInventoryEvent> GetInventoryEvents(IEnumerable<Transaction> transactions)
        {
            var events = new List<IInventoryEvent>();
            foreach(var transaction in transactions)
            {
                switch (transaction.Type)
                {
                    case TransactionType.Dividend:
                        // Skip
                        continue;
                    case TransactionType.Sell:
                        events.Add(StockSellEvent.FromTransaction(transaction));
                        break;
                    case TransactionType.Buy:
                        events.Add(StockBuyEvent.FromTransaction(transaction));
                        break;
                    default:
                        throw new InvalidOperationException($"Invalid transaction type '{transaction.Type}'");
                }
            }

            return events;
        }
    }
}
