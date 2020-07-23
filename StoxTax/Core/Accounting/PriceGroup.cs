namespace StoxTax.Core.Accounting
{
    class PriceGroup
    {
        public PriceGroup(int amount,
                          decimal totalPrice,
                          decimal totalPriceOriginalCurrency)
        {
            Amount = amount;
            TotalPrice = totalPrice;
            TotalPriceOriginalCurrency = totalPriceOriginalCurrency;
        }

        public int Amount { get; }
        public decimal TotalPrice { get; }
        public decimal TotalPriceOriginalCurrency { get; }

        public static PriceGroup FromTransaction(Transaction transaction)
        {
            return new PriceGroup(transaction.Amount,
                                  transaction.TotalPrice,
                                  transaction.TotalPriceOriginalCurrency);
        }
    }
}
