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
            var temp = new List<CapitalGainViewModel>();
            foreach (var account in accounts)
            {
                var viewModel = new CapitalGainViewModel(account, DateTime.Today);
                viewModel.PropertyChanged += OnAccountChanged;
                temp.Add(viewModel);
            }

            Accounts = temp;
        }

        private void OnAccountChanged(object sender, PropertyChangedEventArgs e)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Accounts)));
        }

        public IEnumerable<CapitalGainViewModel> Accounts { get; }

        public bool IsValid(out string message)
        {
            foreach(var account in Accounts)
            {
                if (!int.TryParse(account.AmountText, out var _))
                {
                    message = $"Assign amount to {account.AccountName}";
                    return false;
                }
            }

            message = string.Empty;
            return true;
        }
    }
}
