using Common.UserInterface.ModalWindows;
using StoxTax.Apis.Alarms;
using StoxTax.Core.Accounting;
using System;
using System.ComponentModel;

namespace StoxTax.View.Alarms.AddAlarm
{
    class AddAlarmViewModel : INotifyPropertyChanged, IValidatable, IResettable
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string? name;
        private string? stockSymbol;
        private string? thresholdString;
        private AlarmType type;
        private string? currency;
        private Action resetAction;

        public AddAlarmViewModel()
        {
            resetAction = ResetAll;
        }

        public AddAlarmViewModel(InventoryItem inventoryItem)
        {
            Currency = inventoryItem.StockPrice.Currency;
            Name = inventoryItem.Name;
            StockSymbol = inventoryItem.Symbol;

            resetAction = ResetThreshold;
        }

        public string? Name
        {
            get => name;
            set
            {
                name = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
            }
        }

        public string? StockSymbol
        {
            get => stockSymbol;
            set
            {
                stockSymbol = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StockSymbol)));
            }
        }

        public decimal Threshold
        {
            get => decimal.Parse(ThresholdString!);
        }

        public string? ThresholdString
        {
            get => thresholdString;
            set
            {
                thresholdString = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ThresholdString)));
            }
        }

        public AlarmType Type
        {
            get => type;
            set
            {
                type = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Type)));
            }
        }

        public string? Currency
        {
            get => currency;
            set
            {
                currency = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Currency)));
            }
        }

        public bool IsValid(out string message)
        {
            if (string.IsNullOrEmpty(Name))
            {
                message = "Alarm name has to be set.";
                return false;
            }
            else if (string.IsNullOrEmpty(StockSymbol))
            {
                message = "Alarm stock symbol has to be set.";
                return false;
            }
            else if (!decimal.TryParse(ThresholdString, out var threshold) || threshold <= 0)
            {
                message = "Alarm threshold is invalid.";
                return false;
            }
            else if (string.IsNullOrEmpty(Currency))
            {
                message = "Alarm threshold currency has to be set.";
                return false;
            }
            else
            {
                message = string.Empty;
                return true;
            }
        }

        public void Reset()
        {
            resetAction();
        }

        private void ResetAll()
        {
            Name = string.Empty;
            StockSymbol = string.Empty;
            Currency = string.Empty;
            Type = AlarmType.Above;
            ThresholdString = string.Empty;
        }

        private void ResetThreshold()
        {
            Type = AlarmType.Above;
            ThresholdString = string.Empty;
        }
    }
}
