using System;

namespace StoxTax.View.CapitalData
{
    class CapitalDataViewModel
    {
        public CapitalDataViewModel(string accountName, DateTime date)
        {
            AccountName = accountName;
            Date = date;
        }

        public CapitalDataViewModel(Apis.CapitalData.CapitalData c)
        {
            AccountName = c.AccountName;
            Amount = c.Amount.ToString();
            Date = c.Date;
        }

        public string AccountName { get; }
        public string? Amount { get; set; }
        public DateTime Date { get; }
    }
}
