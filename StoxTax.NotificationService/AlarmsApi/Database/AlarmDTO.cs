using Newtonsoft.Json;
using StoxTax.Apis.Alarms;

namespace StoxTax.NotificationService.AlarmsApi.Database
{
    internal class AlarmDTO
    {
        public AlarmDTO(Alarm alarm)
        {
            Name = alarm.Name;
            StockSymbol = alarm.StockSymbol;
            Threshold = alarm.Threshold;
            Currency = alarm.Currency;
            Type = alarm.Type;
        }

        [JsonConstructor]
        public AlarmDTO(string name, string stockSymbol, decimal threshold, string currency, AlarmType type)
        {
            Name = name;
            StockSymbol = stockSymbol;
            Threshold = threshold;
            Currency = currency;
            Type = type;
        }

        public string Name { get; }
        public string StockSymbol { get; }
        public decimal Threshold { get; }
        public string Currency { get; }
        public AlarmType Type { get; }

        public Alarm ToAlarm(long id)
        {
            return new Alarm(id, Name, StockSymbol, Threshold, Currency, Type);
        }
    }
}
