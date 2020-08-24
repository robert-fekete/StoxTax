using Common.UserInterface.Log;
using StoxTax.AlarmsApi.Client;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.View.Alarms
{
    class AddAlarmViewModel
    {
        private readonly AlarmsApiClient client;
        private readonly ILogger logger;

        public AddAlarmViewModel(AlarmsApiClient client, ILogger logger)
        {
            this.client = client;
            this.logger = logger;
        }

        public async Task AddAlarmAsync(AlarmViewModel alarm)
        {
            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
            {
                if (!alarm.IsValid(out var message))
                {
                    await logger.LogInfoAsync($"Invalid alarm wasn't saved: {message}", tokenSource.Token);
                    return;
                }

                await client.AddAlarmAsync(alarm.Name!, alarm.StockSymbol!, alarm.Threshold!.Value, alarm.Currency!, alarm.Type, tokenSource.Token);
            }
        }
    }
}
