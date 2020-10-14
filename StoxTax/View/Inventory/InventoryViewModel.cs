using Common.Database;
using Common.Primitives.Log;
using Common.UserInterface.ModalWindows;
using Common.UserInterface.Utils;
using StoxTax.Core;
using StoxTax.Core.Accounting;
using StoxTax.Core.StockPrice;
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
    class InventoryViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly InventoryProvider inventoryProvider;
        private readonly InventoryItemViewModelFactory factory;
        private readonly ILogger logger;

        public InventoryViewModel(InventoryProvider inventoryProvider,
                                  InventoryItemViewModelFactory factory,
                                  ILogger logger)
        {
            this.inventoryProvider = inventoryProvider;
            this.factory = factory;
            this.logger = logger;

            InventoryItems = new CollectionViewSource().View;

            LoadedCommand = new CustomCommand(OnLoadedAsync, logger);
        }

        public ICommand LoadedCommand { get; }
        public ICollectionView InventoryItems { get; private set; }

        public bool IsGrouped
        {
            set
            {
                RefreshGrouping(value);
            }
        }

        private SortDescription DefaultSorting => new SortDescription("Data.Name", ListSortDirection.Ascending);

        private async Task OnLoadedAsync(object arg)
        {
            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
            {
                try
                {
                    var loadingDialog = new LoadingWindow("Loading...");
                    var task = Task.Run(async () => await inventoryProvider.CalculateInventoryAsync(tokenSource.Token), tokenSource.Token);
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

        private void RefreshCollectionView(IReadOnlyCollection<InventoryItem> transactions)
        {
            var inventoryItems = transactions.Select(i => factory.Create(i));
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
                InventoryItems.GroupDescriptions.Add(new PropertyGroupDescription($"{nameof(InventoryItemViewModel.Data)}.{nameof(InventoryItem.DepotNumber)}"));
                InventoryItems.SortDescriptions.Add(new SortDescription($"{nameof(InventoryItemViewModel.Data)}.{nameof(InventoryItem.DepotNumber)}", ListSortDirection.Ascending));
                InventoryItems.SortDescriptions.Add(DefaultSorting);
            }
            else
            {
                InventoryItems.SortDescriptions.Add(DefaultSorting);
            }
        }
    }
}
