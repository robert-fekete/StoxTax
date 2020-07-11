namespace StoxTax.Core
{
    class Price
    {
        private readonly string currency;

        public Price(decimal value, decimal valueOriginalCurrency, string currency)
        {
            Value = value;
            ValueOriginalCurrency = valueOriginalCurrency;
            this.currency = currency;
        }

        public decimal Value { get; }
        public decimal ValueOriginalCurrency { get; }
        public string DisplayValue => $"{Value:0.00} DKK";
        public string DisplayValueOriginalCurrency => $"{ValueOriginalCurrency:0.00} {currency}";
    }
}
