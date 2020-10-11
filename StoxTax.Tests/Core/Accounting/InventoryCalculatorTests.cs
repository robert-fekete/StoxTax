using AutoFixture;
using FluentAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using StoxTax.Core;
using StoxTax.Core.Accounting;
using StoxTax.Core.StockPrice;
using StoxTax.Tests.Utils;
using System;

namespace StoxTax.Tests.Core.Accounting
{
    [TestClass]
    public class InventoryCalculatorTests
    {
        private IFixture fixture;
        private string depot;
        private string name;
        private string currency;
        private decimal exchangeRate;

        [TestInitialize]
        public void Initialize()
        {
            fixture = new Fixture();
            depot = fixture.Create<string>();
            name = fixture.Create<string>();
            currency = fixture.Create<string>();
            exchangeRate = 6.73451M;

            var mapping = fixture.Freeze<Mock<IStockSymbolMapping>>();
            mapping.Setup(x => x.GetRealSymbol(It.IsAny<string>())).Returns<string>(s => s);
            fixture.Register(() => fixture.Create<Mock<IStockSymbolMapping>>().Object);
        }

        [TestMethod]
        public void GetCurrentInventory_WithSingleBuyTransaction()
        {
            var amount = fixture.Create<int>();
            var price = fixture.Create<decimal>();
            var transactions = new Transaction[]
            {
                CreateTransaction(amount, price, TransactionType.Buy, fixture.Create<DateTime>()),
            };
            var subjectUnderTest = fixture.Create<InventoryCalculator>();

            var actual = subjectUnderTest.GetCurrentInventory(transactions);

            actual.StockPrice.Value.Should().BeAround(price);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(price / exchangeRate);
            actual.Amount.Should().Be(amount);
        }

        [TestMethod]
        public void GetCurrentInventory_WithSingleBuyAndSellTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(250, 200, TransactionType.Sell, sellDate),
            };
            var subjectUnderTest = fixture.Create<InventoryCalculator>();

            var actual = subjectUnderTest.GetCurrentInventory(transactions);

