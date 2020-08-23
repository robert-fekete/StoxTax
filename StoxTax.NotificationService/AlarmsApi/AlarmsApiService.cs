using Common.UserInterface.Log;
using StoxTax.AlarmsApi;
using StoxTax.AlarmsApi.Server;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService.AlarmsApi
{
    public class AlarmsApiService : AlarmsApiServiceBase
    {
        private readonly AlarmsRepo repo;
        private readonly ILogger logger;

        public AlarmsApiService(AlarmsRepo repo, ILogger logger)
        {
            this.repo = repo;
            this.logger = logger;
        }

        public override async Task AddAlarmAsync(Alarm newAlarm, CancellationToken cancellationToken)
        {
            System.Console.WriteLine();
            System.Console.WriteLine($"New alarm: {newAlarm.Name}");
            System.Console.WriteLine();
            await repo.AddAlarmAsync(newAlarm.Name, newAlarm.StockSymbol, newAlarm.Threshold, newAlarm.Currency, newAlarm.Type, cancellationToken);
        }

        public override async Task<IReadOnlyCollection<Alarm>> ReadAlarmsAsync(CancellationToken cancellationToken)
        {
            return await repo.GetAllAlarmsAsync(cancellationToken);
        }

        public override async Task DeleteAlarmAsync(long id, CancellationToken cancellationToken)
        {
            await repo.DeleteAlarmAsync(id, cancellationToken);
        }
    }
}
