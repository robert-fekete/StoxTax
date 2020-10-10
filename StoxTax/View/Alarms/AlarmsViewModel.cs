using Common.Primitives.Log;
using Common.UserInterface.ModalWindows;
using Common.UserInterface.Utils;
using StoxTax.Apis.Alarms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;

namespace StoxTax.View.Alarms
{
    class AlarmsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly AlarmsApiClient client;
        private readonly AddAlarmViewModel addAlarmViewModel;
        private readonly ILogger logger;

        private List<AlarmViewModel> alarms = new List<AlarmViewModel>();

        public AlarmsViewModel(AlarmsApiClient client, AddAlarmViewModel addAlarmViewModel, ILogger logger)
        {
            this.client = client;
            this.addAlarmViewModel = addAlarmViewModel;
            this.logger = logger;

            AlarmsView = new CollectionViewSource().View;

            LoadedCommand = new CustomCommand(OnLoadAsync, logger);
            AddAlarmSuccessCommand = new CustomCommand(AddAlarmSuccessAsync, logger);
            AddAlarmFailureCommand = new CustomCommand(AddAlarmFailureAsync, logger);
            DeleteAlarmCommand = new CustomCommand(DeleteAlarmAsync, logger);
        }

        public ICommand LoadedCommand { get; }
        public ICommand AddAlarmSuccessCommand { get; }
        public ICommand AddAlarmFailureCommand { get; }
        public ICommand DeleteAlarmCommand { get; }
        public ICollectionView AlarmsView { get; private set; }
        public AlarmViewModel NewAlarm => new AlarmViewModel();

        private async Task OnLoadAsync(object arg)
        {
            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
            {
                try
                {
                    var loadDialog = new LoadingWindow("Loading...");
                    var task = Task.Run(async () => await client.ReadAllAlarmsAsync(tokenSource.Token), tokenSource.Token);
                    var alarms = await loadDialog.ShowDialogAsync(task);

                    RefreshCollectionView(alarms);
                }
                catch (TaskCanceledException)
                {
                    await logger.LogErrorAsync("Fetching alarms has timed out.", tokenSource.Token);
                }
                catch (Exception ex)
                {
                    await logger.LogErrorAsync("Error during fetching alarms", ex, tokenSource.Token);
                }
            }
        }

        private void RefreshCollectionView(IReadOnlyCollection<Alarm> alarmData)
        {
            alarms = alarmData.Select(a => new AlarmViewModel(a)).ToList();
            AlarmsView = CollectionViewSource.GetDefaultView(alarms);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AlarmsView)));

            AlarmsView.Refresh();
        }

        private async Task DeleteAlarmAsync(object arg)
        {
            if (!(arg is AlarmViewModel alarm))
            {
                return;
            }

            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
            {
                await client.DeleteAlarmAsync(alarm.ID, tokenSource.Token);
                alarms.Remove(alarm);
                AlarmsView.Refresh();
            }
        }

        private async Task AddAlarmSuccessAsync(object arg)
        {
            if (!(arg is AlarmViewModel alarm))
            {
                return;
            }

            await addAlarmViewModel.AddAlarmAsync(alarm);

            alarms.Add(alarm);
            AlarmsView.Refresh();
            ResetAlarm();
        }

        private Task AddAlarmFailureAsync(object arg)
        {
            ResetAlarm();
            return Task.CompletedTask;
        }

        private void ResetAlarm()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NewAlarm)));
        }
    }
}
