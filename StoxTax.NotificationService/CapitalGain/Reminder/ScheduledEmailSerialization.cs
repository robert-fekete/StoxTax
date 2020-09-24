using Common.Core.Email;
using Common.Database;
using Common.Primitives.Log;
using Common.Service.Scheduling;
using StoxTax.Apis.CapitalData;
using StoxTax.NotificationService.CapitalGain.Configuration;
using StoxTax.NotificationService.CapitalGain.Database;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService.CapitalGain.Reminder
{
    class ScheduledEmailSerialization : IScheduledWork
    {
        private readonly IEmailAgent emailAgent;
        private readonly IDatabaseComponent<CapitalData> capitalDataComponent;
        private readonly MessageTemplate messageTemplate;
        private readonly CapitalGainConfiguration configuration;
        private readonly ILogger logger;

        private DateTime lastExecution = DateTime.MinValue;

        public ScheduledEmailSerialization(CapitalGainConfiguration configuration,
                                           IEmailAgent emailAgent,
                                           IDatabaseComponent<CapitalData> capitalDataComponent,
                                           MessageTemplate messageTemplate,
                                           ILogger logger)
        {
            this.emailAgent = emailAgent;
            this.capitalDataComponent = capitalDataComponent;
            this.messageTemplate = messageTemplate;
            this.configuration = configuration;
            this.logger = logger;
        }

        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            lastExecution = DateTime.Now;
            await logger.LogDebugAsync("Checking for capital gain mail.");

            var messages = await emailAgent.GetMessagesAsync(configuration.SubjectTag, cancellationToken);
            if (!messages.Any())
            {
                return;
            }

            await logger.LogInfoAsync($"New capital gain data: {messages.Count}");

            foreach (var m in messages)
            {
                var accounts = messageTemplate.ParseMessage(m.HtmlBody);
                foreach(var account in accounts)
                {
                    try
                    {
                        await logger.LogDebugAsync($"{account.AccountName}: {account.Amount}");
                        await capitalDataComponent.CreateItemAsync(account, cancellationToken);
                    }
                    catch(Exception ex)
                    {
                        await logger.LogErrorAsync("Failed to add capital data", ex, cancellationToken);
                    }
                }
            }

            await emailAgent.DeleteMessageAsync(messages.Select(m => m.Id), cancellationToken);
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
