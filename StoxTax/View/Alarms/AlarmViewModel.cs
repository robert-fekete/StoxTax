using StoxTax.Apis.Alarms;
using StoxTax.View.Alarms.AddAlarm;

namespace StoxTax.View.Alarms
{
    class AlarmViewModel
    {
        public AlarmViewModel(Alarm alarm)
        {
            ID = alarm.Id;
            Name = alarm.Name;
            StockSymbol = alarm.StockSymbol;
            Threshold = alarm.Threshold;
            Type = alarm.Type;
            Currency = alarm.Currency;
        }

        public AlarmViewModel(AddAlarmViewModel addAlarmViewModel)
        {
            Name = addAlarmViewModel.Name!;
            StockSymbol = addAlarmViewModel.StockSymbol!;
            Threshold = addAlarmViewModel.Threshold;
            Type = addAlarmViewModel.Type!;
            Currency = addAlarmViewModel.Currency!;
        }

        public long ID { get; }
        public string Name { get; }
        public string StockSymbol { get; }
        public object Threshold { get; }
        public object Currency { get; }
        public AlarmType Type { get; }
    }
}
