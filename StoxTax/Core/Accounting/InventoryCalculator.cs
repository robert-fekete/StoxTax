using StoxTax.View.Inventory;
using System.Collections.Generic;
using System.Linq;

namespace StoxTax.Core.Accounting
{
    class InventoryCalculator
    {
        public InventoryItem GetCurrentInventory(string depotNumber, string name, IEnumerable<Transaction> transactions)
        {
            var priceGroups = new List<IPriceGroup>();
            var ordered = transactions.OrderBy(t => t.SettlementDate);
            foreach (var transaction in ordered)
            {
                if(transaction.Type == TransactionType.Dividend)
                {
                    continue;
                }
                else if(transaction.Type == TransactionType.Buy)
                {
                    priceGroups.Add(PriceGroup.FromTransaction(transaction));
                }
                else if(transaction.Type == TransactionType.Sell)
                {
                    var currentPriceGroup = new AggregatePriceGroup(priceGroups);
                    var afterSellPriceGroup = currentPriceGroup.CalculatePriceGroupAfterSell(transaction.Amount);
                    priceGroups.Clear();
                    if (afterSellPriceGroup.Amount > 0)
                    {
                        priceGroups.Add(afterSellPriceGroup);
                    }
                }
            }

            if (priceGroups.Any())
            {
                var finalPriceGroup = new AggregatePriceGroup(priceGroups);

                return new InventoryItem(finalPriceGroup.Name,
                                         finalPriceGroup.DepotNumber,
                                         finalPriceGroup.Amount,
                                         new Price(finalPriceGroup.StockPrice, finalPriceGroup.StockPriceOriginalCurrency, finalPriceGroup.Currency));
            }
            else
            {
                return new InventoryItem(name, depotNumber, 0, new Price(0, 0, ""));
            }
        }
    }
}
