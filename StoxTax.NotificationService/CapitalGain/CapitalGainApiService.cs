using Common.Database;
using Common.Primitives.Log;
using StoxTax.Apis.CapitalGain;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService.CapitalGain
{
    class CapitalGainApiService : CapitalGainApiServiceBase
    {
        private readonly IDatabaseComponent<CapitalData> capitalDataComponent;

        public CapitalGainApiService(IDatabaseComponent<CapitalData> capitalDataComponent, ILogger logger)
            : base(logger)
        {
            this.capitalDataComponent = capitalDataComponent;
        }

        public override async Task AddCapitalGainAsync(CapitalData newData, CancellationToken cancellationToken)
        {
            await logger.LogDebugAsync($"Adding capital data {newData.AccountName}: {newData.Amount}", cancellationToken);
            try
            {
                await capitalDataComponent.CreateItemAsync(newData, cancellationToken);
            }
            catch(InvalidOperationException ex)
            {
                await logger.LogWarningAsync("Duplicate capital data", ex, cancellationToken);
            }
        }

        public override async Task<IReadOnlyCollection<CapitalData>> ReadAllCapitalGainAsync(CancellationToken cancellationToken)
        {
            return await capitalDataComponent.GetAllItemsAsync(cancellationToken);
        }

        public override async Task DeleteCapitalGainAsync(long id, CancellationToken cancellationToken)
        {
            try 
            { 
                await logger.LogDebugAsync($"Deleting capital data {id}", cancellationToken);
                await capitalDataComponent.DeleteItemAsync(id, cancellationToken);
            }
            catch (InvalidOperationException ex)
            {
                await logger.LogWarningAsync($"Capital data was not found with the given id: {id}", ex, cancellationToken);
            }
        }
    }
}
