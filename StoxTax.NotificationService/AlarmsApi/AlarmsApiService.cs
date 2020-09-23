using Common.Database;
using Common.Primitives.Log;
using StoxTax.AlarmsApi;
using StoxTax.AlarmsApi.Server;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService.AlarmsApi
{
    internal class AlarmsApiService : AlarmsApiServiceBase
    {
        private readonly IDatabaseComponent<Alarm> alarmsComponent;
        private readonly ILogger logger;
        
        public AlarmsApiService(IDatabaseComponent<Alarm> alarmsComponent, ILogger logger)
        {
            this.alarmsComponent = alarmsComponent;
            this.logger = logger;
        }

        public override async Task AddAlarmAsync(Alarm newAlarm, CancellationToken cancellationToken)
        {
            // TODO Add logging
            System.Console.WriteLine();
            System.Console.WriteLine($"New alarm: {newAlarm.Name}");
            System.Console.WriteLine();

            try
            {
                await alarmsComponent.CreateItemAsync(newAlarm, cancellationToken);
            }
            catch(InvalidOperationException ex)
            {
                // TODO proper exception handling
                await logger.LogWarningAsync("Duplicate alarm id", ex);
            }
        }

        public override async Task<IReadOnlyCollection<Alarm>> ReadAlarmsAsync(CancellationToken cancellationToken)
        {
            return await alarmsComponent.GetAllItemsAsync(cancellationToken);
        }

        public override async Task DeleteAlarmAsync(long id, CancellationToken cancellationToken)
        {
            // TODO Add logging
            try
            { 
               await alarmsComponent.DeleteItemAsync(id, cancellationToken);
            }
            catch(InvalidOperationException ex)
            {
                // TODO proper exception handling
                await logger.LogWarningAsync("Alarm was not found with the given id", ex);
            }
        }
    }
}
