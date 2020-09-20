using Newtonsoft.Json;
using StoxTax.AlarmsApi;

namespace StoxTax.NotificationService.AlarmsApi.Database
{
    internal class AlarmDTO
    {
        public AlarmDTO(long id, Alarm alarm)
        {
            ID = id;
            Name = alarm.Name;
            StockSymbol = alarm.StockSymbol;
            Threshold = alarm.Threshold;
            Currency = alarm.Currency;
            Type = alarm.Type;
        }

        [JsonConstructor]
        public AlarmDTO(long id, string name, string stockSymbol, decimal threshold, string currency, AlarmType type)
        {
            ID = id;
            Name = name;
            StockSymbol = stockSymbol;
            Threshold = threshold;
            Currency = currency;
            Type = type;
        }

        public long ID { get; }
        public string Name { get; }
        public string StockSymbol { get; }
        public decimal Threshold { get; }
        public string Currency { get; }
        public AlarmType Type { get; }

        public Alarm ToAlarm()
        {
            return new Alarm(ID, Name, StockSymbol, Threshold, Currency, Type);
        }
    }
}
