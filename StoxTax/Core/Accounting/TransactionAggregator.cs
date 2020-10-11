using StoxTax.Core.StockPrice;
using System.Collections.Generic;
using System.Linq;

namespace StoxTax.Core.Accounting
{
    class TransactionAggregator
    {
        private readonly List<PriceGroup> priceGroup = new List<PriceGroup>();
        private readonly IStockSymbolMapping stockSymbolMapping;

        public TransactionAggregator(IStockSymbolMapping stockSymbolMapping)
        {
            this.stockSymbolMapping = stockSymbolMapping;
        }

        public (InventoryItem?, IReadOnlyCollection<SalesItem>) Aggregate(IEnumerable<Transaction> transactions)
        {
            priceGroup.Clear();

            if (!transactions.Any())
            {
                return (null, new SalesItem[0]);
            }

            var sales = new List<SalesItem>();
            var ordered = transactions.OrderBy(t => t.TradingTime);
            foreach (var transaction in ordered)
            {
                if (transaction.Type == TransactionType.Dividend)
                {
                    continue;
                }
                else if (transaction.Type == TransactionType.Buy)
                {
                    priceGroup.Add(PriceGroup.FromTransaction(transaction));
                }
                else if (transaction.Type == TransactionType.Sell)
                {
                    var aggregatedPriceGroup = AggregateCurrentPriceGroup();

                    UpdatePriceGroup(aggregatedPriceGroup, transaction.Amount);

                    var salesItem = CalculateSalesItem(aggregatedPriceGroup, transaction);
                    sales.Add(salesItem);
                }
            }

            var sampleTransaction = transactions.First();
            var inventoryItem = CalculateInventory(sampleTransaction);
            return (inventoryItem, sales);
        }

        private InventoryItem? CalculateInventory(Transaction sampleTransaction)
        {
            if (!priceGroup.Any())
            {
                return null;
            }

            var finalPriceGroup = AggregateCurrentPriceGroup();

            var stockPrice = finalPriceGroup.TotalPrice / finalPriceGroup.Amount;
            var stockPriceOriginalCurrency = finalPriceGroup.TotalPriceOriginalCurrency / finalPriceGroup.Amount;
            var stockSymbol = stockSymbolMapping.GetRealSymbol(sampleTransaction.Symbol);
            var inventoryItem = InventoryItem.FromTransaction(sampleTransaction,
                                                              stockSymbol,
                                                              finalPriceGroup.Amount,
                                                              stockPrice,
                                                              stockPriceOriginalCurrency);
            return inventoryItem;
        }

        private static SalesItem CalculateSalesItem(PriceGroup currentPriceGroup, Transaction salesTransaction)
        {
            var stockPrice = currentPriceGroup.TotalPrice / currentPriceGroup.Amount;
            var value = salesTransaction.TotalPrice - stockPrice * salesTransaction.Amount;
            var salesItem = new SalesItem(salesTransaction.Name,
                                          salesTransaction.DepotNumber,
                                          salesTransaction.TradingTime,
                                          value);
            return salesItem;
        }

        private void UpdatePriceGroup(PriceGroup currentPriceGroup, int amount)
        {
            priceGroup.Clear();
            if (amount < currentPriceGroup.Amount)
            {
                var newAmount = currentPriceGroup.Amount - amount;
                decimal keptRatio = ((decimal)newAmount) / currentPriceGroup.Amount;
                priceGroup.Add(new PriceGroup(newAmount,
                                               currentPriceGroup.TotalPrice * keptRatio,
                                               currentPriceGroup.TotalPriceOriginalCurrency * keptRatio));
            }
        }

        private PriceGroup AggregateCurrentPriceGroup()
        {
            if (priceGroup.Count == 0)
            {
                return new PriceGroup(0, 0, 0);
            }
            var amount = priceGroup.Sum(g => g.Amount);
            var totalPrice = priceGroup.Sum(g => g.TotalPrice);
            var totalPriceOriginalCurrency = priceGroup.Sum(g => g.TotalPriceOriginalCurrency);

            return new PriceGroup(amount, totalPrice, totalPriceOriginalCurrency);
        }
    }
}
