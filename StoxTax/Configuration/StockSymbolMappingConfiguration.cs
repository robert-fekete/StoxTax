using System.Collections.Generic;

namespace StoxTax.Configuration
{
    class StockSymbolMappingConfiguration
    {
        public IEnumerable<string>? Identicals { get; set; }
        public IEnumerable<MappingItem>? Mapping { get; set; }

        public class MappingItem
        {
            public string? From { get; set; }
            public string? To { get; set; }
        }
    }
}
