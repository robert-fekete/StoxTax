using System.ComponentModel;
using System.Windows.Data;

namespace StoxTax.View.History
{
    class GroupingOption
    {
        public GroupingOption(string name)
        {
            Name = name;
            GroupDescription = null;
        }

        public GroupingOption(string name, string groupingProperty, string sortProperty)
        {
            Name = name;
            GroupDescription = new PropertyGroupDescription(groupingProperty);
            GroupDescription.SortDescriptions.Add(new SortDescription(sortProperty, ListSortDirection.Descending));
        }

        public string Name { get; }
        public GroupDescription? GroupDescription { get; }
        public bool NoGrouping => GroupDescription == null;
    }
}
