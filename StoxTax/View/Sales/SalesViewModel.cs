using StoxTax.Core.Accounting;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;

namespace StoxTax.View.Sales
{
    class SalesViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        public SalesViewModel(IReadOnlyCollection<SalesItem> salesItems)
        {
            SalesItems = CollectionViewSource.GetDefaultView(salesItems);
            InitializeCollectionView();

            TotalProfit = decimal.Round(salesItems.Sum(i => i.Value), 2);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(TotalProfit)));
        }

        public ICollectionView SalesItems { get; private set; }
        public decimal TotalProfit { get; private set; }

        public bool IsGrouped
        {
            set
            {
                RefreshGrouping(value);
            }
        }

        private SortDescription DefaultSorting => new SortDescription(nameof(SalesItem.TradingTime), ListSortDirection.Descending);


        private void InitializeCollectionView()
        {
            SalesItems.SortDescriptions.Add(DefaultSorting);
            SalesItems.Refresh();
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
    }
}
