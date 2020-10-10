using Common.Primitives.Log;
using Grpc.Core;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.Apis.Alarms
{
    public abstract class AlarmsApiServiceBase : AlarmsApi.AlarmsApiBase
    {
        protected ILogger logger;
        public AlarmsApiServiceBase(ILogger logger)
        {
            this.logger = logger;
        }

        public override async Task<AddAlarmResult> AddAlarm(AddAlarmRequest request, ServerCallContext context)
        {
            try
            {
                await AddAlarmAsync(request.Alarm, context.CancellationToken);
            }
            catch (Exception ex)
            {
                await logger.LogErrorAsync($"Unexpected error: {nameof(AddAlarm)}", ex, context.CancellationToken);
            }

            return new AddAlarmResult();
        }

        public override async Task ReadAlarms(ReadAlarmsRequest request, IServerStreamWriter<ReadAlarmsResponse> responseStream, ServerCallContext context)
        {
            try 
            { 
                var alarms = await ReadAlarmsAsync(context.CancellationToken);
            
                foreach(var alarm in alarms)
                {
                    await responseStream.WriteAsync(new ReadAlarmsResponse { Alarm = alarm });
                }
            }
            catch (Exception ex)
            {
                await logger.LogErrorAsync($"Unexpected error: {nameof(ReadAlarms)}", ex, context.CancellationToken);
            }
        }

        public override async Task<DeleteAlarmResult> DeleteAlarm(DeleteAlarmRequest request, ServerCallContext context)
        {
            try
            {
                await DeleteAlarmAsync(request.Id, context.CancellationToken);
            }
            catch (Exception ex)
            {
                await logger.LogErrorAsync($"Unexpected error: {nameof(DeleteAlarm)}", ex, context.CancellationToken);
            }

            return new DeleteAlarmResult();
        }

        public abstract Task AddAlarmAsync(Alarm newAlarm, CancellationToken cancellationToken);
        public abstract Task<IReadOnlyCollection<Alarm>> ReadAlarmsAsync(CancellationToken cancellationToken);
        public abstract Task DeleteAlarmAsync(long id, CancellationToken cancellationToken);
    }
}
