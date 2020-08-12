using Grpc.Net.Client;
using StoxTax.AlarmsApi.Configuration;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.AlarmsApi.Client
{
    public class AlarmsApiClient
    {
        private readonly ClientConfiguration configuration;

        internal AlarmsApiClient(ClientConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task AddAlarmAsync(Alarm parameters, CancellationToken cancellationToken)
        {
            using (var channel = CreateChannel())
            {
                var client = new AlarmsApi.AlarmsApiClient(channel);
                var request = parameters.ToRequest();

                await client.AddAlarmAsync(request, cancellationToken: cancellationToken);
            }
        }

        private GrpcChannel CreateChannel()
        {
            return GrpcChannel.ForAddress(configuration.Endpoint);
        }
    }
}
