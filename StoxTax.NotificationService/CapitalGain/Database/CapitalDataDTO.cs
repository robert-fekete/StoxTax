using System;

namespace StoxTax.NotificationService.CapitalGain.Database
{
    class CapitalDataDTO
    {
        public CapitalDataDTO(string name, int amount, DateTime date)
        {
            Name = name;
            Amount = amount;
            Date = date;
        }

        public string Name { get; }
        public int Amount { get; }
        public DateTime Date { get; }
    }
}
