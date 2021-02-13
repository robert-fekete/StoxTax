using Common.Core.Email;
using Common.Database;
using Common.Primitives.Log;
using Common.Service.Scheduling;
using StoxTax.NotificationService.CapitalGain.Configuration;
using StoxTax.NotificationService.CapitalGain.Database;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService.CapitalGain.Reminder
{
    class ScheduledReminder : IScheduledWork
    {
        private DateTime lastExecution = DateTime.MinValue;
        private readonly IEmailAgent emailAgent;
        private readonly IDatabaseComponent<AccountDTO> accountsComponent;
        private readonly MessageTemplate messageTemplate;
        private readonly CapitalGainConfiguration configuration;
        private readonly ILogger logger;

        public ScheduledReminder(CapitalGainConfiguration configuration, 
                                 IEmailAgent emailAgent,
                                 IDatabaseComponent<AccountDTO> accountsComponent,
                                 MessageTemplate messageTemplate,
                                 ILogger logger)
        {
            this.emailAgent = emailAgent;
            this.accountsComponent = accountsComponent;
            this.messageTemplate = messageTemplate;
            this.configuration = configuration;
            this.logger = logger;
        }

        public string Name => "Reminder for capital gain";

        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            try
            {
                lastExecution = DateTime.Now;
                await logger.LogInfoAsync("Sending reminder mail for capital gain.", cancellationToken);

                var accounts = await accountsComponent.GetAllItemsAsync(cancellationToken);
                var accountNames = accounts.Select(a => a.Name).Where(n => !string.IsNullOrEmpty(n));
                var message = messageTemplate.CreateMessage(accountNames!);
                await emailAgent.SendHtmlMessageAsync(configuration.Email!, GetSubject(), message);
            }
            catch(Exception ex)
            {
                await logger.LogErrorAsync("Unexpected error while sending capital gain reminder", ex, cancellationToken);
            }
        }

        public bool IsDue(DateTime now)
        {
            return !IsSameDay(now) 
                && now.TimeOfDay.Hours >= configuration.DailyReminderTime
                && configuration.DailyReminderDays!.Contains(now.Day);
        }

        private bool IsSameDay(DateTime now)
        {
            return lastExecution.Year == now.Year &&
                lastExecution.Month == now.Month &&
                lastExecution.Day == now.Day;
        }

        private string GetSubject() => $"{configuration.SubjectTag} Reminder ({DateTime.Now.ToString("dd/MM/yy")})";
    }
}
