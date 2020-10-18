using StoxTax.Configuration;
using StoxTax.Core.Accounting.InventoryEvents;
using System.Collections.Generic;
using System.Linq;

namespace StoxTax.Core.Accounting
{
    class StockSplitProvider
    {
        private readonly Dictionary<string, List<IInventoryEvent>> splits;

        public StockSplitProvider(StockSplitConfiguration configuration)
        {
            splits = Initialize(configuration);
        }

        public IReadOnlyCollection<IInventoryEvent> GetStockSplits(string isinCode)
        {
            if (splits.ContainsKey(isinCode))
            {
                return splits[isinCode];
            }
            return new IInventoryEvent[0];
        }

        private Dictionary<string, List<IInventoryEvent>> Initialize(StockSplitConfiguration configuration)
        {
            var isinGrouping = configuration.StockSplits.GroupBy(s => s.IsinCode);

            var splits = new Dictionary<string, List<IInventoryEvent>>();
            foreach(var group in isinGrouping)
            {
                var tempSplits = new List<IInventoryEvent>();
                foreach(var split in group.OrderBy(s => s.SplitDate))
                {
                    tempSplits.Add(new StockSplitEvent(split.SplitDate, split.From, split.To));
                }
                splits[group.Key] = tempSplits;
            }

            return splits;
        }
    }
}