            var expectedPrice = 300M;
            actual.StockPrice.Value.Should().BeAround(expectedPrice);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(expectedPrice / exchangeRate);
            actual.Amount.Should().Be(250);
        }

        [TestMethod]
        public void GetCurrentInventory_WithMultipleBuyAndCompleteSellTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-3)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-2)),
                CreateTransaction(500, 150, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(2000, 400M / 1.5M, TransactionType.Sell, sellDate)
            };
            var subjectUnderTest = fixture.Create<InventoryCalculator>();

            var actual = subjectUnderTest.GetCurrentInventory(transactions);

            actual.Should().BeNull();
        }

        [TestMethod]
        public void GetCurrentInventory_WithMultipleBuyAndPartialSellTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-3)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-2)),
                CreateTransaction(500, 150, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell, sellDate)
            };
            var subjectUnderTest = fixture.Create<InventoryCalculator>();

            var actual = subjectUnderTest.GetCurrentInventory(transactions);

            var expectedPrice = 212.5M;
            actual.StockPrice.Value.Should().BeAround(expectedPrice);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(expectedPrice / exchangeRate);
            actual.Amount.Should().Be(500);
        }

        [TestMethod]
        public void GetCurrentInventory_WithBuyAfterSellTransaction()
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
            var subjectUnderTest = fixture.Create<InventoryCalculator>();

            var actual = subjectUnderTest.GetCurrentInventory(transactions);

            var expectedPrice = 300M;
            actual.StockPrice.Value.Should().BeAround(expectedPrice);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(expectedPrice / exchangeRate);
            actual.Amount.Should().Be(1500);
        }

        [TestMethod]
        public void GetCurrentInventory_WithMultipleBuyAndMultipleSellTransaction()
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
            var subjectUnderTest = fixture.Create<InventoryCalculator>();

            var actual = subjectUnderTest.GetCurrentInventory(transactions);

            var expectedPrice = 300M;
            actual.StockPrice.Value.Should().BeAround(expectedPrice);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(expectedPrice / exchangeRate);
            actual.Amount.Should().Be(1000);
        }

        [TestMethod]
        public void GetCurrentInventory_WithDividendTransaction()
        {
            var sellDate = fixture.Create<DateTime>();
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-4)),
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-3)),
                CreateTransaction(1000, 20, TransactionType.Dividend, sellDate.AddDays(-2)),
                CreateTransaction(500, 150, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell, sellDate)
            };
            var subjectUnderTest = fixture.Create<InventoryCalculator>();

            var actual = subjectUnderTest.GetCurrentInventory(transactions);

            var expectedPrice = 212.5M;
            actual.StockPrice.Value.Should().BeAround(expectedPrice);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(expectedPrice / exchangeRate);
            actual.Amount.Should().Be(500);
        }

        [TestMethod]
        public void GetCurrentInventory_WithMultipleBuyAndMultipleSellTransaction_WithMixedOrder()
        {
            var sellDate = fixture.Create<DateTime>();
            var sellDate2 = sellDate.AddDays(10);
            var transactions = new Transaction[]
            {
                CreateTransaction(1000, 200, TransactionType.Buy, sellDate.AddDays(-2)),
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell, sellDate),
                CreateTransaction(1000, 340, TransactionType.Buy, sellDate.AddDays(1)),
                CreateTransaction(500, 180, TransactionType.Buy, sellDate.AddDays(-1)),
                CreateTransaction(500, 200, TransactionType.Sell, sellDate2),
                CreateTransaction(500, 300, TransactionType.Buy, sellDate.AddDays(-3)),
            };
            var subjectUnderTest = fixture.Create<InventoryCalculator>();

            var actual = subjectUnderTest.GetCurrentInventory(transactions);

            var expectedPrice = 300M;
            actual.StockPrice.Value.Should().BeAround(expectedPrice);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(expectedPrice / exchangeRate);
            actual.Amount.Should().Be(1000);
        }

        [TestMethod]
        public void GetCurrentInventory_PriceShouldntBeAffectedByPreviousBuys_WhenBuyAfterCompleteSell()
        {
            var date = fixture.Create<DateTime>();
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 100, TransactionType.Buy, date.AddDays(-3)),
                CreateTransaction(1000, 400, TransactionType.Buy, date.AddDays(-2)),
                CreateTransaction(1500, 350, TransactionType.Sell, date.AddDays(-1)),
                CreateTransaction(500, 400, TransactionType.Buy, date)
            };
            var subjectUnderTest = fixture.Create<InventoryCalculator>();

            var actual = subjectUnderTest.GetCurrentInventory(transactions);

            var expectedPrice = 400M;
            actual.StockPrice.Value.Should().BeAround(expectedPrice);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(expectedPrice / exchangeRate);
            actual.Amount.Should().Be(500);
        }

        private Transaction CreateTransaction(int amount, decimal price, TransactionType type, DateTime tradingTime)
        {
            var totalPrice = price * amount;
            var totalPriceOriginal = totalPrice / exchangeRate;
            return new Transaction(name,
                                   fixture.Create<string>(),
                                   type,
                                   fixture.Create<string>(),
                                   depot,
                                   fixture.Create<string>(),
                                   fixture.Create<string>(),
                                   fixture.Create<string>(),
                                   amount,
                                   tradingTime,
                                   fixture.Create<DateTime>(),
                                   price,
                                   exchangeRate,
                                   fixture.Create<decimal>(),
                                   fixture.Create<decimal>(),
                                   fixture.Create<decimal>(),
                                   totalPrice,
                                   fixture.Create<decimal>(),
                                   totalPriceOriginal,
                                   currency,
                                   fixture.Create<string>());
        }

    }
}
