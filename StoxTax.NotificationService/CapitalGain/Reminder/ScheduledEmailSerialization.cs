using Common.Core.Email;
using Common.Database;
using Common.Primitives.Log;
using Common.Service.Scheduling;
using StoxTax.Apis.CapitalGain;
using StoxTax.NotificationService.CapitalGain.Configuration;
using StoxTax.NotificationService.CapitalGain.Database;
using System;
using System.Collections.Generic;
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

        public string Name => "Parsing capital gain data";

        public async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            lastExecution = DateTime.Now;
            await logger.LogDebugAsync("Checking for capital gain mail.", cancellationToken);

            var messages = await emailAgent.GetMessagesAsync(configuration.SubjectTag, cancellationToken);
            if (!messages.Any())
            {
                return;
            }

            await logger.LogInfoAsync($"New capital gain data: {messages.Count}", cancellationToken);

            foreach (var m in messages)
            {
                try
                {
                    var date = m.TimeStamp.Date;
                    var accounts = messageTemplate.ParseMessage(m.HtmlBody);
                    var accountsWithError = new List<string>();
                    foreach (var account in accounts)
                    {
                        try
                        {
                            await logger.LogDebugAsync($"{account.AccountName}: {account.Value}", cancellationToken);
                            if (account.Value == MessageTemplate.ValueToken || !int.TryParse(account.Value, out int amount))
                            {
                                await logger.LogWarningAsync($"Incorrect capital for {account.AccountName}: '{account.Value}'", cancellationToken);
                                accountsWithError.Add(account.AccountName);
                            }
                            else
                            {
                                await capitalDataComponent.CreateItemAsync(new CapitalData(account.AccountName, amount, date), cancellationToken);
                            }
                        }
                        catch (Exception ex)
                        {
                            await logger.LogErrorAsync("Failed to add capital data", ex, cancellationToken);
                        }
                    }

                    if (accountsWithError.Any())
                    {
                        var message = messageTemplate.CreateMessage(accountsWithError);
                        await logger.LogWarningAsync($"Resending capital gain e-mail for missing accounts.", cancellationToken);
                        await emailAgent.SendHtmlMessageAsync(configuration.Email, GetSubject(), message);
                    }
                }
                catch(Exception ex)
                {
                    await logger.LogErrorAsync("Unexpected error while parsing messages", ex, cancellationToken);
                }
            }

            await emailAgent.DeleteMessageAsync(messages.Select(m => m.Id), cancellationToken);
        }

        public bool IsDue(DateTime now)
        {
            return !IsSameDay(lastExecution, now) && now.TimeOfDay.Hours >= 11;
        }

        private bool IsSameDay(DateTime lastExecution, DateTime now)
        {
            return lastExecution.Year == now.Year &&
                lastExecution.Month == now.Month &&
                lastExecution.Day == now.Day;
        }
        private string GetSubject() => $"{configuration.SubjectTag} Re-send ({DateTime.Now.ToString("dd/MM/yy")})";
    }
}
