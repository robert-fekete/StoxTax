using Common.Database;
using Newtonsoft.Json;
using StoxTax.Core;
using System.Collections.Generic;
using System.Data.SQLite;

namespace StoxTax.Database
{
    class TransactionDatabaseSerializer : IDatabaseSerializer<Transaction>
    {
        public string GetId(Transaction item) => item.OrderNumber;

        public IReadOnlyCollection<SQLiteParameter> GetInsertParameters(Transaction item)
        {
            var parameters = new List<SQLiteParameter>();
            parameters.Add(new SQLiteParameter("@ID", item.OrderNumber));
            parameters.Add(new SQLiteParameter("@TYPE", item.Type.ToString()));
            parameters.Add(new SQLiteParameter("@BLOB", Serialize(item)));

            return parameters;
        }

        private string Serialize(Transaction item)
        {
            return JsonConvert.SerializeObject(item);
        }
    }
}
