using Common.Database;
using Common.Primitives.Log;
using StoxTax.AlarmsApi;
using StoxTax.AlarmsApi.Server;
using StoxTax.NotificationService.AlarmsApi.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService.AlarmsApi
{
    internal class AlarmsApiService : AlarmsApiServiceBase
    {
        private readonly IDatabaseComponent<AlarmDTO> alarmsComponent;
        private readonly ILogger logger;
        
        public AlarmsApiService(IDatabaseComponent<AlarmDTO> alarmsComponent, ILogger logger)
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
                var newId = await GetNextIdAsync(cancellationToken);
                var dto = new AlarmDTO(newId, newAlarm);
                await alarmsComponent.CreateItemAsync(dto, cancellationToken);
            }
            catch(InvalidOperationException ex)
            {
                // TODO proper exception handling
                await logger.LogWarningAsync("Duplicate alarm id", ex);
            }
        }

        public override async Task<IReadOnlyCollection<Alarm>> ReadAlarmsAsync(CancellationToken cancellationToken)
        {
            return (await alarmsComponent.GetAllItemsAsync(cancellationToken)).Select(dto => dto.ToAlarm()).ToArray();
        }

        public override async Task DeleteAlarmAsync(long id, CancellationToken cancellationToken)
        {
            // TODO Add logging
            try
            { 
               await alarmsComponent.DeleteItemAsync(id.ToString(), cancellationToken);
            }
            catch(InvalidOperationException ex)
            {
                // TODO proper exception handling
                await logger.LogWarningAsync("Alarm was not found with the given id", ex);
            }
        }

        private async Task<long> GetNextIdAsync(CancellationToken cancellationToken)
        {
            var ids = await alarmsComponent.GetIdsAsync(cancellationToken);
            if (!ids.Any())
            {
                return 1;
            }
            
            return ids.Select(i => long.Parse(i)).Max() + 1;
        }
    }
}
