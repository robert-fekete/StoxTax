using StoxTax.Core.Accounting.InventoryEvents;

namespace StoxTax.Core.Accounting
{
    internal interface IInventoryVisitor
    {
        void Visit(StockBuyEvent stockBuyEvent);
        void Visit(StockSellEvent stockSellEvent);
    }
}