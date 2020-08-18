using System;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.View.Alarms
{
    class AddAlarmViewModel
    {
        private readonly AlarmsClient client;
        
        public AddAlarmViewModel(AlarmsClient client)
        {
            this.client = client;
        }

        public async Task AddAlarmAsync(Alarm alarm)
        {
            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
            {
                // TODO validate, that every property is set properly
                await client.AddAlarmAsync(alarm, tokenSource.Token);
            }
        }
    }
}
