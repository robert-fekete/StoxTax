using Common.Primitives.Log;
using Common.UserInterface.Charts.DataTransformers;
using Common.UserInterface.ModalWindows;
using Common.UserInterface.Utils;
using StoxTax.Apis.CapitalGain;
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
        private readonly CapitalGainApiClient client;
        private readonly ILogger logger;

        private List<CapitalGainViewModel> data = new List<CapitalGainViewModel>();
        private bool isLoading;
        private bool isEditing;

        public CapitalGainMenuViewModel(CapitalGainApiClient client, ILogger logger)
        {
            this.client = client;
            this.logger = logger;

            CapitalDataView = new CollectionViewSource().View;

            LoadedCommand = new CustomCommand(OnLoadAsync, logger);
            AddCapitalDataSuccessCommand = new CustomCommand(AddCapitalDataSuccessAsync, logger);
            AddCapitalDataFailureCommand = new CustomCommand(AddCapitalDataFailureAsync, logger);
            DeleteCapitalDataCommand = new CustomCommand(DeleteCapitalGainAsync, logger);
        }

        public ICommand LoadedCommand { get; }
        public ICommand AddCapitalDataSuccessCommand { get; }
        public ICommand AddCapitalDataFailureCommand { get; }
        public ICommand DeleteCapitalDataCommand { get; }
        public IDataTransformer? DateDataTransformer { get; set; }
        public IDataTransformer? AmountDataTransformer { get; set; }
        public IDataTransformer? DepotAmountDataTransformer { get; set; }
        public ICollectionView CapitalDataView { get; private set; }
        public IEnumerable<(object X, object Y)>? CapitalData { get; set; }
        public IEnumerable<(object X, object Y)>? DepotCapitalData { get; set; }
        public AddCapitalGainViewModel? NewCapitalData { get; private set; }
        public bool IsEditing 
        {
            get => isEditing;
            set
            {
                isEditing = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsEditing)));
            }
        }
        public bool IsLoading
        {
            get => isLoading;
            set
            {
                isLoading = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsLoading)));
            }
        }

        private async Task OnLoadAsync(object arg)
        {
            try
            {
                using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
                {
                    IsLoading = true;
                    var loadDialog = new LoadingWindow("Loading capital data...");
                    var task = Task.Run(async () => await client.ReadAllCapitalGainAsync(tokenSource.Token), tokenSource.Token);
                    var data = await loadDialog.ShowDialogAsync(task);
                    RefreshCollectionView(data);
                    RefreshCharts(data);

                    var loadDialog2 = new LoadingWindow("Loading accounts...");
                    var task2 = Task.Run(async () => await client.GetAccountNamesAsync(tokenSource.Token), tokenSource.Token);
                    var accountResult = await loadDialog2.ShowDialogAsync(task2);
                    accounts.Clear();
                    accounts.AddRange(accountResult);
                    ResetNewCapitalData();
                    IsLoading = false;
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
        
        // TODO Toggle for edit
        // TODO Add date for "Add capital data"
        // TODO Add refresh button?
        private void RefreshCollectionView(IReadOnlyCollection<CapitalData> capitalData)
        {
            data = capitalData.Select(c => new CapitalGainViewModel(c)).ToList();
            // Has to fire before setting the sorting, otherwise SortingDescription becomes empty when PropertyChanged is fired...
            CapitalDataView = CollectionViewSource.GetDefaultView(data);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CapitalDataView)));

            CapitalDataView.GroupDescriptions.Add(new PropertyGroupDescription(nameof(CapitalGainViewModel.DateDisplay)));
            CapitalDataView.SortDescriptions.Add(new SortDescription(nameof(CapitalGainViewModel.DateDisplay), ListSortDirection.Descending));
            CapitalDataView.SortDescriptions.Add(new SortDescription(nameof(CapitalGainViewModel.AccountName), ListSortDirection.Ascending));
            CapitalDataView.Refresh();
        }

        private void RefreshCharts(IReadOnlyCollection<CapitalData> capitalData)
        {
            var aggregatedData = capitalData.GroupBy(d => d.Date)
                                                        .Select<IGrouping<DateTime, CapitalData>, (DateTime Date, int Amount)>(g => (g.Key, g.Sum(d => d.Amount)));
            var aggregatedDepotData = capitalData.Where(d => d.AccountName.EndsWith("depot"))
                                                 .GroupBy(d => d.Date)
                                                 .Select<IGrouping<DateTime, CapitalData>, (DateTime Date, int Amount)>(g => (g.Key, g.Sum(d => d.Amount)));

            var minDate = aggregatedData.Min(d => d.Date);
            var maxDate = aggregatedData.Max(d => d.Date);
            DateDataTransformer = new DateDataTransformer(minDate, maxDate);

            var minAmount = aggregatedData.Min(d => d.Amount);
            var maxAmount = aggregatedData.Max(d => d.Amount);
            AmountDataTransformer = new IntegerDataTransformer(minAmount, maxAmount);

            var minDepotAmount = aggregatedDepotData.Min(d => d.Amount);
            var maxDepotAmount = aggregatedDepotData.Max(d => d.Amount);
            DepotAmountDataTransformer = new IntegerDataTransformer(minDepotAmount, maxDepotAmount);

            CapitalData = aggregatedData.Select<(DateTime, int), (object, object)>(d => d).ToArray();
            DepotCapitalData = aggregatedDepotData.Select<(DateTime, int), (object, object)>(d => d).ToArray();

            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DateDataTransformer)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AmountDataTransformer)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DepotAmountDataTransformer)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CapitalData)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DepotCapitalData)));
        }

        private async Task DeleteCapitalGainAsync(object arg)
        {
            if (arg is CapitalGainViewModel capitalGain)
            {
                using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
                {
                    await DeleteCapitalGainItemAsync(capitalGain, tokenSource.Token);
                    CapitalDataView.Refresh();
                }
            }
            else if (arg is CollectionViewGroup group)
            {
                using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
                {
                    foreach (var item in group.Items)
                    {
                        if (item is CapitalGainViewModel capitalGainItem)
                        {
                            await DeleteCapitalGainItemAsync(capitalGainItem, tokenSource.Token);
                        }
                    }
                }
                CapitalDataView.Refresh();
            }
        }

        private async Task DeleteCapitalGainItemAsync(CapitalGainViewModel capitalGain, CancellationToken cancellationToken)
        {
            await client.DeleteCapitalGainAsync(capitalGain.Id, cancellationToken);
            data.Remove(capitalGain);
        }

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

                foreach (var capitalData in addCapitalData.Accounts)
                {
                    CapitalData newCapitalData = new CapitalData(capitalData.AccountName, capitalData.Amount, capitalData.Date);
                    await client.AddCapitalGainAsync(newCapitalData, tokenSource.Token);
                    data.Add(capitalData);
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
