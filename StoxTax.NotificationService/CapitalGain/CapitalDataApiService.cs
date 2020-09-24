using Common.Database;
using Common.Primitives.Log;
using StoxTax.Apis.CapitalData;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService.CapitalGain
{
    class CapitalDataApiService : CapitalDataApiServiceBase
    {
        private readonly IDatabaseComponent<CapitalData> capitalDataComponent;
        private readonly ILogger logger;

        public CapitalDataApiService(IDatabaseComponent<CapitalData> capitalDataComponent, ILogger logger)
        {
            this.capitalDataComponent = capitalDataComponent;
            this.logger = logger;
        }

        public override async Task AddCapitalDataAsync(CapitalData newData, CancellationToken cancellationToken)
        {
            await logger.LogDebugAsync($"Adding capital data {newData.AccountName}: {newData.Amount}");
            try
            {
                await capitalDataComponent.CreateItemAsync(newData, cancellationToken);
            }
            catch(InvalidOperationException ex)
            {
                // TODO proper exception handling
                await logger.LogWarningAsync("Duplicate capital data", ex);
            }
        }

        public override async Task<IReadOnlyCollection<CapitalData>> ReadAllCapitalDataAsync(CancellationToken cancellationToken)
        {
            return await capitalDataComponent.GetAllItemsAsync(cancellationToken);
        }
    }
}
