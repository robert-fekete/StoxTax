using AutoFixture;
using Common.Database;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using StoxTax.Core;
using StoxTax.Core.Accounting;
using StoxTax.Core.StockPrice;
using StoxTax.Tests.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.Tests.Core.Accounting
{
    [TestClass]
    public class SalesCalculatorTests
    {
        private IFixture fixture;
        private string isinCode;
        private string depot;
        private IReadOnlyCollection<Transaction> transactions;

        [TestInitialize]
        public void Initialize()
        {
            fixture = new Fixture();
            depot = fixture.Create<string>();
            isinCode = fixture.Create<string>();

            var mapping = fixture.Freeze<Mock<IStockSymbolMapping>>();
            mapping.Setup(x => x.GetRealSymbol(It.IsAny<string>())).Returns<string>(s => s);
            fixture.Register(() => fixture.Create<Mock<IStockSymbolMapping>>().Object);

            var transactionComponent = fixture.Freeze<Mock<IDatabaseComponent<Transaction>>>();
            transactionComponent.Setup(x => x.GetAllItemsAsync(It.IsAny<CancellationToken>()))
                                .Returns<CancellationToken>(_ => Task.FromResult(transactions));
            fixture.Register(() => fixture.Create<Mock<IDatabaseComponent<Transaction>>>().Object);
        }

        [TestMethod]
        public async Task GetSales_WithSingleBuyTransaction()
        {
            var amount = fixture.Create<int>();
            var price = fixture.Create<decimal>();
            transactions = new Transaction[]
            {
                CreateTransaction(amount, price, TransactionType.Buy, fixture.Create<DateTime>()),
            };
            var subjectUnderTest = fixture.Create<AccountingProvider>();

            var actual = await subjectUnderTest.CalculateSalesAsync(CancellationToken.None);

            var expected = new SalesItem[0];
            actual.Should().BeEquivalentTo(expected);
        }

        [TestMethod]
        public async Task GetSales_WithSingleBuyAndSellTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(250, 200, TransactionType.Sell, sellDate),
            };
            var subjectUnderTest = fixture.Create<AccountingProvider>();

            var actual = (await subjectUnderTest.CalculateSalesAsync(CancellationToken.None)).Select(i => (i.TradingTime, i.Value));

            var expected = new[]
            {
                (sellDate, -25000M)
            };

            actual.ShouldBeEquivalentTo(expected);
        }

        [TestMethod]
        public async Task GetSales_WithMultipleBuyAndCompleteSellTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-3)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-2)),
                CreateTransaction(500, 150, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(2000, 400M / 1.5M, TransactionType.Sell, sellDate)
            };
            var subjectUnderTest = fixture.Create<AccountingProvider>();

            var actual = (await subjectUnderTest.CalculateSalesAsync(CancellationToken.None)).Select(i => (i.TradingTime, i.Value));

            var expected = new[]
            {
                (sellDate, 108333.33333333333333M)
            };

            actual.ShouldBeEquivalentTo(expected);
        }

        [TestMethod]
        public async Task GetSales_WithMultipleBuyAndPartialSellTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-3)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-2)),
                CreateTransaction(500, 150, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell, sellDate)
            };
            var subjectUnderTest = fixture.Create<AccountingProvider>();

            var actual = (await subjectUnderTest.CalculateSalesAsync(CancellationToken.None)).Select(i => (i.TradingTime, i.Value));

            var expected = new[]
            {
                (sellDate, 81250M)
            };

            actual.ShouldBeEquivalentTo(expected);
        }

        [TestMethod]
        public async Task GetSales_WithBuyAfterSellTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-3)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-2)),
                CreateTransaction(500, 180, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell, sellDate),
                CreateTransaction(1000, 340, TransactionType.Buy, sellDate.AddDays(1))
            };
            var subjectUnderTest = fixture.Create<AccountingProvider>();

            var actual = (await subjectUnderTest.CalculateSalesAsync(CancellationToken.None)).Select(i => (i.TradingTime, i.Value));

            var expected = new[]
            {
                (sellDate, 70000M)
            };

            actual.ShouldBeEquivalentTo(expected);
        }

        [TestMethod]
        public async Task GetSales_WithMultipleBuyAndMultipleSellTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            var sellDate2 = sellDate.AddDays(10);
            transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-3)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-2)),
                CreateTransaction(500, 180, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell, sellDate),
                CreateTransaction(1000, 340, TransactionType.Buy, sellDate.AddDays(1)),
                CreateTransaction(500, 200, TransactionType.Sell, sellDate2),
            };
            var subjectUnderTest = fixture.Create<AccountingProvider>();

            var actual = (await subjectUnderTest.CalculateSalesAsync(CancellationToken.None)).Select(i => (i.TradingTime, i.Value));

            var expected = new[]
            {
                (sellDate, 70000M),
                (sellDate2, -50000M),
            };

            actual.ShouldBeEquivalentTo(expected);
        }

        [TestMethod]
        public async Task GetSales_WithDividendTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-4)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-3)),
                CreateTransaction(1000, 20, TransactionType.Dividend, sellDate.AddDays(-2)),
                CreateTransaction(500, 150, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(2000, 400M / 1.5M, TransactionType.Sell, sellDate)
            };
            var subjectUnderTest = fixture.Create<AccountingProvider>();

            var actual = (await subjectUnderTest.CalculateSalesAsync(CancellationToken.None)).Select(i => (i.TradingTime, i.Value));

            var expected = new[]
            {
                (sellDate, 108333.33333333333333M)
            };

            actual.ShouldBeEquivalentTo(expected);
        }

        [TestMethod]
        public async Task GetSales_WithMultipleBuyAndMultipleSellTransaction_WithMixedOrder()
        {
            var sellDate = fixture.Create<DateTime>();
            var sellDate2 = sellDate.AddDays(10);
            transactions = new Transaction[]
            {
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell, sellDate),
                CreateTransaction(500, 180, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-2)),
                CreateTransaction(500, 200, TransactionType.Sell, sellDate2),
                CreateTransaction(1000, 340, TransactionType.Buy, sellDate.AddDays(1)),
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-3)),
            };
            var subjectUnderTest = fixture.Create<AccountingProvider>();

            var actual = (await subjectUnderTest.CalculateSalesAsync(CancellationToken.None)).Select(i => (i.TradingTime, i.Value));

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
                                   depot,
                                   fixture.Create<string>(),
                                   isinCode,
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
