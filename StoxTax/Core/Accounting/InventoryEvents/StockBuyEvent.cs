using System;
using System.Collections.Generic;
using System.Text;

namespace StoxTax.Core.Accounting.InventoryEvents
{
    class StockBuyEvent : IInventoryEvent
    {
        public StockBuyEvent(int amount, decimal totalPrice, decimal totalPriceOriginalCurrency, DateTime tradingTime)
        {
            Amount = amount;
            TotalPrice = totalPrice;
            TotalPriceOriginalCurrency = totalPriceOriginalCurrency;
            TimeStamp = tradingTime;
        }

        public DateTime TimeStamp { get; }
        public int Amount { get; }
        public decimal TotalPrice { get; }
        public decimal TotalPriceOriginalCurrency { get; }

        public void Process(IInventoryVisitor visitor)
        {
            visitor.Visit(this);
        }

        public static StockBuyEvent FromTransaction(Transaction transaction)
        {
            return new StockBuyEvent(transaction.Amount,
                                     transaction.TotalPrice,
                                     transaction.TotalPriceOriginalCurrency,
                                     transaction.TradingTime);
        }
    }
}
