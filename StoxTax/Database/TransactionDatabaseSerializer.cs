using Common.Database;
using Newtonsoft.Json;
using StoxTax.Core;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SQLite;

namespace StoxTax.Database
{
    class TransactionDatabaseSerializer : IDatabaseSerializer<Transaction>
    {
        public string GetId(Transaction item) => item.OrderNumber;

        public IReadOnlyCollection<DbParameter> GetInsertParameters(Transaction item)
        {
            var parameters = new List<SQLiteParameter>();
            parameters.Add(new SQLiteParameter("@ID", item.OrderNumber));
            parameters.Add(new SQLiteParameter("@TYPE", item.Type.ToString()));
            parameters.Add(new SQLiteParameter("@BLOB", Serialize(item)));

            return parameters;
        }

        public Transaction GetItem(DbDataReader reader)
        {
            var serializedType = reader.GetString(1);
            var type = (TransactionType) Enum.Parse(typeof(TransactionType), serializedType);
            var blob = reader.GetString(2);

            return Deserialize(type, blob);
        }

        private string Serialize(Transaction item)
        {
            return JsonConvert.SerializeObject(item);
        }

        private Transaction Deserialize(TransactionType type, string blob)
        {
            switch (type)
            {
                case TransactionType.Buy:
                case TransactionType.Sale:
                    return JsonConvert.DeserializeObject<Transaction>(blob);
                case TransactionType.Dividend:
                    return JsonConvert.DeserializeObject<DividendTransaction>(blob);
                default:
                    throw new InvalidOperationException($"Invalid type {type}");
            }
        }
    }
}
