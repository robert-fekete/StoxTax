using Common.Database;
using Common.Primitives.Log;
using Common.UserInterface.ModalWindows;
using Common.UserInterface.TabView;
using Common.UserInterface.Utils;
using StoxTax.Core;
using StoxTax.Core.Accounting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace StoxTax.View.Sales
{
    class SalesMenuViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly IDatabaseComponent<Transaction> transactionsComponent;
        private readonly SalesCalculator calculator;
        private readonly ILogger logger;

        private HomogenousTabItem<SalesViewModel>? selectedTab;

        public SalesMenuViewModel(IDatabaseComponent<Transaction> transactionsComponent,
                                  SalesCalculator calculator,
                                  ILogger logger)
        {
            this.transactionsComponent = transactionsComponent;
            this.calculator = calculator;
            this.logger = logger;

            Tabs = new HomogenousTabItem<SalesViewModel>[0];
            LoadedCommand = new CustomCommand(OnLoadedAsync, logger);
        }

        public ICommand LoadedCommand { get; }
        public IEnumerable<HomogenousTabItem<SalesViewModel>> Tabs { get; private set; }
        public decimal? TotalProfit => SelectedTab?.TypedData?.TotalProfit;

        public bool IsGrouped
        {
            set
            {
                foreach (var tab in Tabs)
                {
                    tab.TypedData.IsGrouped = value;
                }
            }
        }

        public HomogenousTabItem<SalesViewModel>? SelectedTab
        {
            get => selectedTab;
            set
            {
                selectedTab = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TotalProfit)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedTab)));
            }
        }


        private async Task OnLoadedAsync(object arg)
        {
            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(2)))
            {
                try
                {
                    var loadingDialog = new LoadingWindow("Loading...");
                    var task = Task.Run(async () => await transactionsComponent.GetAllItemsAsync(tokenSource.Token), tokenSource.Token);
                    var transactions = await loadingDialog.ShowDialogAsync(task);
                    InitializeTabs(transactions);
                }
                catch (TaskCanceledException)
                {
                    await logger.LogErrorAsync("Transaction query has timed out.", tokenSource.Token);
                }
                catch (Exception ex)
                {
                    await logger.LogErrorAsync("Error during querying transactions", ex, tokenSource.Token);
                }
                await logger.LogDebugAsync("Loaded transactions for sales", tokenSource.Token);
            }
        }

        private void InitializeTabs(IReadOnlyCollection<Transaction> transactions)
        {
            var tabs = new List<HomogenousTabItem<SalesViewModel>>();
            var salesItems = CalculateSalesItems(transactions);
            var groups = salesItems.GroupBy(t => t.TradingTime.Year).OrderBy(g => g.Key);
            foreach (var group in groups)
            {
                var tab = new HomogenousTabItem<SalesViewModel>(group.Key.ToString(), new SalesViewModel(group.ToArray()));
                tabs.Add(tab);
            }

            Tabs = tabs;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Tabs)));

            SelectedTab = Tabs.LastOrDefault();
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedTab)));
        }

        private IReadOnlyCollection<SalesItem> CalculateSalesItems(IEnumerable<Transaction> transactions)
        {
            var groups = transactions.Where(t => t.Type != TransactionType.Dividend)
                                     .GroupBy(t => (t.DepotNumber, t.Name));

            var sales = new List<SalesItem>();
            foreach (var group in groups)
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
