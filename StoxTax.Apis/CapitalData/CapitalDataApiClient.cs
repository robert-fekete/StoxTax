using Grpc.Core;
using Grpc.Net.Client;
using StoxTax.Apis.Configuration;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.Apis.CapitalData
{
    public class CapitalDataApiClient
    {
        private readonly ClientConfiguration configuration;

        internal CapitalDataApiClient(ClientConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task AddCapitalDataAsync(CapitalData data, CancellationToken cancellationToken)
        {
            using (var channel = CreateChannel())
            {
                var client = new CapitalDataApi.CapitalDataApiClient(channel);
                var request = new AddCapitalDataRequest() { Data = data };

                await client.AddCapitalDataAsync(request, cancellationToken: cancellationToken);
            }
        }

        public async Task<IReadOnlyCollection<CapitalData>> ReadAllCapitalDataAsync(CancellationToken cancellationToken)
        {
            using (var channel = CreateChannel())
            {
                var client = new CapitalDataApi.CapitalDataApiClient(channel);
                var request = new ReadCapitalDataRequest();

                var call = client.ReadCapitalData(request, cancellationToken: cancellationToken);

                var result = new List<CapitalData>();
                await foreach (var response in call.ResponseStream.ReadAllAsync())
                {
                    var data = response.Data;
                    result.Add(data);
                }

                return result;
            }
        }

        private GrpcChannel CreateChannel()
        {
            return GrpcChannel.ForAddress(configuration.Endpoint);
        }
    }
}
