using Common.UserInterface.Log;
using Grpc.Core;
using System.Threading.Tasks;

namespace StoxTax.AlarmsApi.Server
{
    public class AlarmsApiService : AlarmsApi.AlarmsApiBase
    {
        private readonly ILogger logger;

        public AlarmsApiService(ILogger logger)
        {
            this.logger = logger;
        }

        public override Task<AddAlarmResult> AddAlarm(AddAlarmRequest request, ServerCallContext context)
        {
            var parameters = new Alarm(request);
            System.Console.WriteLine($"{parameters.Symbol} : {parameters.Threshold} was added");
            return Task.FromResult(new AddAlarmResult());
        }
    }
}
