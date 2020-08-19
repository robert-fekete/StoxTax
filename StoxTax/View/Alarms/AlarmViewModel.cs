using Common.UserInterface.ModalWindows;
using System.ComponentModel;

namespace StoxTax.View.Alarms
{
    class AlarmViewModel : INotifyPropertyChanged, IValidatable
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private string? name;
        private string? symbol;
        private string? threshold;
        private AlarmRange range;
        private string? currency;

        public string? Name
        {
            get => name;
            set
            {
                name = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Name)));
            }
        }
        public string? Symbol
        {
            get => symbol;
            set
            {
                symbol = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Symbol)));
            }
        }
        public string? Threshold
        {
            get => threshold;
            set
            {
                threshold = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Threshold)));
            }
        }
        public AlarmRange Range
        {
            get => range;
            set
            {
                range = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Range)));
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
            else if (string.IsNullOrEmpty(Symbol))
            {
                message = "Alarm stock symbol has to be set.";
                return false;
            }
            else if (!decimal.TryParse(Threshold, out var threshold) || threshold <= 0)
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
