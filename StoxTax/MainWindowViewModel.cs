using Common.UserInterface.Log;
using Common.UserInterface.Menus;
using StoxTax.View.History;
using StoxTax.View.Import;
using StoxTax.View.Inventory;
using System.Collections.Generic;

namespace StoxTax
{
    internal class MainWindowViewModel
    {
        public MainWindowViewModel(ImportViewModel importViewModel,
                                   HistoryViewModel historyViewModel,
                                   InventoryViewModel inventoryViewModel,
                                   Logger logger)
        {
            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Overview", null),
                new MenuItem("Import", importViewModel),
                new MenuItem("History", historyViewModel),
                new MenuItem("Inventory", inventoryViewModel),
                new MenuItem("Log messages", logger),
            };

        }

        public List<MenuItem> MenuItems { get; }
    }
}