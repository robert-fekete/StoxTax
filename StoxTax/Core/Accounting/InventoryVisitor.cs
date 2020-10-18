using StoxTax.Core.Accounting.InventoryEvents;
using System;
using System.Collections.Generic;

namespace StoxTax.Core.Accounting
{
    class InventoryVisitor : IInventoryVisitor
    {
        private readonly string name;
        private readonly string depotNumber;
        private readonly PriceGroup priceGroup = new PriceGroup();

        internal List<SalesItem> Sales { get; } = new List<SalesItem>();

        public InventoryVisitor(string name, string depotNumber)
        {
            this.name = name;
            this.depotNumber = depotNumber;
        }

        public void Visit(StockBuyEvent stockBuyEvent)
        {
            priceGroup.Add(stockBuyEvent.Amount, stockBuyEvent.TotalPrice, stockBuyEvent.TotalPriceOriginalCurrency);
        }

        public void Visit(StockSellEvent stockSellEvent)
        {
            if (priceGroup.Amount - stockSellEvent.Amount < 0)
            {
                throw new InvalidOperationException("Invalid sell: Inventory item goes below zero");
            }

            var salesItem = CalculateSalesItem(priceGroup.StockPrice,
                                               stockSellEvent.Amount,
                                               stockSellEvent.TotalTradingValue,
                                               stockSellEvent.TimeStamp);
            Sales.Add(salesItem);
            priceGroup.Remove(stockSellEvent.Amount);
        }

        public void Visit(StockSplitEvent stockSplitEvent)
        {
            priceGroup.Split(stockSplitEvent.From, stockSplitEvent.To);
        }

        public InventoryItem CreateInventoryItem(string stockSymbol, string currency)
        {
            var stockPrice = priceGroup.ToStockPrice(currency);
            return new InventoryItem(name, depotNumber, priceGroup.Amount, stockSymbol, stockPrice);
        }

        private SalesItem CalculateSalesItem(decimal currentStockPrice, int amount, decimal totalTradingValue, DateTime tradingTime)
        {
            var profit = totalTradingValue - currentStockPrice * amount;
            var salesItem = new SalesItem(name,
                                          depotNumber,
                                          tradingTime,
                                          profit);
            return salesItem;
        }
    }
}
