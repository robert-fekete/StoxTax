using Common.Database;
using Newtonsoft.Json;
using StoxTax.AlarmsApi;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SQLite;

namespace StoxTax.NotificationService.AlarmsApi.Database
{
    class AlarmDatabaseSerializer : IDatabaseSerializer<Alarm>
    {
        public string GetId(Alarm item) => item.ID.ToString();

        public IReadOnlyCollection<DbParameter> GetInsertParameters(Alarm item)
        {
            var parameters = new List<SQLiteParameter>();
            parameters.Add(new SQLiteParameter("@BLOB", Serialize(item)));

            return parameters;
        }

        public Alarm GetItem(DbDataReader reader)
        {
            var blob = reader.GetString(2);

            return Deserialize(blob);
        }

        private string Serialize(Alarm item)
        {
            return JsonConvert.SerializeObject(item);
        }

        private Alarm Deserialize(string blob)
        {
            return JsonConvert.DeserializeObject<Alarm>(blob);
        }
    }
}
