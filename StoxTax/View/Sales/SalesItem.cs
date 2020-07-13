using System;

namespace StoxTax.View.Sales
{
    class SalesItem
    {
        public SalesItem(string name,
                         string depotNumber,
                         DateTime settlementDate,
                         decimal value)
        {
            Name = name;
            DepotNumber = depotNumber;
            SettlementDate = settlementDate;
            Value = value;
        }

        public string Name { get; }
        public string DepotNumber { get; }
        public DateTime SettlementDate { get; }
        public decimal Value { get; }
        public string ValueDisplay => $"{Value:0.00} DKK";
    }
}