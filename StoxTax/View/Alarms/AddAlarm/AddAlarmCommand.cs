using Common.Primitives.Log;
using Common.UserInterface.Utils;
using StoxTax.Apis.Alarms;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace StoxTax.View.Alarms.AddAlarm
{
    class AddAlarmCommand : ICommand
    {
        private readonly AlarmsApiClient client;
        private readonly ILogger logger;
        private CustomCommand addCommand;

        public AddAlarmCommand(AlarmsApiClient client,
                                 ILogger logger)
        {
            this.client = client;
            this.logger = logger;

            addCommand = new CustomCommand(AddAlarmSuccessAsync, logger);
        }

        public async Task AddAlarmSuccessAsync(object arg)
        {
            if (!(arg is AddAlarmViewModel alarm))
            {
                return;
            }

            await AddAlarmAsync(alarm);
        }

        private async Task AddAlarmAsync(AddAlarmViewModel alarm)
        {
            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
            {
                if (!alarm.IsValid(out var message))
                {
                    await logger.LogInfoAsync($"Invalid alarm wasn't saved: {message}", tokenSource.Token);
                    return;
                }

                await client.AddAlarmAsync(alarm.Name!, alarm.StockSymbol!, alarm.Threshold, alarm.Currency!, alarm.Type, tokenSource.Token);
            }
        }

        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            addCommand.Execute(parameter);
        }

        public event EventHandler CanExecuteChanged
        {
            add
            {
                ((ICommand)addCommand).CanExecuteChanged += value;
            }

            remove
            {
                ((ICommand)addCommand).CanExecuteChanged -= value;
            }
        }
    }
}
