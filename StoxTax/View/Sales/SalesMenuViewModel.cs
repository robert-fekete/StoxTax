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

        private readonly AccountingProvider accountingProvider;
        private readonly ILogger logger;

        private HomogenousTabItem<SalesViewModel>? selectedTab;

        public SalesMenuViewModel(AccountingProvider accountingProvider,
                                  ILogger logger)
        {
            this.accountingProvider = accountingProvider;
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
                    var task = Task.Run(async () => await accountingProvider.CalculateSalesAsync(tokenSource.Token), tokenSource.Token);
                    var salesItem = await loadingDialog.ShowDialogAsync(task);
                    InitializeTabs(salesItem);
                }
                catch (TaskCanceledException)
                {
                    await logger.LogErrorAsync("Sales item query has timed out.", tokenSource.Token);
                }
                catch (Exception ex)
                {
                    await logger.LogErrorAsync("Error during querying sales items", ex, tokenSource.Token);
                }
                await logger.LogDebugAsync("Loaded sale items", tokenSource.Token);
            }
        }

        private void InitializeTabs(IReadOnlyCollection<SalesItem> salesItems)
        {
            var tabs = new List<HomogenousTabItem<SalesViewModel>>();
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
    }
}
