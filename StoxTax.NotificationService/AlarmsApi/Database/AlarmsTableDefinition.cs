using Common.Database;
using StoxTax.AlarmsApi;
using System.Collections.Generic;

namespace StoxTax.NotificationService.AlarmsApi.Database
{
    class AlarmsTableDefinition : ITableDefinition<Alarm>
    {
        public IReadOnlyCollection<(string Name, string Type)> Columns => new (string, string)[]
        {
            ("BLOB", "TEXT")
        };
    }
}
