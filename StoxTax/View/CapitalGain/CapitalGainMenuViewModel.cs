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

namespace StoxTax.View.CapitalGain
{
    class CapitalGainMenuViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly List<string> accounts = new List<string>();
        private readonly CapitalDataApiClient client;
        private readonly ILogger logger;

        private List<CapitalGainViewModel> data = new List<CapitalGainViewModel>();

        public CapitalGainMenuViewModel(CapitalDataApiClient client, ILogger logger)
        {
            this.client = client;
            this.logger = logger;

            CapitalDataView = new CollectionViewSource().View;

            LoadedCommand = new CustomCommand(OnLoadAsync, logger);
            AddCapitalDataSuccessCommand = new CustomCommand(AddCapitalDataSuccessAsync, logger);
            AddCapitalDataFailureCommand = new CustomCommand(AddCapitalDataFailureAsync, logger);
        }

        public ICommand LoadedCommand { get; }
        public ICommand AddCapitalDataSuccessCommand { get; }
        public ICommand AddCapitalDataFailureCommand { get; }
        public ICollectionView CapitalDataView { get; private set; }
        public AddCapitalGainViewModel? NewCapitalData { get; private set; }
        
        private async Task OnLoadAsync(object arg)
        {
            try
            {
                using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
                {
                    var loadDialog = new LoadingWindow("Loading capital data...");
                    var task = Task.Run(async () => await client.ReadAllCapitalDataAsync(tokenSource.Token), tokenSource.Token);
                    var data = await loadDialog.ShowDialogAsync(task);
                    RefreshCollectionView(data);
                    
                    var loadDialog2 = new LoadingWindow("Loading accounts...");
                    var task2 = Task.Run(async () => await client.GetAccountNamesAsync(tokenSource.Token), tokenSource.Token);
                    var accountResult = await loadDialog2.ShowDialogAsync(task2);
                    accounts.Clear();
                    accounts.AddRange(accountResult);
                    ResetNewCapitalData();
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
            data = capitalData.Select(c => new CapitalGainViewModel(c)).ToList();
            // Has to fire before setting the sorting, otherwise SortingDescription becomes empty when PropertyChanged is fired...
            CapitalDataView = CollectionViewSource.GetDefaultView(data);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CapitalDataView)));

            CapitalDataView.SortDescriptions.Add(new SortDescription(nameof(CapitalGainViewModel.Date), ListSortDirection.Descending));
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

        private async Task AddCapitalDataSuccessAsync(object arg)
        {
            if (!(arg is AddCapitalGainViewModel addCapitalData))
            {
                return;
            }

            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
            {
                if (!addCapitalData.IsValid(out var message))
                {
                    await logger.LogInfoAsync($"Invalid capital data wasn't saved: {message}", tokenSource.Token);
                    return;
                }

                foreach (var account in addCapitalData.Accounts)
                {
                    Apis.CapitalData.CapitalData newCapitalData = new Apis.CapitalData.CapitalData(account.AccountName, int.Parse(account.Amount), account.Date);
                    await client.AddCapitalDataAsync(newCapitalData, tokenSource.Token);
                    data.Add(new CapitalGainViewModel(newCapitalData));
                }

            }

            CapitalDataView.Refresh();
            ResetNewCapitalData();
        }

        private Task AddCapitalDataFailureAsync(object arg)
        {
            ResetNewCapitalData();
            return Task.CompletedTask;
        }

        private void ResetNewCapitalData()
        {
            NewCapitalData = new AddCapitalGainViewModel(accounts);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(NewCapitalData)));
        }
    }
}
