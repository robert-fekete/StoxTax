using Common.Database;
using Common.Primitives.Log;
using Common.UserInterface.ModalWindows;
using Common.UserInterface.Utils;
using StoxTax.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;

namespace StoxTax.View.History
{
    class HistoryViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private const string AllDepot = "All";

        private GroupingOption selectedGroupingOption;
        private string selectedDepot;
        private Transaction? selectedTransaction;
        private readonly IDatabaseComponent<Transaction> transactionsComponent;
        private readonly ILogger logger;

        public HistoryViewModel(IDatabaseComponent<Transaction> transactionsComponent, ILogger logger)
        {
            this.transactionsComponent = transactionsComponent;
            this.logger = logger;

            Transactions = new CollectionViewSource().View;

            selectedGroupingOption = GroupingOptions.First();
            selectedDepot = DepotOptions.First();

            LoadedCommand = new CustomCommand(OnLoadAsync, logger);
            BackToHistoryCommand = new CustomCommand(BackToHistory, logger);
            OpenDetailsCommand = new CustomCommand(OpenDetails, logger);
        }

        public ICommand OpenDetailsCommand { get; }
        public ICommand BackToHistoryCommand { get; }
        public ICommand LoadedCommand { get; }
        public ICollectionView Transactions { get; private set; }

        public List<string> DepotOptions { get; } = new List<string> { AllDepot };
        public string SelectedDepot
        {
            get => selectedDepot;
            set
            {
                selectedDepot = value;
                Transactions.Refresh();
            }
        }

        public IEnumerable<GroupingOption> GroupingOptions { get; } = new[]
        {
            new GroupingOption("None"),
            new GroupingOption("Depot", nameof(Transaction.DepotNumber)),
            new GroupingOption("Transaction type", nameof(Transaction.Type)),
            new GroupingOption("Name", nameof(Transaction.Name)),
        };
        public GroupingOption SelectedGrouping
        {
            get
            {
                return selectedGroupingOption;
            }
            set
            {
                selectedGroupingOption = value;
                RefreshGrouping();
            }
        }

        public Transaction? SelectedTransaction
        {
            get => selectedTransaction;
            set
            {
                selectedTransaction = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedTransaction)));
            }
        }

        private SortDescription DefaultSorting => new SortDescription(nameof(Transaction.TradingTime), ListSortDirection.Descending);

        private async Task OnLoadAsync(object arg)
        {
            selectedGroupingOption = GroupingOptions.First();
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedGrouping)));
            selectedDepot = AllDepot;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedDepot)));

            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
            {
                try
                {
                    var loadDialog = new LoadingWindow("Loading...");
                    var task = Task.Run(async () => await transactionsComponent.GetAllItemsAsync(tokenSource.Token), tokenSource.Token);
                    var transactions = await loadDialog.ShowDialogAsync(task);

                    RefreshCollectionView(transactions);
                    RefrestDepots(transactions);
                }
                catch (TaskCanceledException)
                {
                    await logger.LogErrorAsync("Transaction query has timed out.", tokenSource.Token);
                }
                catch (Exception ex)
                {
                    await logger.LogErrorAsync("Error during querying transactions", ex, tokenSource.Token);
                }
            }
        }

        private void RefrestDepots(IReadOnlyCollection<Transaction> transactions)
        {
            DepotOptions.Clear();
            DepotOptions.Add(AllDepot);
            DepotOptions.AddRange(transactions.Select(t => t.DepotNumber).Distinct().OrderBy(n => n));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DepotOptions)));
        }

        private void RefreshCollectionView(IReadOnlyCollection<Transaction> transactions)
        {
            // Has to fire before setting the sorting, otherwise SortingDescription becomes empty when PropertyChanged is fired...
            Transactions = CollectionViewSource.GetDefaultView(transactions);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Transactions)));

            Transactions.SortDescriptions.Add(DefaultSorting);
            Transactions.Filter = TransactionFilter;
            Transactions.Refresh();
        }

        private void RefreshGrouping()
        {
            Transactions.GroupDescriptions.Clear();
            Transactions.SortDescriptions.Clear();
            if (selectedGroupingOption.NoGrouping)
            {
                Transactions.SortDescriptions.Add(DefaultSorting);
            }
            else
            {
                Transactions.GroupDescriptions.Add(selectedGroupingOption.GroupDescription);
                Transactions.SortDescriptions.Add(new SortDescription(selectedGroupingOption.Grouping, ListSortDirection.Ascending));
                Transactions.SortDescriptions.Add(DefaultSorting);
            }
        }

        private bool TransactionFilter(object obj)
        {
            if (obj is Transaction transaction)
            {
                return TransactionFilter(transaction);
            }
            return true;
        }

        private bool TransactionFilter(Transaction transaction)
        {
            return SelectedDepot == AllDepot || transaction.DepotNumber == SelectedDepot;
        }

        private Task BackToHistory(object arg)
        {
            SelectedTransaction = null;

            return Task.CompletedTask;
        }

        private Task OpenDetails(object arg)
        {
            if (arg is Transaction transaction)
            {
                SelectedTransaction = transaction;
            }

            return Task.CompletedTask;
        }
    }
}
