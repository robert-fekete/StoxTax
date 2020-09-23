using System;

namespace StoxTax.NotificationService.CapitalGain.Database
{
    class CapitalDataDTO
    {
        public CapitalDataDTO(string name, int amount, DateTime date)
        {
            Name = name;
            Amount = amount;
        }

        public string Name { get; set; }
        public int Amount { get; set; }
    }
}
