namespace StoxTax.Core
{
    class Price
    {
        public Price(decimal value, decimal valueOriginalCurrency, string currency)
        {
            Value = value;
            ValueOriginalCurrency = valueOriginalCurrency;
            Currency = currency;
        }

        public decimal Value { get; }
        public decimal ValueOriginalCurrency { get; }
        public string Currency { get; }
    }
}
