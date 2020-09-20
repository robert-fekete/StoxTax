using Common.Database;
using System.Collections.Generic;

namespace StoxTax.NotificationService.AlarmsApi.Database
{
    class AlarmsTableDefinition : ITableDefinition<AlarmDTO>
    {
        public IReadOnlyCollection<(string Name, string Type)> Columns => new (string, string)[]
        {
            ("BLOB", "TEXT")
        };
    }
}
