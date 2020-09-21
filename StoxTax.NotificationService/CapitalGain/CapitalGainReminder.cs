using Common.Primitives.Log;
using Common.Service.Scheduling;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService.CapitalGain
{
    public class CapitalGainReminder : IScheduledWork
    {
        private DateTime lastExecution = DateTime.MinValue;
        private readonly ILogger logger;

        public CapitalGainReminder(ILogger logger)
        {
            this.logger = logger;
        }

        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            lastExecution = DateTime.Now;
            await logger.LogDebugAsync("Tick tick");
        }

        public bool IsDue(DateTime now)
        {
            return !IsSameDay(lastExecution, now) && now.TimeOfDay.Hours >= 21;
        }

        private bool IsSameDay(DateTime lastExecution, DateTime now)
        {
            return lastExecution.Year == now.Year &&
                lastExecution.Month == now.Month &&
                lastExecution.Day == now.Day;
        }
    }
}
