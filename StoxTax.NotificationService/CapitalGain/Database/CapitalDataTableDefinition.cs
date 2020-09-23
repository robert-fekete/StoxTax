using Common.Database;
using System.Collections.Generic;

namespace StoxTax.NotificationService.CapitalGain.Database
{
    class CapitalDataTableDefinition : ITableDefinition<CapitalDataDTO>
    {
        public IReadOnlyCollection<ColumnDefinition> Columns => new ColumnDefinition[]
        {
            new ColumnDefinition("NAME", "TEXT"),
            new ColumnDefinition("AMOUNT", "INTEGER"),
            new ColumnDefinition("DATE", "TEXT"),
        };
    }
}
