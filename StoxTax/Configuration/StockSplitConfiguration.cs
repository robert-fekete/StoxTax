using System;
using System.Collections.Generic;

namespace StoxTax.Configuration
{
    class StockSplitConfiguration
    {
        public IReadOnlyCollection<StockSplit>? StockSplits { get; set; }

        public class StockSplit
        {
            public string? IsinCode { get; set; }
            public DateTime SplitDate { get; set; }
            public int From { get; set; }
            public int To { get; set; }
        }
    }
}
