using Common.Database;
using Common.Primitives.Log;
using Common.UserInterface.ModalWindows;
using Common.UserInterface.Utils;
using StoxTax.Core;
using StoxTax.Core.Accounting;
using StoxTax.Core.StockPrice;
using StoxTax.View.Alarms.AddAlarm;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;

namespace StoxTax.View.Inventory
{
    class InventoryMenuViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly AccountingProvider accountingProvider;
        private readonly ILogger logger;

        public InventoryMenuViewModel(AccountingProvider accountingProvider,
                                      AddAlarmCommand addAlarmCommand,
                                      StockPriceProvider stockPriceProvider,
                                      ExchangeRateProvider exchangeRateProvider,
                                      ILogger logger)
        {
            this.accountingProvider = accountingProvider;
            this.logger = logger;
            AddAlarmCommand = addAlarmCommand;
            StockPriceProvider = stockPriceProvider;
            ExchangeRateProvider = exchangeRateProvider;

            InventoryItems = new CollectionViewSource().View;

            LoadedCommand = new CustomCommand(OnLoadedAsync, logger);
        }

        public ICommand LoadedCommand { get; }
        public AddAlarmCommand AddAlarmCommand { get; }
        public StockPriceProvider StockPriceProvider { get; }
        public ExchangeRateProvider ExchangeRateProvider { get; }
        public ICollectionView InventoryItems { get; private set; }

        public bool IsGrouped
        {
            set
            {
                RefreshGrouping(value);
            }
        }

        private SortDescription DefaultSorting => new SortDescription(nameof(InventoryItem.Name), ListSortDirection.Ascending);


        private async Task OnLoadedAsync(object arg)
        {
            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
            {
                try
                {
                    var loadingDialog = new LoadingWindow("Loading...");
                    var task = Task.Run(async () => await accountingProvider.CalculateInventoryAsync(tokenSource.Token), tokenSource.Token);
                    var inventoryItems = await loadingDialog.ShowDialogAsync(task);
                    
                    RefreshCollectionView(inventoryItems);
                }
                catch (TaskCanceledException)
                {
                    await logger.LogErrorAsync("Inventory query has timed out.", tokenSource.Token);
                }
                catch (Exception ex)
                {
                    await logger.LogErrorAsync("Error during calculating inventory", ex, tokenSource.Token);
                }
                await logger.LogDebugAsync("Loaded inventory", tokenSource.Token);
            }
        }

        private void RefreshCollectionView(IReadOnlyCollection<InventoryItem> inventoryItems)
        {
            // Has to fire before setting the sorting, otherwise SortingDescription becomes empty when PropertyChanged is fired...
            InventoryItems = CollectionViewSource.GetDefaultView(inventoryItems);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(InventoryItems)));

            InventoryItems.SortDescriptions.Add(DefaultSorting);
            InventoryItems.Refresh();
        }

        private void RefreshGrouping(bool isGrouped)
        {
            if (InventoryItems is null)
            {
                return;
            }

            InventoryItems.GroupDescriptions.Clear();
            InventoryItems.SortDescriptions.Clear();
            if (isGrouped)
            {
                InventoryItems.GroupDescriptions.Add(new PropertyGroupDescription(nameof(InventoryItem.DepotNumber)));
                InventoryItems.SortDescriptions.Add(new SortDescription(nameof(InventoryItem.DepotNumber), ListSortDirection.Ascending));
                InventoryItems.SortDescriptions.Add(DefaultSorting);
            }
            else
            {
                InventoryItems.SortDescriptions.Add(DefaultSorting);
            }
        }
    }
}
