using Common.UserInterface.Log;
using StoxTax.View.Import;
using System.Windows;
using System.Windows.Controls;

namespace StoxTax
{
    class MainMenuTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? OverviewTemplate { get; set; }
        public DataTemplate? ImportTemplate { get; set; }
        public DataTemplate? TransactionsTemplate { get; set; }
        public DataTemplate? LogMessageTemplate { get; set; }

        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            //if (item is OverviewViewModel)
            //{
            //    return OverviewTemplate;
            //}
            //else 
            if (item is ImportViewModel)
            {
                return ImportTemplate;
            }
            //else if (item is GroupsMenuViewModel)
            //{
            //    return TransactionsTemplate;
            //}
            else if (item is Logger)
            {
                return LogMessageTemplate;
            }

            return null;
        }
    }
}
