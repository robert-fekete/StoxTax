namespace StoxTax.Core.Accounting
{
    /// <summary>
    /// Price group is a list of transactions since the last sell
    /// The current value of the stock is the weighted average of
    /// the transactions in the group
    /// </summary>
    interface IPriceGroup
    {
        int Amount { get; }
        string Currency { get; }
        string DepotNumber { get; }
        string Name { get; }
        decimal StockPrice { get; }
        decimal StockPriceOriginalCurrency { get; }
    }
}