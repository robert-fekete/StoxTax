using Grpc.Core;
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
                var request = new AddAlarmRequest() { Alarm = newAlarm };

                await client.AddAlarmAsync(request, cancellationToken: cancellationToken);
            }
        }

        public async Task<IReadOnlyCollection<Alarm>> ReadAllAlarmsAsync(CancellationToken cancellationToken)
        {
            using (var channel = CreateChannel())
            {
                var client = new AlarmsApi.AlarmsApiClient(channel);
                var request = new ReadAlarmsRequest();

                var call = client.ReadAlarms(request, cancellationToken: cancellationToken);

                var alarms = new List<Alarm>();
                await foreach (var response in call.ResponseStream.ReadAllAsync())
                {
                    var alarm = response.Alarm;
                    alarms.Add(alarm);
                }

                return alarms;
            }
        }

        public async Task DeleteAlarmAsync(long id, CancellationToken cancellationToken)
        {
            using (var channel = CreateChannel())
            {
                var client = new AlarmsApi.AlarmsApiClient(channel);
                var request = new DeleteAlarmRequest()
                {
                    Id = id
                };

                await client.DeleteAlarmAsync(request, cancellationToken: cancellationToken);
            }
        }

        private GrpcChannel CreateChannel()
        {
            return GrpcChannel.ForAddress(configuration.Endpoint);
        }
    }
}
