using Common.Primitives.Log;
using Common.UserInterface.ModalWindows;
using Common.UserInterface.Utils;
using StoxTax.Apis.CapitalData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;

namespace StoxTax.View.CapitalData
{
    class CapitalDataMenuViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly CapitalDataApiClient client;
        private readonly ILogger logger;

        private List<CapitalDataViewModel> data = new List<CapitalDataViewModel>();

        public CapitalDataMenuViewModel(CapitalDataApiClient client, ILogger logger)
        {
            this.client = client;
            this.logger = logger;

            CapitalDataView = new CollectionViewSource().View;

            LoadedCommand = new CustomCommand(OnLoadAsync, logger);
            //AddCapitalDataSuccessCommand = new CustomCommand(AddCapitalDataSuccessAsync, logger);
            //AddCapitalDataFailureCommand = new CustomCommand(AddCapitalDataFailureAsync, logger);
        }

        public ICommand LoadedCommand { get; }
        public ICommand AddCapitalDataSuccessCommand { get; }
        public ICommand AddCapitalDataFailureCommand { get; }
        public ICollectionView CapitalDataView { get; private set; }
        public AddCapitalDataViewModel? NewCapitalData { get; }
        
        private async Task OnLoadAsync(object arg)
        {
            try
            {
                using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
                {
                    var loadDialog = new LoadingWindow("Loading...");
                    var task = Task.Run(async () => await client.ReadAllCapitalDataAsync(tokenSource.Token), tokenSource.Token);
                    var data = await loadDialog.ShowDialogAsync(task);

                    RefreshCollectionView(data);
                }
            }
            catch (TaskCanceledException)
            {
                await logger.LogErrorAsync("Fetching capital data has timed out.");
            }
            catch (Exception ex)
            {
                await logger.LogErrorAsync("Error during fetching capital data", ex);
            }
        }

        private void RefreshCollectionView(IReadOnlyCollection<Apis.CapitalData.CapitalData> capitalData)
        {
            data = capitalData.Select(c => new CapitalDataViewModel(c)).ToList();
            CapitalDataView = CollectionViewSource.GetDefaultView(data);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CapitalDataView)));

            CapitalDataView.Refresh();
        }

        //private async Task DeleteAlarmAsync(object arg)
        //{
        //    if (!(arg is AddCapitalDataViewModel alarm))
        //    {
        //        return;
        //    }

        //    using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
        //    {
        //        await client.DeleteAlarmAsync(alarm.ID, tokenSource.Token);
        //        alarms.Remove(alarm);
        //        CapitalDataView.Refresh();
        //    }
        //}

        //private async Task AddCapitalDataSuccessAsync(object arg)
        //{
        //    if (!(arg is AddCapitalDataViewModel alarm))
        //    {
        //        return;
        //    }

        //    await addAlarmViewModel.AddAlarmAsync(alarm);

        //    alarms.Add(alarm);
        //    CapitalDataView.Refresh();
        //    ResetAlarm();
        //}

        //private Task AddCapitalDataFailureAsync(object arg)
        //{
        //    ResetAlarm();
        //    return Task.CompletedTask;
        //}

        private void ResetAlarm()
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NewCapitalData)));
        }
    }
}
