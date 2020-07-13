using StoxTax.View.Sales;
using System.Collections.Generic;
using System.Linq;

namespace StoxTax.Core.Accounting
{
    class SalesCalculator
    {
        public IReadOnlyCollection<SalesItem> GetSales(IEnumerable<Transaction> transactions)
        {
            var sales = new List<SalesItem>();
            var priceGroups = new List<IPriceGroup>();
            var ordered = transactions.OrderBy(t => t.SettlementDate).ToList();
            foreach (var transaction in ordered)
            {
                if (transaction.Type == TransactionType.Dividend)
                {
                    continue;
                }
                else if (transaction.Type == TransactionType.Buy)
                {
                    priceGroups.Add(PriceGroup.FromTransaction(transaction));
                }
                else if (transaction.Type == TransactionType.Sell)
                {
                    var currentPriceGroup = new AggregatePriceGroup(priceGroups);
                    var afterSellPriceGroup = currentPriceGroup.CalculatePriceGroupAfterSell(transaction.Amount);
                    priceGroups.Clear();
                    if (afterSellPriceGroup.Amount > 0)
                    {
                        priceGroups.Add(afterSellPriceGroup);

                    }

                    var value = transaction.TotalPrice - transaction.Amount * currentPriceGroup.StockPrice;
                    var salesItem = new SalesItem(transaction.Name,
                                                    transaction.DepotNumber,
                                                    transaction.SettlementDate,
                                                    value);
                    sales.Add(salesItem);
                }
            }

            return sales;
        }
    }
}
