using AutoFixture;
using FluentAssertions;
using FluentAssertions.Numeric;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using StoxTax.Core;
using StoxTax.Core.Accounting;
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
        }

        [TestMethod]
        public void GetCurrentInventory_WithSingleBuyTransaction()
        {
            var amount = fixture.Create<int>();
            var price = fixture.Create<decimal>();
            var transactions = new Transaction[]
            {
                CreateTransaction(amount, price, TransactionType.Buy),
            };
            var subjectUnderTest = new InventoryCalculator();

            var actual = subjectUnderTest.GetCurrentInventory(depot, name, transactions);

            actual.StockPrice.Value.Should().BeAround(price);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(price / exchangeRate);
            actual.Amount.Should().Be(amount);
        }

        [TestMethod]
        public void GetCurrentInventory_WithSingleBuyAndSellTransaction()
        {
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy),
                CreateTransaction(250, 200, TransactionType.Sell),
            };
            var subjectUnderTest = new InventoryCalculator();

            var actual = subjectUnderTest.GetCurrentInventory(depot, name, transactions);

            var expectedPrice = 300M;
            actual.StockPrice.Value.Should().BeAround(expectedPrice);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(expectedPrice / exchangeRate);
            actual.Amount.Should().Be(250);
        }

        [TestMethod]
        public void GetCurrentInventory_WithMultipleBuyAndCompleteSellTransaction()
        {
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy),
                CreateTransaction(1000, 200, TransactionType.Buy),
                CreateTransaction(500, 150, TransactionType.Buy),
                CreateTransaction(2000, 400M / 1.5M, TransactionType.Sell)
            };
            var subjectUnderTest = new InventoryCalculator();

            var actual = subjectUnderTest.GetCurrentInventory(depot, name, transactions);

            actual.Amount.Should().Be(0);
        }

        [TestMethod]
        public void GetCurrentInventory_WithMultipleBuyAndPartialSellTransaction()
        {
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy),
                CreateTransaction(1000, 200, TransactionType.Buy),
                CreateTransaction(500, 150, TransactionType.Buy),
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell)
            };
            var subjectUnderTest = new InventoryCalculator();

            var actual = subjectUnderTest.GetCurrentInventory(depot, name, transactions);

            var expectedPrice = 212.5M;
            actual.StockPrice.Value.Should().BeAround(expectedPrice);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(expectedPrice / exchangeRate);
            actual.Amount.Should().Be(500);
        }

        [TestMethod]
        public void GetCurrentInventory_WithBuyAfterSellTransaction()
        {
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy),
                CreateTransaction(1000, 200, TransactionType.Buy),
                CreateTransaction(500, 180, TransactionType.Buy),
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell),
                CreateTransaction(1000, 340, TransactionType.Buy)
            };
            var subjectUnderTest = new InventoryCalculator();

            var actual = subjectUnderTest.GetCurrentInventory(depot, name, transactions);

            var expectedPrice = 300M;
            actual.StockPrice.Value.Should().BeAround(expectedPrice);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(expectedPrice / exchangeRate);
            actual.Amount.Should().Be(1500);
        }

        [TestMethod]
        public void GetCurrentInventory_WithMultipleBuyAndMultipleSellTransaction()
        {
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy),
                CreateTransaction(1000, 200, TransactionType.Buy),
                CreateTransaction(500, 180, TransactionType.Buy),
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell),
                CreateTransaction(1000, 340, TransactionType.Buy),
                CreateTransaction(500, 200, TransactionType.Sell),
            };
            var subjectUnderTest = new InventoryCalculator();

            var actual = subjectUnderTest.GetCurrentInventory(depot, name, transactions);

            var expectedPrice = 300M;
            actual.StockPrice.Value.Should().BeAround(expectedPrice);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(expectedPrice / exchangeRate);
            actual.Amount.Should().Be(1000);
        }

        [TestMethod]
        public void GetCurrentInventory_WithDividendTransaction()
        {
            var transactions = new Transaction[]
            {
                CreateTransaction(500, 300, TransactionType.Buy),
                CreateTransaction(1000, 200, TransactionType.Buy),
                CreateTransaction(1000, 20, TransactionType.Dividend),
                CreateTransaction(500, 150, TransactionType.Buy),
                CreateTransaction(1500, 400M / 1.5M, TransactionType.Sell)
            };
            var subjectUnderTest = new InventoryCalculator();

            var actual = subjectUnderTest.GetCurrentInventory(depot, name, transactions);

            var expectedPrice = 212.5M;
            actual.StockPrice.Value.Should().BeAround(expectedPrice);
            actual.StockPrice.ValueOriginalCurrency.Should().BeAround(expectedPrice / exchangeRate);
            actual.Amount.Should().Be(500);
        }

        private Transaction CreateTransaction(int amount, decimal price, TransactionType type)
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
                                   fixture.Create<DateTime>(),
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

    public static class Extensions 
    { 
        public static void BeAround(this NumericAssertions<decimal> a, decimal i)
        {
            if (decimal.Round((decimal)a.Subject, 10) != decimal.Round(i, 10))
            {
                Assert.Fail($"{a.Subject} should be {i}");
            }
        }
    }
}
