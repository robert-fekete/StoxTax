using Common.UserInterface.Log;
using Common.UserInterface.ModalWindows;
using Common.UserInterface.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;

namespace StoxTax.View.Alarms
{
    class AlarmsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly AlarmsClient client;
        private readonly AddAlarmViewModel addAlarmViewModel;
        private readonly ILogger logger;

        public AlarmsViewModel(AlarmsClient client, AddAlarmViewModel addAlarmViewModel, ILogger logger)
        {
            this.client = client;
            this.addAlarmViewModel = addAlarmViewModel;
            this.logger = logger;

            Alarms = new CollectionViewSource().View;

            LoadedCommand = new CustomCommand(OnLoadAsync, logger);
            AddAlarmSuccessCommand = new CustomCommand(AddAlarmSuccessAsync, logger);
            AddAlarmFailureCommand = new CustomCommand(AddAlarmFailureAsync, logger);
            DeleteAlarmCommand = new CustomCommand(DeleteAlarmAsync, logger);
        }

        public ICommand LoadedCommand { get; }
        public ICommand AddAlarmSuccessCommand { get; }
        public ICommand AddAlarmFailureCommand { get; }
        public ICommand DeleteAlarmCommand { get; }
        public ICollectionView Alarms { get; private set; }
        public AlarmViewModel NewAlarm => new AlarmViewModel();
        
        private async Task OnLoadAsync(object arg)
        {
            try
            {
                using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
                {
                    var loadDialog = new LoadingWindow("Loading...");
                    var task = Task.Run(async () => await client.GetAllAlarmsAsync(tokenSource.Token), tokenSource.Token);
                    var alarms = await loadDialog.ShowDialogAsync(task);

                    RefreshCollectionView(alarms);
                }
            }
            catch (TaskCanceledException)
            {
                await logger.LogErrorAsync("Fetching alarms has timed out.");
            }
            catch (Exception ex)
            {
                await logger.LogErrorAsync("Error during fetching alarms", ex);
            }
        }

        private void RefreshCollectionView(IReadOnlyCollection<Alarm> alarms)
        {
            Alarms = CollectionViewSource.GetDefaultView(alarms);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Alarms))); // TODO maybe remove this?

            Alarms.Refresh();
        }

        private async Task DeleteAlarmAsync(object arg)
        {
            if (!(arg is Alarm alarm))
            {
                return;
            }

            var confirmation = new ConfirmationWindow("Delete Alarm", $"Do you want to delete '{alarm.Name}'?");
            var toDelete = confirmation.ShowDialog() ?? false;
            if (!toDelete)
            {
                return;
            }

            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
            {
                await client.DeleteAlarmAsync(alarm.ID, tokenSource.Token);
                // TODO Maybe remove item from "Alarms" property?
                Alarms.Refresh();
            }
        }

        private async Task AddAlarmSuccessAsync(object arg)
        {
            if (!(arg is AlarmViewModel alarm))
            {
                return;
            }

            await addAlarmViewModel.AddAlarmAsync(alarm);

            // TODO Maybe add item to"Alarms" property?
            Alarms.Refresh();
            ResetAlarm();
        }

        private Task AddAlarmFailureAsync(object arg)
        {
            ResetAlarm();
            return Task.CompletedTask;
        }

        private void ResetAlarm()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Alarm)));
        }
    }
}
