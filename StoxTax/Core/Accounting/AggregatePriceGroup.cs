using System.Collections.Generic;
using System.Linq;

namespace StoxTax.Core.Accounting
{
    class AggregatePriceGroup : IPriceGroup
    {
        private readonly IEnumerable<IPriceGroup> priceGroups;

        public AggregatePriceGroup(IEnumerable<IPriceGroup> priceGroups)
        {
            this.priceGroups = priceGroups.ToArray();
        }

        public int Amount => priceGroups.Sum(g => g.Amount);

        public string Currency => priceGroups.First().Currency;

        public string DepotNumber => priceGroups.First().DepotNumber;

        public string Name => priceGroups.First().Name;

        public decimal StockPrice => priceGroups.Sum(g => g.StockPrice * g.Amount) / Amount;

        public decimal StockPriceOriginalCurrency => priceGroups.Sum(g => g.StockPriceOriginalCurrency * g.Amount) / Amount;

        public IPriceGroup CalculatePriceGroupAfterSell(int sellAmount)
        {
            return new PriceGroup(Name,
                                  DepotNumber,
                                  Amount - sellAmount,
                                  StockPrice,
                                  StockPriceOriginalCurrency,
                                  Currency);
        }
    }
}
