namespace StoxTax.Core.StockPrice
{
    interface IStockSymbolMapping
    {
        string GetRealSymbol(string symbol);
    }
}