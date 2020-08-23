using Grpc.Core;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.AlarmsApi.Server
{
    public abstract class AlarmsApiServiceBase : AlarmsApi.AlarmsApiBase
    {
        public override async Task<AddAlarmResult> AddAlarm(AddAlarmRequest request, ServerCallContext context)
        {
            var newAlarm = new Alarm(request);

            await AddAlarm(newAlarm, context.CancellationToken);

            return new AddAlarmResult();
        }

        public abstract Task AddAlarm(Alarm newAlarm, CancellationToken cancellationToken);
    }
}
