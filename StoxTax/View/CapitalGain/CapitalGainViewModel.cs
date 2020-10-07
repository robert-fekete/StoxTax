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

        public CapitalGainViewModel(Apis.CapitalGain.CapitalData capitalData)
        {
            Id = capitalData.Id;
            AccountName = capitalData.AccountName;
            Amount = capitalData.Amount.ToString();
            Date = capitalData.Date;
        }

        public long Id { get; }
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
        public string DateDisplay => Date.ToString("MM/dd/yy");

    }
}
