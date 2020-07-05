using Common.UserInterface.Log;
using Common.UserInterface.Menus;
using StoxTax.View.Import;
using System.Collections.Generic;

namespace StoxTax
{
    internal class MainWindowViewModel
    {
        public MainWindowViewModel(ImportViewModel importViewModel, Logger logger)
        {
            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Overview", null),
                new MenuItem("Import", importViewModel),
                new MenuItem("Transactions", null),
                new MenuItem("Log messages", logger),
            };

        }

        public List<MenuItem> MenuItems { get; }
    }
}