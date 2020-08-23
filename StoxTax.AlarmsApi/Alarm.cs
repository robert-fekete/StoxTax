namespace StoxTax.AlarmsApi
{
    public class Alarm
    {
        internal Alarm(AddAlarmRequest request)
        {
            ID = request.Id;
            Name = request.Name;
            StockSymbol = request.StockSymbol;
            Threshold = DeserializeThreshold(request.ThresholdSerialized);
            Currency = request.Currency;
            Type = DeserializeType(request.TypeSerialized);
        }

        public Alarm(string name, string stockSymbol, decimal threshold, string currency, AlarmType type)
        {
            Name = name;
            StockSymbol = stockSymbol;
            Threshold = threshold;
            Currency = currency;
            Type = type;
        }

        public Alarm(long id, string name, string stockSymbol, decimal threshold, string currency, AlarmType type)
            : this(name, stockSymbol, threshold, currency, type)
        {
            ID = id;
        }

        public long ID { get; }
        public string Name { get; }
        public string StockSymbol { get; }
        public decimal Threshold { get; }
        public string Currency { get; }
        public AlarmType Type { get; }

        internal AddAlarmRequest ToRequest()
        {
            return new AddAlarmRequest()
            {
                Id = ID,
                Name = Name,
                StockSymbol = StockSymbol,
                ThresholdSerialized = SerializeThreshold(Threshold),
                Currency = Currency,
                TypeSerialized = SerializeType(Type)
            };
        }

        private static decimal DeserializeThreshold(string threshold)
        {
            return decimal.Parse(threshold);
        }

        private static string SerializeThreshold(decimal threshold)
        {
            return threshold.ToString();
        }

        private static AlarmType DeserializeType(int type)
        {
            return (AlarmType)type;
        }

        private static int SerializeType(AlarmType type)
        {
            return (int)type;
        }
    }
}
