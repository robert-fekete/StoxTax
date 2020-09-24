namespace StoxTax.Apis.Alarms
{
    public partial class Alarm
    {
        public Alarm(long id, string name, string stockSymbol, decimal threshold, string currency, AlarmType type)
            : this(name, stockSymbol, threshold, currency, type)
        {
            Id = id;
        }

        internal Alarm(string name, string stockSymbol, decimal threshold, string currency, AlarmType type)
        {
            Name = name;
            StockSymbol = stockSymbol;
            Threshold = threshold;
            Currency = currency;
            Type = type;
        }

        public decimal Threshold 
        {
            get => decimal.Parse(ThresholdSerialized);
            set
            {
                ThresholdSerialized = value.ToString();
            }
        }

        public AlarmType Type 
        {
            get => (AlarmType)TypeSerialized;
            set
            {
                TypeSerialized = (int)value;
            }
        }
    }
}
