using System;

namespace StoxTax.Core.Accounting
{
    class PriceGroup
    {
        private decimal totalPrice = 0;
        private decimal totalPriceOriginalCurrency = 0;

        public decimal StockPrice => totalPrice / Amount;
        public int Amount { get; private set; } = 0;

        internal void Add(int amount, decimal addPrice, decimal addPriceOriginalCurrency)
        {
            Amount += amount;
            totalPrice += addPrice;
            totalPriceOriginalCurrency += addPriceOriginalCurrency;
        }

        internal void Remove(int sellAmount)
        {
            var newAmount = Amount - sellAmount;
            decimal keptRatio = ((decimal)newAmount) / Amount;
            totalPrice *= keptRatio;
            totalPriceOriginalCurrency *= keptRatio;
            Amount = newAmount;
        }

        internal void Split(int from, int to)
        {
            if ((Amount % from) != 0)
            {
                throw new InvalidOperationException($"Don't know how to split stocks in this ratio. {to}-to-{from}");
            }

            var newAmount = Amount / from * to;
            Amount = newAmount;
        }

        internal Price ToStockPrice(string currency)
        {
            if (Amount == 0)
            {
                return new Price(0, 0, currency);
            }
            else
            {
                return new Price(totalPrice / Amount, totalPriceOriginalCurrency / Amount, currency);
            }
        }
    }
}
