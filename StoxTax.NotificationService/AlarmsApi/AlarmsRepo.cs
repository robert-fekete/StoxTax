using StoxTax.AlarmsApi;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService.AlarmsApi
{
    public class AlarmsRepo
    {
        private readonly List<Alarm> alarms = new List<Alarm>()
        {
            new Alarm(1, "Tesla buy", "TSLA", 1200M, "USD", AlarmType.Below),
            new Alarm(2, "Tesla sell", "TSLA", 2000M, "USD", AlarmType.Above),
            new Alarm(3, "Gap sell", "GAPINC", 200M, "USD", AlarmType.Above),
        };

        internal Task<IReadOnlyCollection<Alarm>> GetAllAlarmsAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyCollection<Alarm>>(alarms.ToArray());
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

        internal Task AddAlarmAsync(string name, string stockSymbol, decimal threshold, string currency, AlarmType type, CancellationToken cancellationToken)
        {
            var maxId = alarms.Max(a => a.ID);

            var alarm = new Alarm(maxId + 1, name, stockSymbol, threshold, currency, type);
            alarms.Add(alarm);

            return Task.CompletedTask;
        }
    }
}