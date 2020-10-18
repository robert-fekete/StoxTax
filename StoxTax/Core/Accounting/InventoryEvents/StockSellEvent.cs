using System;

namespace StoxTax.Core.Accounting.InventoryEvents
{
    class StockSellEvent : IInventoryEvent
    {
        public StockSellEvent(int amount, decimal totalTradingValue, DateTime tradingTime)
        {
            Amount = amount;
            TotalTradingValue = totalTradingValue;
            TimeStamp = tradingTime;
        }

        public int Amount { get; }
        public decimal TotalTradingValue { get; }
        public DateTime TimeStamp { get; }

        public void Process(IInventoryVisitor visitor)
        {
            visitor.Visit(this);
        }

        public static StockSellEvent FromTransaction(Transaction transaction)
        {
            return new StockSellEvent(transaction.Amount,
                                      transaction.TotalPrice,
                                      transaction.TradingTime);
        }
    }
}
