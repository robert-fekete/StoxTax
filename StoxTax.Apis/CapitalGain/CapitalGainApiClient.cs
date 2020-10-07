using Grpc.Core;
using Grpc.Net.Client;
using StoxTax.Apis.Configuration;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.Apis.CapitalGain
{
    public class CapitalGainApiClient
    {
        private readonly ClientConfiguration configuration;

        internal CapitalGainApiClient(ClientConfiguration configuration)
        {
            this.configuration = configuration;
        }

        public async Task AddCapitalGainAsync(CapitalData data, CancellationToken cancellationToken)
        {
            using (var channel = CreateChannel())
            {
                var client = new CapitalGainApi.CapitalGainApiClient(channel);
                var request = new AddCapitalGainRequest() { Data = data };

                await client.AddCapitalGainAsync(request, cancellationToken: cancellationToken);
            }
        }

        public async Task<IReadOnlyCollection<CapitalData>> ReadAllCapitalGainAsync(CancellationToken cancellationToken)
        {
            using (var channel = CreateChannel())
            {
                var client = new CapitalGainApi.CapitalGainApiClient(channel);
                var request = new ReadCapitalGainRequest();

                var call = client.ReadCapitalGain(request, cancellationToken: cancellationToken);

                var result = new List<CapitalData>();
                await foreach (var response in call.ResponseStream.ReadAllAsync())
                {
                    var data = response.Data;
                    result.Add(data);
                }

                return result;
            }
        }

        public async Task DeleteCapitalGainAsync(long id, CancellationToken cancellationToken)
        {
            using (var channel = CreateChannel())
            {
                var client = new CapitalGainApi.CapitalGainApiClient(channel);
                var request = new DeleteCapitalGainRequest() { Id = id };

                await client.DeleteCapitalGainAsync(request, cancellationToken: cancellationToken);
            }
        }

        public Task<IReadOnlyCollection<string>> GetAccountNamesAsync(CancellationToken cancellation)
        {
            return Task.FromResult<IReadOnlyCollection<string>>(new[]
            {
                "Min-konto",
                "Plus-konto",
                "Stox-konto",
                "Aktiesparekonto",
                "Aktiespare depot",
                "Normal depot",
            });
        }

        private GrpcChannel CreateChannel()
        {
            return GrpcChannel.ForAddress(configuration.Endpoint);
        }
    }
}
