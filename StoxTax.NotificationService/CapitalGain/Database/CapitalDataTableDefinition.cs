using Common.Database;
using StoxTax.Apis.CapitalGain;
using System.Collections.Generic;

namespace StoxTax.NotificationService.CapitalGain.Database
{
    class CapitalDataTableDefinition : ITableDefinition<CapitalData>
    {
        public IReadOnlyCollection<ColumnDefinition> Columns => new ColumnDefinition[]
        {
            new ColumnDefinition("ACCOUNTNAME", "TEXT"),
            new ColumnDefinition("AMOUNT", "INTEGER"),
            new ColumnDefinition("DATE", "TEXT"),
        };
    }
}
