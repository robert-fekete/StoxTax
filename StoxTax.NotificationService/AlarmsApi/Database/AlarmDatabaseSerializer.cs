using Common.Database;
using Newtonsoft.Json;
using StoxTax.Apis.Alarms;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SQLite;

namespace StoxTax.NotificationService.AlarmsApi.Database
{
    class AlarmDatabaseSerializer : IDatabaseSerializer<Alarm>
    {
        public IReadOnlyCollection<DbParameter> GetInsertParameters(Alarm item)
        {
            var alarmDto = new AlarmDTO(item);
            var parameters = new List<SQLiteParameter>();
            parameters.Add(new SQLiteParameter("@BLOB", Serialize(alarmDto)));

            return parameters;
        }

        public Alarm GetItem(DbDataReader reader)
        {
            var id = long.Parse(reader.GetString(0));
            var blob = reader.GetString(1);

            var alarmDto = Deserialize(blob);

            return alarmDto.ToAlarm(id);
        }

        private string Serialize(AlarmDTO item)
        {
            return JsonConvert.SerializeObject(item);
        }

        private AlarmDTO Deserialize(string blob)
        {
            return JsonConvert.DeserializeObject<AlarmDTO>(blob);
        }
    }
}
