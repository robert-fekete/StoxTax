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

        public GroupingOption(string name, string groupingProperty)
        {
            Name = name;
            Grouping = groupingProperty;
            GroupDescription = new PropertyGroupDescription(groupingProperty);
        }

        public string Name { get; }
        public GroupDescription? GroupDescription { get; }
        public bool NoGrouping => GroupDescription == null;

        public string? Grouping { get; }
    }
}
