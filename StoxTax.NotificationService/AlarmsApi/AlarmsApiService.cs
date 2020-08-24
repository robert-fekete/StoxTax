using Common.Database;
using Common.UserInterface.Log;
using Common.UserInterface.SplashScreen;
using StoxTax.AlarmsApi;
using StoxTax.AlarmsApi.Server;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService.AlarmsApi
{
    public class AlarmsApiService : AlarmsApiServiceBase
    {
        private readonly IDatabaseComponent<Alarm> alarmsComponent;
        private readonly ILogger logger;

        private long maxId = -1;

        // TODO: Create Common.Primitive and remove the reference to Common.UserInterface
        public AlarmsApiService(IDatabaseComponent<Alarm> databaseComponent, ILogger logger)
        {
            this.alarmsComponent = databaseComponent;
            this.logger = logger;
        }

        public override async Task AddAlarmAsync(Alarm newAlarm, CancellationToken cancellationToken)
        {
            System.Console.WriteLine();
            System.Console.WriteLine($"New alarm: {newAlarm.Name}");
            System.Console.WriteLine();

            var newId = ++maxId;
            await alarmsComponent.CreateItemAsync(newAlarm, cancellationToken);
            //await repo.AddAlarmAsync(newAlarm.Name, newAlarm.StockSymbol, newAlarm.Threshold, newAlarm.Currency, newAlarm.Type, cancellationToken);
        }

        public override async Task<IReadOnlyCollection<Alarm>> ReadAlarmsAsync(CancellationToken cancellationToken)
        {
            return await alarmsComponent.GetAllItemsAsync(cancellationToken);
            //return await repo.GetAllAlarmsAsync(cancellationToken);
        }

        public override async Task DeleteAlarmAsync(long id, CancellationToken cancellationToken)
        {
            await alarmsComponent.DeleteItemAsync(id.ToString(), cancellationToken);
            //await repo.DeleteAlarmAsync(id, cancellationToken);
        }
    }
}
