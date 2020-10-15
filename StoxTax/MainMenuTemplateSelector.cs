using Common.UserInterface.Log;
using StoxTax.View.Alarms;
using StoxTax.View.CapitalGain;
using StoxTax.View.History;
using StoxTax.View.Import;
using StoxTax.View.Inventory;
using StoxTax.View.Overview;
using StoxTax.View.Sales;
using System.Windows;
using System.Windows.Controls;

namespace StoxTax
{
    class MainMenuTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? OverviewTemplate { get; set; }
        public DataTemplate? ImportTemplate { get; set; }
        public DataTemplate? HistoryTemplate { get; set; }
        public DataTemplate? InventoryTemplate { get; set; }
        public DataTemplate? SalesMenuTemplate { get; set; }
        public DataTemplate? AlarmsTemplate { get; set; }
        public DataTemplate? CapitalDataTemplate { get; set; }
        public DataTemplate? LogMessageTemplate { get; set; }

        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            if (item is OverviewMenuViewModel)
            {
                return OverviewTemplate;
            }
            else if (item is ImportViewModel)
            {
                return ImportTemplate;
            }
            else if (item is HistoryViewModel)
            {
                return HistoryTemplate;
            }
            else if (item is InventoryMenuViewModel)
            {
                return InventoryTemplate;
            }
            else if (item is SalesMenuViewModel)
            {
                return SalesMenuTemplate;
            }
            else if (item is AlarmsMenuViewModel)
            {
                return AlarmsTemplate;
            }
            else if(item is CapitalGainMenuViewModel)
            {
                return CapitalDataTemplate;
            }
            else if (item is LoggerViewModel)
            {
                return LogMessageTemplate;
            }

            return null;
        }
    }
}
