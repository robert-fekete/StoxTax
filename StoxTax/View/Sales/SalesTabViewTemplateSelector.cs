using System.Windows;
using System.Windows.Controls;

namespace StoxTax.View.Sales
{
    class SalesTabViewTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? SalesTemplate { get; set; }

        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            return SalesTemplate;
        }
    }
}
