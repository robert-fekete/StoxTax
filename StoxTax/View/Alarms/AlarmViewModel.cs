using Common.UserInterface.ModalWindows;
using StoxTax.Apis.Alarms;
using System;
using System.ComponentModel;

namespace StoxTax.View.Alarms
{
    class AlarmViewModel : INotifyPropertyChanged, IValidatable
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private long id = -1;
        private string? name;
        private string? stockSymbol;
        private string? thresholdString;
        private AlarmType type;
        private string? currency;

        public AlarmViewModel()
        { }

        public AlarmViewModel(Alarm alarm)
        {
            id = alarm.Id;
            Name = alarm.Name;
            StockSymbol = alarm.StockSymbol;
            Threshold = alarm.Threshold;
            Type = alarm.Type;
            Currency = alarm.Currency;
        }

        public long ID
        {
            get
            {
                if (id == -1)
                {
                    throw new InvalidOperationException();
                }
                return id;
            }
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

        public decimal? Threshold
        {
            get => decimal.TryParse(ThresholdString, out var threshold) ? (decimal?)threshold : null;
            set => ThresholdString = value.ToString();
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
    }
}
