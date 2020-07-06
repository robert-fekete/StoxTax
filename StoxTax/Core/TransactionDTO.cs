using System;

namespace StoxTax.Core
{
    class TransactionDTO
    {
        public string Name { get; set; } = string.Empty;
        public string OrderNumber { get; set; } = string.Empty;
        public TransactionType Type { get; set; }
        public string AccountNumber { get; set; } = string.Empty;
        public string DepotNumber { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        public string IsinCode { get; set; } = string.Empty;
        public string StockExchange { get; set; } = string.Empty;
        public int Amount { get; set; }
        public DateTime TradingTime { get; set; }
        public DateTime SettlementDate { get; set; }
        public decimal StockPrice { get; set; }
        public decimal ExchangeRate { get; set; }
        public decimal Deductions { get; set; }


        public decimal MarketValue { get; set; }
        public decimal Brokerage { get; set; }
        public decimal TotalPrice { get; set; }

        public decimal MarketValueOriginalCurrency { get; set; }

        public decimal TotalPriceOriginalCurrency { get; set; }
        public string OriginalCurrency { get; set; } = string.Empty;
        public string OtherExpenses { get; set; } = string.Empty;
        public decimal InterestRate { get; set; }
        public decimal InterestRateOriginalCurrency { get; set; }
        public int TotalInterestDays { get; set; }

        internal Transaction ToTransaction()
        {
            if (Type == TransactionType.Buy || Type == TransactionType.Sale)
            {
                return new Transaction(Name,
                                       OrderNumber,
                                       Type,
                                       AccountNumber,
                                       DepotNumber,
                                       Symbol,
                                       IsinCode,
                                       StockExchange,
                                       Amount,
                                       TradingTime,
                                       SettlementDate,
                                       StockPrice,
                                       ExchangeRate,
                                       Deductions,
                                       MarketValue,
                                       Brokerage,
                                       TotalPrice,
                                       MarketValueOriginalCurrency,
                                       TotalPriceOriginalCurrency,
                                       OriginalCurrency,
                                       OtherExpenses);
            }
            else if(Type == TransactionType.Dividend)
            {
                return new DividendTransaction(Name,
                                               OrderNumber,
                                               Type,
                                               AccountNumber,
                                               DepotNumber,
                                               Symbol,
                                               IsinCode,
                                               StockExchange,
                                               Amount,
                                               TradingTime,
                                               SettlementDate,
                                               StockPrice,
                                               ExchangeRate,
                                               Deductions,
                                               MarketValue,
                                               Brokerage,
                                               TotalPrice,
                                               MarketValueOriginalCurrency,
                                               TotalPriceOriginalCurrency,
                                               OriginalCurrency,
                                               OtherExpenses,
                                               InterestRate,
                                               InterestRateOriginalCurrency,
                                               TotalInterestDays);
            }
            else
            {
                throw new InvalidOperationException($"Invalid transaction type {Type}");
            }
        }
    }
}
