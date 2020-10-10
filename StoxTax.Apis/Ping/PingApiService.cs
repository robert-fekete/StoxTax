using Grpc.Core;
using System.Threading.Tasks;

namespace StoxTax.Apis.Ping
{
    public class PingApiService : PingApi.PingApiBase
    {
        private readonly StartTimeProvider startTimeProvider;

        public PingApiService(StartTimeProvider startTimeProvider)
        {
            this.startTimeProvider = startTimeProvider;
        }

        public override Task<PingResponse> Ping(PingRequest request, ServerCallContext context)
        {
            var response = new PingResponse(startTimeProvider.StartTime);

            return Task.FromResult(response);
        }
    }
}
