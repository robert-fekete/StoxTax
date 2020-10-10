using Grpc.Net.Client;
using StoxTax.Apis.Configuration;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.Apis.Ping
{
    public class PingApiClient
    {
        private readonly ClientConfiguration configuration;

        internal PingApiClient(ClientConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task<ServerStatus> PingAsync(CancellationToken cancellationToken)
        {
            try
            {
                using (var channel = CreateChannel())
                {
                    var client = new PingApi.PingApiClient(channel);
                    var request = new PingRequest();

                    var response = await client.PingAsync(request, cancellationToken: cancellationToken);
                    return ServerStatus.CreateOnline(response.Date);
                }
            }
            catch (Exception)
            {
                return ServerStatus.CreateOffline();
            }
        }

        private GrpcChannel CreateChannel()
        {
            return GrpcChannel.ForAddress(configuration.Endpoint);
        }
    }
}
