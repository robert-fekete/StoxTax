using System;

namespace StoxTax.Core
{
    class Transaction
    {
        public Transaction(string name,
                           string orderNumber,
                           TransactionType type,
                           string accountNumber,
                           string depotNumber,
                           string symbol,
                           string isinCode,
                           string stockExchange,
                           int amount,
                           DateTime tradingTime,
                           DateTime settlementDate,
                           decimal stockPrice,
                           decimal exchangeRate,
                           decimal deductions,
                           decimal marketValue,
                           decimal brokerage,
                           decimal totalPrice,
                           decimal marketValueOriginalCurrency,
                           decimal totalPriceOriginalCurrency,
                           string originalCurrency,
                           string otherExpenses)
        {
            Name = name;
            OrderNumber = orderNumber;
            Type = type;
            AccountNumber = accountNumber;
            DepotNumber = depotNumber;
            Symbol = symbol;
            IsinCode = isinCode;
            StockExchange = stockExchange;
            Amount = amount;
            TradingTime = tradingTime;
            SettlementDate = settlementDate;
            StockPrice = stockPrice;
            ExchangeRate = exchangeRate;
            Deductions = deductions;
            MarketValue = marketValue;
            Brokerage = brokerage;
            TotalPrice = totalPrice;
            MarketValueOriginalCurrency = marketValueOriginalCurrency;
            TotalPriceOriginalCurrency = totalPriceOriginalCurrency;
            OriginalCurrency = originalCurrency;
            OtherExpenses = otherExpenses;
        }

        public string Name { get; }
        public string OrderNumber { get; }
        public TransactionType Type { get; }
        public string AccountNumber { get; }
        public string DepotNumber { get; }
        public string Symbol { get; }
        public string IsinCode { get; }
        public string StockExchange { get; }
        public int Amount { get; }
        public DateTime TradingTime { get; }
        public DateTime SettlementDate { get; }
        public decimal StockPrice { get; }
        public decimal ExchangeRate { get; }
        public decimal Deductions { get; }
        public decimal MarketValue { get; }
        public decimal Brokerage { get; }
        public decimal TotalPrice { get; }
        public decimal MarketValueOriginalCurrency { get; }
        public decimal TotalPriceOriginalCurrency { get; }
        public string OriginalCurrency { get; }
        public string OtherExpenses { get; }
    }
}
