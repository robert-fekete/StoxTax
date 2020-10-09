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
            amount = capitalData.Amount.ToString();
            Date = capitalData.Date;
        }

        public long Id { get; }
        public string AccountName { get; }
        public int Amount => int.TryParse(AmountText, out var a) ? a : 0;
        public string AmountText 
        {
            get => amount;
            set
            {
                if (string.IsNullOrEmpty(value) || int.TryParse(value, out var _))
                {
                    amount = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AmountText)));
                }
            }
        }
        public DateTime Date { get; }
        public string DateDisplay => Date.ToString("MM/dd/yy");

    }
}
