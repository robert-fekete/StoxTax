using StoxTax.Core;
using System;

namespace StoxTax.Core.Accounting
{
    class InventoryItem
    {
        public InventoryItem(string name,
                             string depotNumber,
                             int amount,
                             string symbol,
                             string stockExchange,
                             Price stockPrice)
        {
            Name = name;
            DepotNumber = depotNumber;
            Amount = amount;
            Symbol = symbol;
            StockExchange = stockExchange;
            StockPrice = stockPrice;
        }

        public string Name { get; }
        public string DepotNumber { get; }
        public int Amount { get; }
        public string Symbol { get; }
        public string StockExchange { get; }
        public Price StockPrice { get; }

        internal static InventoryItem FromTransaction(Transaction transaction, string stockSymbol, int amount, decimal stockPrice, decimal stockPriceOriginalCurrency)
        {
            return new InventoryItem(transaction.Name,
                                     transaction.DepotNumber,
                                     amount,
                                     stockSymbol,
                                     transaction.StockExchange,
                                     new Price(stockPrice, stockPriceOriginalCurrency, transaction.OriginalCurrency));
        }
    }
}