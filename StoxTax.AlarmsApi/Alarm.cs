namespace StoxTax.AlarmsApi
{
    public class Alarm
    {
        public Alarm(long id, string name, string stockSymbol, decimal threshold, string currency, AlarmType type)
            : this(name, stockSymbol, threshold, currency, type)
        {
            ID = id;
        }

        internal Alarm(string name, string stockSymbol, decimal threshold, string currency, AlarmType type)
        {
            Name = name;
            StockSymbol = stockSymbol;
            Threshold = threshold;
            Currency = currency;
            Type = type;
        }

        internal Alarm(AddAlarmRequest request)
        {
            ID = request.Id;
            Name = request.Name;
            StockSymbol = request.StockSymbol;
            Threshold = DeserializeThreshold(request.ThresholdSerialized);
            Currency = request.Currency;
            Type = DeserializeType(request.TypeSerialized);
        }

        internal Alarm(ReadAlarmsResponse response)
        {
            ID = response.Id;
            Name = response.Name;
            StockSymbol = response.StockSymbol;
            Threshold = DeserializeThreshold(response.ThresholdSerialized);
            Currency = response.Currency;
            Type = DeserializeType(response.TypeSerialized);
        }

        public long ID { get; }
        public string Name { get; }
        public string StockSymbol { get; }
        public decimal Threshold { get; }
        public string Currency { get; }
        public AlarmType Type { get; }

        internal AddAlarmRequest ToAddAlarmRequest()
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

        internal ReadAlarmsResponse ToReadAlarmResponse()
        {
            return new ReadAlarmsResponse()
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
