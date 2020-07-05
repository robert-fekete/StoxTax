using Common.UserInterface.Log;
using Common.UserInterface.Menus;
using System.Collections.Generic;

namespace StoxTax
{
    public class MainWindowViewModel
    {
        public MainWindowViewModel(Logger logger)
        {
            MenuItems = new List<MenuItem>()
            {
                new MenuItem("Overview", null),
                new MenuItem("Import", null),
                new MenuItem("Transactions", null),
                new MenuItem("Log messages", logger),
            };

        }

        public List<MenuItem> MenuItems { get; }
    }
}