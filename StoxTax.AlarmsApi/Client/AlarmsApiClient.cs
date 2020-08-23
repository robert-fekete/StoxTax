using Grpc.Net.Client;
using StoxTax.AlarmsApi.Configuration;
using System;
using System.Collections.Generic;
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

        public async Task AddAlarmAsync(string name, string stockSymbol, decimal threshold, string currency, AlarmType type, CancellationToken cancellationToken)
        {
            using (var channel = CreateChannel())
            {
                var client = new AlarmsApi.AlarmsApiClient(channel);
                var newAlarm = new Alarm(name, stockSymbol, threshold, currency, type);
                var request = newAlarm.ToRequest();

                await client.AddAlarmAsync(request, cancellationToken: cancellationToken);
            }
        }

        public Task<IReadOnlyCollection<Alarm>> GetAllAlarmsAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAlarmAsync(long id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        private GrpcChannel CreateChannel()
        {
            return GrpcChannel.ForAddress(configuration.Endpoint);
        }
    }
}
