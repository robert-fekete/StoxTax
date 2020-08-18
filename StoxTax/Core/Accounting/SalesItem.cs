using System;

namespace StoxTax.Core.Accounting
{
    class SalesItem
    {
        public SalesItem(string name,
                         string depotNumber,
                         DateTime tradingTime,
                         decimal value)
        {
            Name = name;
            DepotNumber = depotNumber;
            TradingTime = tradingTime;
            Value = value;
        }

        public string Name { get; }
        public string DepotNumber { get; }
        public DateTime TradingTime { get; }
        public decimal Value { get; }
        public string ValueDisplay => $"{Value:0.00} DKK";
    }
}