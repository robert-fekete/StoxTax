using Common.UserInterface.Log;
using Common.UserInterface.Menus;
using StoxTax.View.Alarms;
using StoxTax.View.CapitalGain;
using StoxTax.View.History;
using StoxTax.View.Import;
using StoxTax.View.Inventory;
using StoxTax.View.Overview;
using StoxTax.View.Sales;
using System.Collections.Generic;

namespace StoxTax
{
    internal class MainWindowViewModel
    {
        public MainWindowViewModel(OverviewMenuViewModel overviewViewModel,
                                   ImportViewModel importViewModel,
                                   HistoryViewModel historyViewModel,
                                   InventoryMenuViewModel inventoryViewModel,
                                   SalesMenuViewModel salesViewModel,
                                   AlarmsMenuViewModel alarmsViewModel,
                                   CapitalGainMenuViewModel capitalDataViewModel,
                                   LoggerViewModel logger)
        {
            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Overview", overviewViewModel),
                new MenuItem("Import", importViewModel),
                new MenuItem("History", historyViewModel),
                new MenuItem("Inventory", inventoryViewModel),
                new MenuItem("Sales", salesViewModel),
                new MenuItem("Alarms", alarmsViewModel),
                new MenuItem("Capital gain", capitalDataViewModel),
                new MenuItem("Log messages", logger),
            };

        }

        public List<MenuItem> MenuItems { get; }
    }
}