using Common.UserInterface.Log;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.View.Alarms
{
    class AddAlarmViewModel
    {
        private readonly AlarmsClient client;
        private readonly ILogger logger;

        public AddAlarmViewModel(AlarmsClient client, ILogger logger)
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

                var threshold = decimal.Parse(alarm.Threshold!);
                await client.AddAlarmAsync(alarm.Name!, alarm.Symbol!, threshold, alarm.Currency!, alarm.Range, tokenSource.Token);
            }
        }
    }
}
