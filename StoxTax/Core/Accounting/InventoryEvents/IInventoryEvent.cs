using System;

namespace StoxTax.Core.Accounting.InventoryEvents
{
    interface IInventoryEvent
    {
        DateTime TimeStamp { get; }
        void Process(IInventoryVisitor visitor);
    }
}
