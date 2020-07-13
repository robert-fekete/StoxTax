using Common.Database;
using Common.UserInterface.Log;
using Common.UserInterface.ModalWindows;
using Common.UserInterface.Utils;
using StoxTax.Core;
using StoxTax.Core.Accounting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;

namespace StoxTax.View.Sales
{
    class SalesViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly IDatabaseComponent<Transaction> transactionsComponent;
        private readonly SalesCalculator calculator;
        private readonly ILogger logger;

        public SalesViewModel(IDatabaseComponent<Transaction> transactionsComponent,
                                  SalesCalculator calculator,
                                  ILogger logger)
        {
            this.transactionsComponent = transactionsComponent;
            this.calculator = calculator;
            this.logger = logger;

            SalesItems = new CollectionViewSource().View;

            LoadedCommand = new CustomCommand(OnLoadedAsync, logger);
        }

        public ICommand LoadedCommand { get; }
        public ICollectionView SalesItems { get; private set; }
        public decimal TotalProfit { get; private set; }

        public bool IsGrouped
        {
            set
            {
                RefreshGrouping(value);
            }
        }

        private SortDescription DefaultSorting => new SortDescription(nameof(SalesItem.SettlementDate), ListSortDirection.Descending);

        private async Task OnLoadedAsync(object arg)
        {
            try
            {
                using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(2)))
                {
                    var loadingDialog = new LoadingWindow("Loading...");
                    var task = Task.Run(async () => await transactionsComponent.GetAllItemsAsync(tokenSource.Token), tokenSource.Token);
                    var transactions = await loadingDialog.ShowDialogAsync(task);
                    RefreshCollectionView(transactions);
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
            await logger.LogDebugAsync("Loaded transactions for sales");
        }

        private void RefreshCollectionView(IReadOnlyCollection<Transaction> transactions)
        {
            var salesItems = CalculateSalesItems(transactions);
            // Has to fire before setting the sorting, otherwise SortingDescription becomes empty when PropertyChanged is fired...
            SalesItems = CollectionViewSource.GetDefaultView(salesItems);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SalesItems)));

            SalesItems.SortDescriptions.Add(DefaultSorting);
            SalesItems.Refresh();

            TotalProfit = decimal.Round(salesItems.Sum(i => i.Value), 2);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TotalProfit)));
        }

        private void RefreshGrouping(bool isGrouped)
        {
            if(SalesItems is null)
            {
                return;
            }

            SalesItems.GroupDescriptions.Clear();
            SalesItems.SortDescriptions.Clear();
            if (isGrouped)
            {
                SalesItems.GroupDescriptions.Add(new PropertyGroupDescription(nameof(SalesItem.DepotNumber)));
                SalesItems.SortDescriptions.Add(new SortDescription(nameof(SalesItem.DepotNumber), ListSortDirection.Ascending));
                SalesItems.SortDescriptions.Add(DefaultSorting);
            }
            else
            {
                SalesItems.SortDescriptions.Add(DefaultSorting);
            }
        }

        private IReadOnlyCollection<SalesItem> CalculateSalesItems(IReadOnlyCollection<Transaction> transactions)
        {
            var groups = transactions.Where(t => t.Type != TransactionType.Dividend)
                                     .GroupBy(t => (t.DepotNumber, t.Name));

            var sales = new List<SalesItem>();
            foreach(var group in groups)
            {
                var item = calculator.GetSales(group);
                if (item.Any())
                {
                    sales.AddRange(item);
                }
            }

            return sales;
        }
    }
}
