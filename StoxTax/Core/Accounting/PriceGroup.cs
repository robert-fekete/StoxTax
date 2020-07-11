using System.Data;

namespace StoxTax.Core.Accounting
{
    class PriceGroup : IPriceGroup
    {
        public PriceGroup(string name,
                          string depotNumber,
                          int amount,
                          decimal stockPrice,
                          decimal stockPriceOriginalCurrency,
                          string currency)
        {
            Name = name;
            DepotNumber = depotNumber;
            Amount = amount;
            StockPrice = stockPrice;
            StockPriceOriginalCurrency = stockPriceOriginalCurrency;
            Currency = currency;
        }

        public string Name { get; }
        public string DepotNumber { get; }
        public int Amount { get; }
        public decimal StockPrice { get; }
        public decimal StockPriceOriginalCurrency { get; }
        public string Currency { get; }

        public static IPriceGroup FromTransaction(Transaction transaction)
        {
            return new PriceGroup(transaction.Name,
                                  transaction.DepotNumber,
                                  transaction.Amount,
                                  transaction.TotalPrice / transaction.Amount,
                                  transaction.TotalPriceOriginalCurrency / transaction.Amount,
                                  transaction.OriginalCurrency);
        }
    }
}
