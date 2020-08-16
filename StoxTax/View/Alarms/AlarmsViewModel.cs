using Common.UserInterface.Log;
using Common.UserInterface.ModalWindows;
using Common.UserInterface.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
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
        private readonly ILogger logger;

        public AlarmsViewModel(AlarmsClient client, ILogger logger)
        {
            this.client = client;
            this.logger = logger;

            Alarms = new CollectionViewSource().View;

            LoadedCommand = new CustomCommand(OnLoadAsync, logger);
            DeleteAlarmCommand = new CustomCommand(DeleteAlarmAsync, logger);
        }

        public ICommand LoadedCommand { get; }
        public ICommand DeleteAlarmCommand { get; }
        public ICollectionView Alarms { get; private set; }
        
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
                // TODO Maybe remove from "Alarms"?
                Alarms.Refresh();
            }
        }
    }
}
