using Grpc.Core;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.AlarmsApi.Server
{
    public abstract class AlarmsApiServiceBase : AlarmsApi.AlarmsApiBase
    {
        public override async Task<AddAlarmResult> AddAlarm(AddAlarmRequest request, ServerCallContext context)
        {
            var newAlarm = new Alarm(request);

            await AddAlarmAsync(newAlarm, context.CancellationToken);

            return new AddAlarmResult();
        }

        public override async Task ReadAlarms(ReadAlarmsRequest request, IServerStreamWriter<ReadAlarmsResponse> responseStream, ServerCallContext context)
        {
            var alarms = await ReadAlarmsAsync(context.CancellationToken);
            
            foreach(var alarm in alarms)
            {
                await responseStream.WriteAsync(alarm.ToReadAlarmResponse());
            }
        }

        public override async Task<DeleteAlarmResult> DeleteAlarm(DeleteAlarmRequest request, ServerCallContext context)
        {
            await DeleteAlarmAsync(request.Id, context.CancellationToken);

            return new DeleteAlarmResult();
        }

        public abstract Task AddAlarmAsync(Alarm newAlarm, CancellationToken cancellationToken);
        public abstract Task<IReadOnlyCollection<Alarm>> ReadAlarmsAsync(CancellationToken cancellationToken);
        public abstract Task DeleteAlarmAsync(long id, CancellationToken cancellationToken);
    }
}
