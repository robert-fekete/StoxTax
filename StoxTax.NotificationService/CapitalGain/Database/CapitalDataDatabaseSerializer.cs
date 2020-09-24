using Common.Database;
using StoxTax.Apis.CapitalData;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SQLite;

namespace StoxTax.NotificationService.CapitalGain.Database
{
    class CapitalDataDatabaseSerializer : IDatabaseSerializer<CapitalData>
    {
        public IReadOnlyCollection<DbParameter> GetInsertParameters(CapitalData item)
        {
            var parameters = new List<SQLiteParameter>();
            parameters.Add(new SQLiteParameter("@ACCOUNTNAME", item.AccountName));
            parameters.Add(new SQLiteParameter("@AMOUNT", item.Amount));
            parameters.Add(new SQLiteParameter("@DATE", SerializeDate(item.Date)));

            return parameters;
        }

        public CapitalData GetItem(DbDataReader reader)
        {
            var id = long.Parse(reader.GetString(0));
            var accountName = reader.GetString(1);
            var amount = reader.GetInt32(2);
            var date = DeserializeDate(reader.GetString(3));

            return new CapitalData(id, accountName, amount, date);
        }

        private static string SerializeDate(DateTime date)
        {
            return date.ToString();
        }

        private static DateTime DeserializeDate(string date)
        {
            return DateTime.Parse(date);
        }
    }
}
