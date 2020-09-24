using System;

namespace StoxTax.Apis.CapitalData
{
    public partial class CapitalData
    {
        public CapitalData(long id, string accountName, int amount, DateTime date)
        {
            Id = id;
            AccountName = accountName;
            Amount = amount;
            Date = date;
        }

        public CapitalData(string accountName, int amount, DateTime date)
        {
            AccountName = accountName;
            Amount = amount;
            Date = date;
        }

        public DateTime Date
        {
            get => DateTime.Parse(DateSerialized);
            set
            {
                DateSerialized = value.ToString();
            }
        }
    }
}
