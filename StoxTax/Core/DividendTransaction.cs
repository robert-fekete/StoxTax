using System;

namespace StoxTax.Core
{
    class DividendTransaction : Transaction
    {
        public DividendTransaction(string name,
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
                                   string otherExpenses,
                                   decimal interestRate,
                                   decimal interestRateOriginalCurrency,
                                   int totalInterestDays) 
            : base(name,
                   orderNumber,
                   type,
                   accountNumber,
                   depotNumber,
                   symbol,
                   isinCode,
                   stockExchange,
                   amount,
                   tradingTime,
                   settlementDate,
                   stockPrice,
                   exchangeRate,
                   deductions,
                   marketValue,
                   brokerage,
                   totalPrice,
                   marketValueOriginalCurrency,
                   totalPriceOriginalCurrency,
                   originalCurrency,
                   otherExpenses)
        {
            InterestRate = interestRate;
            InterestRateOriginalCurrency = interestRateOriginalCurrency;
            TotalInterestDays = totalInterestDays;
        }

        public decimal InterestRate { get; }
        public decimal InterestRateOriginalCurrency { get; }
        public int TotalInterestDays { get; }
    }
}
