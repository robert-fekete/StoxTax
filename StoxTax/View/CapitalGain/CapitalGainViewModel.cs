using System;
using System.ComponentModel;

namespace StoxTax.View.CapitalGain
{
    class CapitalGainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private string amount = string.Empty;

        public CapitalGainViewModel(string accountName, DateTime date)
        {
            AccountName = accountName;
            Date = date;
        }

        public CapitalGainViewModel(Apis.CapitalGain.CapitalData c)
        {
            AccountName = c.AccountName;
            Amount = c.Amount.ToString();
            Date = c.Date;
        }

        public string AccountName { get; }
        public string Amount 
        {
            get => amount;
            set
            {
                amount = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Amount)));
            }
        }
        public DateTime Date { get; }

    }
}
