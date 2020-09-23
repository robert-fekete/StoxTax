using Common.Database;
using StoxTax.AlarmsApi;
using System.Collections.Generic;

namespace StoxTax.NotificationService.AlarmsApi.Database
{
    class AlarmsTableDefinition : ITableDefinition<Alarm>
    {
        public IReadOnlyCollection<ColumnDefinition> Columns => new ColumnDefinition[]
        {
            new ColumnDefinition("BLOB", "TEXT")
        };
    }
}
