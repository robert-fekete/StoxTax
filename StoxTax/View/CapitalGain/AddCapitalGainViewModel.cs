using Common.UserInterface.ModalWindows;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace StoxTax.View.CapitalGain
{
    class AddCapitalGainViewModel : INotifyPropertyChanged, IValidatable
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public AddCapitalGainViewModel(IEnumerable<string> accounts)
        {
            foreach (var accountName in accounts)
            {
                var capitalData = new CapitalDataEntry(accountName);
                capitalData.PropertyChanged += OnAccountChanged;
                Accounts.Add(capitalData);
            }
        }

        public List<CapitalDataEntry> Accounts { get; } = new List<CapitalDataEntry>();
        public DateTime Date { get; set; } = DateTime.Today;

        public bool IsValid(out string message)
        {
            foreach(var account in Accounts)
            {
                if (!int.TryParse(account.Amount, out var _))
                {
                    message = $"Assign amount to {account.AccountName}";
                    return false;
                }
            }

            message = string.Empty;
            return true;
        }

        private void OnAccountChanged(object sender, PropertyChangedEventArgs e)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Accounts)));
        }

        public class CapitalDataEntry : INotifyPropertyChanged
        {
            public event PropertyChangedEventHandler? PropertyChanged;
            private string amount = string.Empty;

            public CapitalDataEntry(string accountName)
            {
                AccountName = accountName;
            }

            public string AccountName { get; set; }
            public string Amount
            {
                get => amount;
                set
                {
                    if (string.IsNullOrEmpty(value) || int.TryParse(value, out var _))
                    {
                        amount = value;
                        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Amount)));
                    }
                }
            }
        }
    }
}
