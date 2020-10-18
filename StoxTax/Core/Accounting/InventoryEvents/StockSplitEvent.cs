using System;

namespace StoxTax.Core.Accounting.InventoryEvents
{
    class StockSplitEvent : IInventoryEvent
    {
        public StockSplitEvent(DateTime splitDate, int from, int to)
        {
            From = from;
            To = to;
            TimeStamp = splitDate;
        }

        public DateTime TimeStamp { get; }
        public int From { get; }
        public int To { get; }

        public void Process(IInventoryVisitor visitor)
        {
            visitor.Visit(this);
        }
    }
}
