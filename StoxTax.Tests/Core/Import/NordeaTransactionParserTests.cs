using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using System.Globalization;
using System.IO;

namespace StoxTax.Core.Import.Tests
{
    [TestClass]
    public class NordeaTransactionParserTests
    {
        [TestMethod]
        [DeploymentItem("TestTransaction.txt", "TestData")]
        public void NormalTransactionTest()
        {
            var input = File.ReadAllText("TestData\\TestTransaction.txt");
            var subjectUnderTest = new NordeaTransactionParser(CultureInfo.GetCultureInfo("da-DK"));

            var transaction = subjectUnderTest.ParseTransaction(input);

            Assert.AreEqual(transaction.OrderNumber, "20200609033016");
            Assert.AreEqual(transaction.Type, TransactionType.Buy);
            Assert.AreEqual(transaction.AccountNumber, "6292749005");
            Assert.AreEqual(transaction.DepotNumber, "275712");
            Assert.AreEqual(transaction.Name, "Norwegian Air Shuttle");
            Assert.AreEqual(transaction.Symbol, "NORR");
            Assert.AreEqual(transaction.Amount, 639);
            Assert.AreEqual(transaction.IsinCode, "NO0010196140");
            Assert.AreEqual(transaction.StockExchange, "Oslo Bors");
            Assert.AreEqual(transaction.TradingTime, new DateTime(2020, 6, 9, 9, 58, 52));
            Assert.AreEqual(transaction.SettlementDate, new DateTime(2020, 6, 11));
            Assert.AreEqual(transaction.StockPrice, decimal.Parse("4.363"));
            Assert.AreEqual(transaction.ExchangeRate, decimal.Parse("0.710500"));
            Assert.AreEqual(transaction.Deductions, decimal.Parse("0"));
            Assert.AreEqual(transaction.MarketValue, decimal.Parse("1980.79"));
            Assert.AreEqual(transaction.MarketValueOriginalCurrency, decimal.Parse("2787.88"));
            Assert.AreEqual(transaction.Brokerage, decimal.Parse("29"));
            Assert.AreEqual(transaction.OtherExpenses, "-");
            Assert.AreEqual(transaction.TotalPrice, decimal.Parse("2009.79"));
            Assert.AreEqual(transaction.TotalPriceOriginalCurrency, decimal.Parse("2828.7"));
            Assert.AreEqual(transaction.OriginalCurrency, "NOK");
        }

        [TestMethod]
        [DeploymentItem("TestTransaction2.txt", "TestData")]
        public void NormalTransactionTest2()
        {
            var input = File.ReadAllText("TestData\\TestTransaction2.txt");
            var subjectUnderTest = new NordeaTransactionParser(CultureInfo.GetCultureInfo("da-DK"));

            var transaction = subjectUnderTest.ParseTransaction(input);

            Assert.AreEqual(transaction.OrderNumber, "20200401032756");
            Assert.AreEqual(transaction.Type, TransactionType.Sale);
            Assert.AreEqual(transaction.AccountNumber, "6292765825");
            Assert.AreEqual(transaction.DepotNumber, "681656");
            Assert.AreEqual(transaction.Name, "Boeing Co");
            Assert.AreEqual(transaction.Symbol, "BA");
            Assert.AreEqual(transaction.Amount, 10);
            Assert.AreEqual(transaction.IsinCode, "US0970231058");
            Assert.AreEqual(transaction.StockExchange, "New York");
            Assert.AreEqual(transaction.TradingTime, new DateTime(2020, 4, 1, 15, 33, 28));
            Assert.AreEqual(transaction.SettlementDate, new DateTime(2020, 4, 3));
            Assert.AreEqual(transaction.StockPrice, decimal.Parse("139.25"));
            Assert.AreEqual(transaction.ExchangeRate, decimal.Parse("6.817800"));
            Assert.AreEqual(transaction.Deductions, decimal.Parse("0"));
            Assert.AreEqual(transaction.MarketValue, decimal.Parse("9493.79"));
            Assert.AreEqual(transaction.MarketValueOriginalCurrency, decimal.Parse("1392.50"));
            Assert.AreEqual(transaction.Brokerage, decimal.Parse("18.95"));
            Assert.AreEqual(transaction.OtherExpenses, "-");
            Assert.AreEqual(transaction.TotalPrice, decimal.Parse("9474.84"));
            Assert.AreEqual(transaction.TotalPriceOriginalCurrency, decimal.Parse("1389.72"));
            Assert.AreEqual(transaction.OriginalCurrency, "USD");
        }

        [TestMethod]
        [DeploymentItem("DividendTransaction.txt", "TestData")]
        public void DividendTransactionTest()
        {
            var input = File.ReadAllText("TestData\\DividendTransaction.txt");
            var subjectUnderTest = new NordeaTransactionParser(CultureInfo.GetCultureInfo("da-DK"));

            var transaction = subjectUnderTest.ParseTransaction(input) as DividendTransaction;

            Assert.AreEqual(transaction.OrderNumber, "20200514071553");
            Assert.AreEqual(transaction.Type, TransactionType.Dividend);
            Assert.AreEqual(transaction.AccountNumber, "6292749005");
            Assert.AreEqual(transaction.DepotNumber, "275712");
            Assert.AreEqual(transaction.Name, "Apple Inc");
            Assert.AreEqual(transaction.Symbol, "AAPL");
            Assert.AreEqual(transaction.Amount, 8);
            Assert.AreEqual(transaction.IsinCode, "US0378331005");
            Assert.AreEqual(transaction.StockExchange, "Nasdaq");
            Assert.AreEqual(transaction.TradingTime, new DateTime(2020, 5, 9, 9, 25, 00));
            Assert.AreEqual(transaction.SettlementDate, new DateTime(2020, 5, 14));
            Assert.AreEqual(transaction.StockPrice, decimal.Parse("0.82"));
            Assert.AreEqual(transaction.ExchangeRate, decimal.Parse("6.862300"));
            Assert.AreEqual(transaction.Deductions, decimal.Parse("0"));
            Assert.AreEqual(transaction.MarketValue, decimal.Parse("0"));
            Assert.AreEqual(transaction.MarketValueOriginalCurrency, decimal.Parse("0"));
            Assert.AreEqual(transaction.Brokerage, decimal.Parse("0"));
            Assert.AreEqual(transaction.OtherExpenses, "");
            Assert.AreEqual(transaction.TotalPrice, decimal.Parse("38.29"));
            Assert.AreEqual(transaction.TotalPriceOriginalCurrency, decimal.Parse("5.58"));
            Assert.AreEqual(transaction.OriginalCurrency, "USD");
            Assert.AreEqual(transaction.InterestRate, decimal.Parse("45.02"));
            Assert.AreEqual(transaction.InterestRateOriginalCurrency, decimal.Parse("6.56"));
            Assert.AreEqual(transaction.TotalInterestDays, 0);
        }
    }
}