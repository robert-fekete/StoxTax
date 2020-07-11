using Common.Database;
using Common.UserInterface.Log;
using Common.UserInterface.Utils;
using StoxTax.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;

namespace StoxTax.View.Inventory
{
    class InventoryViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly IDatabaseComponent<Transaction> transactionsComponent;
        private readonly ILogger logger;

        public InventoryViewModel(IDatabaseComponent<Transaction> transactionsComponent, ILogger logger)
        {
            this.transactionsComponent = transactionsComponent;
            this.logger = logger;

            InventoryItems = new CollectionViewSource().View;

            LoadedCommand = new CustomCommand(OnLoadedAsync, logger);
        }

        public ICommand LoadedCommand { get; }
        public ICollectionView InventoryItems { get; private set; }

        private async Task OnLoadedAsync(object arg)
        {
            try
            {
                using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(2)))
                {
                    var transactions = await transactionsComponent.GetAllItemsAsync(tokenSource.Token);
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
            await logger.LogDebugAsync("Loaded transactions for inventory");
        }

        private void RefreshCollectionView(IReadOnlyCollection<Transaction> transactions)
        {
            var inventoryItems = CalculateInventory(transactions);
            // Has to fire before setting the sorting, otherwise SortingDescription becomes empty when PropertyChanged is fired...
            InventoryItems = CollectionViewSource.GetDefaultView(inventoryItems);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(InventoryItems)));

            InventoryItems.SortDescriptions.Add(new SortDescription("Name", ListSortDirection.Ascending));
            InventoryItems.Refresh();
        }

        private IReadOnlyCollection<InventoryItem> CalculateInventory(IReadOnlyCollection<Transaction> transactions)
        {
            var inventory = new List<InventoryItem>();
            foreach(var transaction in transactions)
            {
                if (transaction.Type == TransactionType.Dividend)
                {
                    continue;
                }

                var stockPriceDkk = Math.Round(transaction.StockPrice * transaction.ExchangeRate, 2);
                var item = new InventoryItem(transaction.Name,
                                             transaction.DepotNumber,
                                             transaction.Amount,
                                             new Price(stockPriceDkk, transaction.StockPrice, transaction.OriginalCurrency));
                inventory.Add(item);
            }

            return inventory;
        }
    }
}
