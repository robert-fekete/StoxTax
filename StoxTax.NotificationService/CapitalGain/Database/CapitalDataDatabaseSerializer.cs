using Common.Database;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SQLite;

namespace StoxTax.NotificationService.CapitalGain.Database
{
    class CapitalDataDatabaseSerializer : IDatabaseSerializer<CapitalDataDTO>
    {
        public string GetId(CapitalDataDTO item)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyCollection<DbParameter> GetInsertParameters(CapitalDataDTO item)
        {
            var parameters = new List<SQLiteParameter>();
            parameters.Add(new SQLiteParameter("@NAME", item.Name));
            parameters.Add(new SQLiteParameter("@AMOUNT", item.Amount));
            parameters.Add(new SQLiteParameter("@DATE", item.Date.ToString()));

            return parameters;
        }

        public CapitalDataDTO GetItem(DbDataReader reader)
        {
            var name = reader.GetString(1);
            var amount = reader.GetInt32(2);
            var date = DateTime.Parse(reader.GetString(3));

            return new CapitalDataDTO(name, amount, date);
        }
    }
}
