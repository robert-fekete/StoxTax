using Common.Database;
using StoxTax.Core;
using System.Collections.Generic;

namespace StoxTax.Database
{
    class TransactionTableDefinition : ITableDefinition<Transaction>
    {
        public IReadOnlyCollection<ColumnDefinition> Columns => new ColumnDefinition[]
        {
            new ColumnDefinition("ORDERNUMBER", "TEXT", true),
            new ColumnDefinition("TYPE", "TEXT"),
            new ColumnDefinition("BLOB", "TEXT")
        };
    }
}
