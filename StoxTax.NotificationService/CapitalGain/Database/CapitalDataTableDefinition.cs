using Common.Database;
using System.Collections.Generic;

namespace StoxTax.NotificationService.CapitalGain.Database
{
    class CapitalDataTableDefinition : ITableDefinition<CapitalDataDTO>
    {
        public IReadOnlyCollection<(string Name, string Type)> Columns => new (string, string)[]
        {
            ("NAME", "TEXT"),
            ("AMOUNT", "NUMBER"),
            ("DATE", "TEXT"),
        };
    }
}
