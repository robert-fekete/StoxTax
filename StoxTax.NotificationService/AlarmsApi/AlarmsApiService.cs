using Common.Database;
using Common.Primitives.Log;
using StoxTax.Apis.Alarms;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService.AlarmsApi
{
    internal class AlarmsApiService : AlarmsApiServiceBase
    {
        private readonly IDatabaseComponent<Alarm> alarmsComponent;
        
        public AlarmsApiService(IDatabaseComponent<Alarm> alarmsComponent, ILogger logger)
            :base(logger)
        {
            this.alarmsComponent = alarmsComponent;
        }

        public override async Task AddAlarmAsync(Alarm newAlarm, CancellationToken cancellationToken)
        {
            await logger.LogInfoAsync($"Adding new alarm: '{newAlarm.Name}' for '{newAlarm.StockSymbol}'.", cancellationToken);
            try
            {
                await alarmsComponent.CreateItemAsync(newAlarm, cancellationToken);
            }
            catch(InvalidOperationException ex)
            {
                await logger.LogWarningAsync("Duplicate alarm id", ex, cancellationToken);
            }
        }

        public override async Task<IReadOnlyCollection<Alarm>> ReadAlarmsAsync(CancellationToken cancellationToken)
        {
            return await alarmsComponent.GetAllItemsAsync(cancellationToken);
        }

        public override async Task DeleteAlarmAsync(long id, CancellationToken cancellationToken)
        {
            await logger.LogInfoAsync($"Deleting alarm with id '{id}'", cancellationToken);
            try
            { 
               await alarmsComponent.DeleteItemAsync(id, cancellationToken);
            }
            catch(InvalidOperationException ex)
            {
                await logger.LogWarningAsync($"Alarm was not found with the given id: {id}", ex, cancellationToken);
            }
        }
    }
}
