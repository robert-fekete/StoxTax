using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.View.Alarms
{
    internal class AlarmsClient
    {
        private readonly List<Alarm> alarms = new List<Alarm>()
        {
            new Alarm(){ ID=1, Name = "Tesla buy", Symbol = "TSLA", Threshold = 1200M, Range = AlarmRange.Below, Currency = "USD" },
            new Alarm(){ ID=2, Name = "Tesla sell", Symbol = "TSLA", Threshold = 2000M, Range = AlarmRange.Above, Currency = "USD" },
            new Alarm(){ ID=3, Name = "Gap sell", Symbol = "GAPINC", Threshold = 200M, Range = AlarmRange.Above, Currency = "USD" },
            //new Alarm(){ ID=4, Name = "Tesla buy", Symbol = "TSLA", Threshold = 1200M, Range = AlarmRange.Below, Currency = "USD" },
            //new Alarm(){ ID=5, Name = "Tesla sell", Symbol = "TSLA", Threshold = 2000M, Range = AlarmRange.Above, Currency = "USD" },
            //new Alarm(){ ID=6, Name = "Gap sell", Symbol = "GAPINC", Threshold = 200M, Range = AlarmRange.Above, Currency = "USD" },
            //new Alarm(){ ID=7, Name = "Tesla buy", Symbol = "TSLA", Threshold = 1200M, Range = AlarmRange.Below, Currency = "USD" },
            //new Alarm(){ ID=8, Name = "Tesla sell", Symbol = "TSLA", Threshold = 2000M, Range = AlarmRange.Above, Currency = "USD" },
            //new Alarm(){ ID=9, Name = "Gap sell", Symbol = "GAPINC", Threshold = 200M, Range = AlarmRange.Above, Currency = "USD" },
            //new Alarm(){ ID=10, Name = "Tesla buy", Symbol = "TSLA", Threshold = 1200M, Range = AlarmRange.Below, Currency = "USD" },
            //new Alarm(){ ID=11, Name = "Tesla sell", Symbol = "TSLA", Threshold = 2000M, Range = AlarmRange.Above, Currency = "USD" },
            //new Alarm(){ ID=12, Name = "Gap sell", Symbol = "GAPINC", Threshold = 200M, Range = AlarmRange.Above, Currency = "USD" },
            //new Alarm(){ ID=13, Name = "Tesla buy", Symbol = "TSLA", Threshold = 1200M, Range = AlarmRange.Below, Currency = "USD" },
            //new Alarm(){ ID=14, Name = "Tesla sell", Symbol = "TSLA", Threshold = 2000M, Range = AlarmRange.Above, Currency = "USD" },
            //new Alarm(){ ID=15, Name = "Gap sell", Symbol = "GAPINC", Threshold = 200M, Range = AlarmRange.Above, Currency = "USD" },
            //new Alarm(){ ID=16, Name = "Tesla buy", Symbol = "TSLA", Threshold = 1200M, Range = AlarmRange.Below, Currency = "USD" },
            //new Alarm(){ ID=17, Name = "Tesla sell", Symbol = "TSLA", Threshold = 2000M, Range = AlarmRange.Above, Currency = "USD" },
            //new Alarm(){ ID=18, Name = "Gap sell", Symbol = "GAPINC", Threshold = 200M, Range = AlarmRange.Above, Currency = "USD" },
            //new Alarm(){ ID=19, Name = "Tesla buy", Symbol = "TSLA", Threshold = 1200M, Range = AlarmRange.Below, Currency = "USD" },
            //new Alarm(){ ID=20, Name = "Tesla sell", Symbol = "TSLA", Threshold = 2000M, Range = AlarmRange.Above, Currency = "USD" },
            //new Alarm(){ ID=21, Name = "Gap sell", Symbol = "GAPINC", Threshold = 200M, Range = AlarmRange.Above, Currency = "USD" },
        };

        internal Task<IReadOnlyCollection<Alarm>> GetAllAlarmsAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyCollection<Alarm>>(alarms);
        }

        internal Task DeleteAlarmAsync(long id, CancellationToken cancellationToken)
        {
            var alarm = alarms.FirstOrDefault(a => a.ID == id);
            if (alarm != null)
            {
                alarms.Remove(alarm);
            }
            return Task.CompletedTask;
        }

        internal Task AddAlarmAsync(string name, string symbol, decimal threshold, string currency, AlarmRange range, CancellationToken token)
        {
            var maxId = alarms.Max(a => a.ID);

            var alarm = new Alarm()
            {
                ID = maxId + 1,
                Name = name,
                Symbol = symbol,
                Threshold = threshold,
                Currency = currency,
                Range = range
            };
            alarms.Add(alarm);

            return Task.CompletedTask;
        }
    }

    enum AlarmRange
    {
        Above = 0,
        Below = 1,
    }
}