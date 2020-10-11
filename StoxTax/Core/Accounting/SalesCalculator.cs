using StoxTax.View.Sales;
using System.Collections.Generic;

namespace StoxTax.Core.Accounting
{
    class SalesCalculator
    {
        private readonly TransactionAggregator aggregator;

        public SalesCalculator(TransactionAggregator aggregator)
        {
            this.aggregator = aggregator;
        }

        public IReadOnlyCollection<SalesItem> GetSales(IEnumerable<Transaction> transactions)
        {
            (_, var saleItems) = aggregator.Aggregate(transactions);

            return saleItems;
        }
    }
}
