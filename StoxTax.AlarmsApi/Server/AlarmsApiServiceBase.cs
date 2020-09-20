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
            await AddAlarmAsync(request.Alarm, context.CancellationToken);

            return new AddAlarmResult();
        }

        public override async Task ReadAlarms(ReadAlarmsRequest request, IServerStreamWriter<ReadAlarmsResponse> responseStream, ServerCallContext context)
        {
            var alarms = await ReadAlarmsAsync(context.CancellationToken);
            
            foreach(var alarm in alarms)
            {
                await responseStream.WriteAsync(new ReadAlarmsResponse { Alarm = alarm });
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
