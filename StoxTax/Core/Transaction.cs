namespace StoxTax.Core
{
    class Transaction
    {
        public Transaction(string name, decimal marketValue, decimal totalPrice)
        {
            Name = name;
            MarketValue = marketValue;
            TotalPrice = totalPrice;
        }

        public string Name { get; }

        public decimal MarketValue { get; }

        public decimal TotalPrice { get; }
    }
}
