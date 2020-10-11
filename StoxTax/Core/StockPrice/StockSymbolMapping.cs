using StoxTax.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;

namespace StoxTax.Core.StockPrice
{
    class StockSymbolMapping : IStockSymbolMapping
    {
        private IReadOnlyCollection<string> identicals;
        private Dictionary<string, string> mapping = new Dictionary<string, string>();

        public StockSymbolMapping(StockSymbolMappingConfiguration configuration)
        {
            identicals = configuration.Identicals?.Select(s => s.ToLower())?.ToArray() ?? throw new ArgumentException($"Invalid configuration '{nameof(StockSymbolMappingConfiguration)}': {nameof(StockSymbolMappingConfiguration.Identicals)} is missing");
            var mappingItems = configuration.Mapping ?? throw new ArgumentException($"Invalid configuration '{nameof(StockSymbolMappingConfiguration)}': {nameof(StockSymbolMappingConfiguration.Mapping)} is missing");

            foreach (var symbolMapping in mappingItems)
            {
                if (string.IsNullOrEmpty(symbolMapping.From) || string.IsNullOrEmpty(symbolMapping.To))
                {
                    throw new ArgumentException($"Invalid configuration '{nameof(StockSymbolMappingConfiguration)}': Invalid {nameof(StockSymbolMappingConfiguration.MappingItem)}");
                }

                mapping[symbolMapping.From.ToLower()] = symbolMapping.To.ToLower();
            }
        }

        public string GetRealSymbol(string symbol)
        {
            var lowerCaseSymbol = symbol.ToLower();
            if (identicals.Contains(lowerCaseSymbol))
            {
                return lowerCaseSymbol;
            }
            else if (mapping.ContainsKey(lowerCaseSymbol))
            {
                return mapping[lowerCaseSymbol];
            }
            else
            {
                throw new InvalidOperationException($"Symbol '{symbol}' is missing from symbol mapping.");
            }
        }
    }
}
