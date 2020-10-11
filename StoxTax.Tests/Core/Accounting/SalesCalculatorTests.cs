using AutoFixture;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using StoxTax.Core;
using StoxTax.Core.Accounting;
using StoxTax.Core.StockPrice;
using StoxTax.Tests.Utils;
using StoxTax.View.Sales;
using System;
using System.Linq;

namespace StoxTax.Tests.Core.Accounting
{
    [TestClass]
    public class SalesCalculatorTests
    {
        private IFixture fixture;

        [TestInitialize]
        public void Initialize()
        {
            fixture = new Fixture();

            var mapping = fixture.Freeze<Mock<IStockSymbolMapping>>();
            mapping.Setup(x => x.GetRealSymbol(It.IsAny<string>())).Returns<string>(s => s);
            fixture.Register(() => fixture.Create<Mock<IStockSymbolMapping>>().Object);
        }

        [TestMethod]
        public void GetSales_WithSingleBuyTransaction()
        {
            var amount = fixture.Create<int>();
            var price = fixture.Create<decimal>();
            var transactions = new Transaction[]
            {
                CreateTransaction(amount, price, TransactionType.Buy, fixture.Create<DateTime>()),
            };
            var subjectUnderTest = fixture.Create<SalesCalculator>();

            var actual = subjectUnderTest.GetSales(transactions);

            var expected = new SalesItem[0];
            actual.Should().BeEquivalentTo(expected);
        }

        [TestMethod]
        public void GetSales_WithSingleBuyAndSellTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(250, 200, TransactionType.Sell, sellDate),
            };
            var subjectUnderTest = fixture.Create<SalesCalculator>();

            var actual = subjectUnderTest.GetSales(transactions).Select(i => (i.TradingTime, i.Value));

            var expected = new[]
            {
                (sellDate, -25000M)
            };

            actual.ShouldBeEquivalentTo(expected);
        }

        [TestMethod]
        public void GetSales_WithMultipleBuyAndCompleteSellTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-3)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-2)),
                CreateTransaction(500, 150, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(2000, 400M / 1.5M, TransactionType.Sell, sellDate)
            };
            var subjectUnderTest = fixture.Create<SalesCalculator>();

            var actual = subjectUnderTest.GetSales(transactions).Select(i => (i.TradingTime, i.Value));

            var expected = new[]
            {
                (sellDate, 108333.33333333333333M)
            };

            actual.ShouldBeEquivalentTo(expected);
        }

        [TestMethod]
        public void GetSales_WithMultipleBuyAndPartialSellTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-3)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-2)),
                CreateTransaction(500, 150, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell, sellDate)
            };
            var subjectUnderTest = fixture.Create<SalesCalculator>();

            var actual = subjectUnderTest.GetSales(transactions).Select(i => (i.TradingTime, i.Value));

            var expected = new[]
            {
                (sellDate, 81250M)
            };

            actual.ShouldBeEquivalentTo(expected);
        }

        [TestMethod]
        public void GetSales_WithBuyAfterSellTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-3)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-2)),
                CreateTransaction(500, 180, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell, sellDate),
                CreateTransaction(1000, 340, TransactionType.Buy, sellDate.AddDays(1))
            };
            var subjectUnderTest = fixture.Create<SalesCalculator>();

            var actual = subjectUnderTest.GetSales(transactions).Select(i => (i.TradingTime, i.Value));

            var expected = new[]
            {
                (sellDate, 70000M)
            };

            actual.ShouldBeEquivalentTo(expected);
        }

        [TestMethod]
        public void GetSales_WithMultipleBuyAndMultipleSellTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            var sellDate2 = sellDate.AddDays(10);
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-3)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-2)),
                CreateTransaction(500, 180, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell, sellDate),
                CreateTransaction(1000, 340, TransactionType.Buy, sellDate.AddDays(1)),
                CreateTransaction(500, 200, TransactionType.Sell, sellDate2),
            };
            var subjectUnderTest = fixture.Create<SalesCalculator>();

            var actual = subjectUnderTest.GetSales(transactions).Select(i => (i.TradingTime, i.Value));

            var expected = new[]
            {
                (sellDate, 70000M),
                (sellDate2, -50000M),
            };

            actual.ShouldBeEquivalentTo(expected);
        }

        [TestMethod]
        public void GetSales_WithDividendTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-4)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-3)),
                CreateTransaction(1000, 20, TransactionType.Dividend, sellDate.AddDays(-2)),
                CreateTransaction(500, 150, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(2000, 400M / 1.5M, TransactionType.Sell, sellDate)
            };
            var subjectUnderTest = fixture.Create<SalesCalculator>();

            var actual = subjectUnderTest.GetSales(transactions).Select(i => (i.TradingTime, i.Value));

            var expected = new[]
            {
                (sellDate, 108333.33333333333333M)
            };

            actual.ShouldBeEquivalentTo(expected);
        }

        [TestMethod]
        public void GetSales_WithMultipleBuyAndMultipleSellTransaction_WithMixedOrder()
        {
            var sellDate = fixture.Create<DateTime>();
            var sellDate2 = sellDate.AddDays(10);
            var transactions = new Transaction[]
            {
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell, sellDate),
                CreateTransaction(500, 180, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-2)),
                CreateTransaction(500, 200, TransactionType.Sell, sellDate2),
                CreateTransaction(1000, 340, TransactionType.Buy, sellDate.AddDays(1)),
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-3)),
            };
            var subjectUnderTest = fixture.Create<SalesCalculator>();

            var actual = subjectUnderTest.GetSales(transactions).Select(i => (i.TradingTime, i.Value));

            var expected = new[]
            {
                (sellDate, 70000M),
                (sellDate2, -50000M),
            };

            actual.ShouldBeEquivalentTo(expected);
        }

        private Transaction CreateTransaction(int amount, decimal price, TransactionType type, DateTime date)
        {
            var totalPrice = price * amount;
            return new Transaction(fixture.Create<string>(),
                                   fixture.Create<string>(),
                                   type,
                                   fixture.Create<string>(),
                                   fixture.Create<string>(),
                                   fixture.Create<string>(),
                                   fixture.Create<string>(),
                                   fixture.Create<string>(),
                                   amount,
                                   date,
                                   fixture.Create<DateTime>(),
                                   price,
                                   fixture.Create<decimal>(),
                                   fixture.Create<decimal>(),
                                   fixture.Create<decimal>(),
                                   fixture.Create<decimal>(),
                                   totalPrice,
                                   fixture.Create<decimal>(),
                                   fixture.Create<decimal>(),
                                   fixture.Create<string>(),
                                   fixture.Create<string>());
        }
    }
}
