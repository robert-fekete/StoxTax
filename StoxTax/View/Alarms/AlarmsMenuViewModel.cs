using Common.Primitives.Log;
using Common.UserInterface.ModalWindows;
using Common.UserInterface.Utils;
using StoxTax.Apis.Alarms;
using StoxTax.View.Alarms.AddAlarm;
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
    class AlarmsMenuViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly AlarmsApiClient client;
        private readonly ILogger logger;

        private AddAlarmCommand addAlarmCommand;
        private List<AlarmViewModel> alarms = new List<AlarmViewModel>();

        public AlarmsMenuViewModel(AlarmsApiClient client, AddAlarmCommand addAlarmCommand, ILogger logger)
        {
            this.client = client;
            this.logger = logger;
            this.addAlarmCommand = addAlarmCommand;

            AlarmsView = new CollectionViewSource().View;

            LoadedCommand = new CustomCommand(OnLoadAsync, logger);
            AddAlarmCommand = new CustomCommand(AddAlarmAsync, logger);
            DeleteAlarmCommand = new CustomCommand(DeleteAlarmAsync, logger);
        }

        public ICommand LoadedCommand { get; }
        public ICommand AddAlarmCommand { get; }
        public ICommand DeleteAlarmCommand { get; }
        public ICollectionView AlarmsView { get; private set; }
        public AddAlarmViewModel NewAlarm { get; } = new AddAlarmViewModel();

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

        private async Task AddAlarmAsync(object arg)
        {
            if (arg is AddAlarmViewModel)
            {
                await addAlarmCommand.AddAlarmSuccessAsync(arg);

                await OnLoadAsync(arg);
            }
        }
    }
}
