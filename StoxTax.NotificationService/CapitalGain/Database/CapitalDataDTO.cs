namespace StoxTax.NotificationService.CapitalGain.Database
{
    class CapitalDataDTO
    {
        public CapitalDataDTO(string name, int amount)
        {
            Name = name;
            Amount = amount;
        }

        public string Name { get; set; }
        public int Amount { get; set; }
    }
}
