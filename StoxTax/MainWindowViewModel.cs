using Common.UserInterface.Log;
using Common.UserInterface.Menus;
using StoxTax.View.Alarms;
using StoxTax.View.CapitalGain;
using StoxTax.View.History;
using StoxTax.View.Import;
using StoxTax.View.Inventory;
using StoxTax.View.Sales;
using System.Collections.Generic;

namespace StoxTax
{
    internal class MainWindowViewModel
    {
        public MainWindowViewModel(ImportViewModel importViewModel,
                                   HistoryViewModel historyViewModel,
                                   InventoryViewModel inventoryViewModel,
                                   SalesMenuViewModel salesViewModel,
                                   AlarmsViewModel alarmsViewModel,
                                   CapitalGainMenuViewModel capitalDataViewModel,
                                   LoggerViewModel logger)
        {
            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Overview", null),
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