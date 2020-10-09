namespace StoxTax.View.CapitalGain
{
    class CapitalGainViewModel
    {
        public CapitalGainViewModel(Apis.CapitalGain.CapitalData capitalData)
        {
            Id = capitalData.Id;
            AccountName = capitalData.AccountName;
            Amount = capitalData.Amount;
            Date = capitalData.Date.ToString("MM/dd/yy"); 
        }

        public long Id { get; }
        public string AccountName { get; }
        public int Amount { get; }
        public string Date { get; }

    }
}
