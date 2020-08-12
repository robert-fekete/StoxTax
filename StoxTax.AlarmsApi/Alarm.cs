namespace StoxTax.AlarmsApi
{
    public class Alarm
    {
        public Alarm(AddAlarmRequest request)
        {
            Symbol = request.Symbol;
            Threshold = decimal.Parse(request.ThresholdSerialized);
        }

        public Alarm(string symbol, decimal threshold)
        {
            Symbol = symbol;
            Threshold = threshold;
        }

        public string Symbol { get; }
        public decimal Threshold { get; }

        public AddAlarmRequest ToRequest()
        {
            return new AddAlarmRequest()
            {
                Symbol = Symbol,
                ThresholdSerialized = Threshold.ToString()
            };
        }
    }
}
