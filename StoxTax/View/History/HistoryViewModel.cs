using Common.Database;
using Common.UserInterface.Log;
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
        }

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
            new GroupingOption("Depot", "DepotNumber", "TradingTime"),
            new GroupingOption("Transaction type", "Type", "TradingTime"),
            new GroupingOption("Name", "Name", "TradingTime"),
        };
        public GroupingOption SelectedGrouping
        {
            get
            {
                return selectedGroupingOption;
            }
            set
            {
                Transactions.GroupDescriptions.Clear();
                selectedGroupingOption = value;
                if (!selectedGroupingOption.NoGrouping)
                {
                    Transactions.GroupDescriptions.Add(selectedGroupingOption.GroupDescription);
                }
            }
        }

        private async Task OnLoadAsync(object arg)
        {
            try
            {
                using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(2)))
                {
                    var transactions = await transactionsComponent.GetAllItemsAsync(tokenSource.Token);
                    RefreshCollectionView(transactions);
                    RefrestDepots(transactions);
                }
            }
            catch (TaskCanceledException)
            {
                await logger.LogErrorAsync("Transaction query has timed out.");
            }
            catch (Exception ex)
            {
                await logger.LogErrorAsync("Error during querying transactions", ex);
            }
        }

        private void RefrestDepots(IReadOnlyCollection<Transaction> transactions)
        {
            DepotOptions.Clear();
            DepotOptions.Add(AllDepot);
            DepotOptions.AddRange(transactions.Select(t => t.DepotNumber).Distinct());
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(DepotOptions)));
        }

        private void RefreshCollectionView(IReadOnlyCollection<Transaction> transactions)
        {
            Transactions = CollectionViewSource.GetDefaultView(transactions);
            Transactions.SortDescriptions.Add(new SortDescription("TradingTime", ListSortDirection.Descending));
            Transactions.Filter = TransactionFilter;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Transactions)));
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
    }
}
