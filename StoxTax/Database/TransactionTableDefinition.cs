using Common.Database;
using StoxTax.Core;
using System.Collections.Generic;

namespace StoxTax.Database
{
    class TransactionTableDefinition : ITableDefinition<Transaction>
    {
        public IReadOnlyCollection<(string Name, string Type)> Columns => new (string, string)[]
        {
            ("TYPE", "TEXT"),
            ("BLOB", "TEXT")
        };
    }
}
