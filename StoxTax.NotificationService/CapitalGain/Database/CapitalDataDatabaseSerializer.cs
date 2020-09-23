using Common.Database;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SQLite;

namespace StoxTax.NotificationService.CapitalGain.Database
{
    class CapitalDataDatabaseSerializer : IDatabaseSerializer<CapitalDataDTO>
    {
        public IReadOnlyCollection<DbParameter> GetInsertParameters(CapitalDataDTO item)
        {
            var parameters = new List<SQLiteParameter>();
            parameters.Add(new SQLiteParameter("@NAME", item.Name));
            parameters.Add(new SQLiteParameter("@AMOUNT", item.Amount));
            parameters.Add(new SQLiteParameter("@DATE", SerializeDate(item.Date)));

            return parameters;
        }

        public CapitalDataDTO GetItem(DbDataReader reader)
        {
            var name = reader.GetString(1);
            var amount = reader.GetInt32(2);
            var date = DeserializeDate(reader.GetString(3));

            return new CapitalDataDTO(name, amount, date);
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
