using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StoxTax.AlarmsApi;
using StoxTax.AlarmsApi.Client;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Runner
{
    class Program
    {
        static async Task Main(string[] args)
        {
            await Task.Delay(500);
            var builder = new ConfigurationBuilder()
                             .SetBasePath(Directory.GetCurrentDirectory())
                             .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            var configuration = builder.Build();

            var serviceCollection = new ServiceCollection();
            serviceCollection.RegisterAlarmsApiClient(configuration);

            var serviceProvider = serviceCollection.BuildServiceProvider();
            var client = serviceProvider.GetRequiredService<AlarmsApiClient>();

            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromMinutes(10)))
            {
                var alarms = await client.ReadAllAlarmsAsync(tokenSource.Token);
                foreach (var alarm in alarms)
                {
                    Console.WriteLine($"{alarm.ID}: {alarm.Name}");
                }
                Console.WriteLine();

                await client.AddAlarmAsync("Sell Microsoft", "MSFT", 12.3456789M, "USD", AlarmType.Above, tokenSource.Token);

                var alarms2 = await client.ReadAllAlarmsAsync(tokenSource.Token);
                foreach (var alarm in alarms2)
                {
                    Console.WriteLine($"{alarm.ID}: {alarm.Name}");
                }
                Console.WriteLine();

                await client.DeleteAlarmAsync(2, tokenSource.Token);

                var alarms3 = await client.ReadAllAlarmsAsync(tokenSource.Token);
                foreach (var alarm in alarms3)
                {
                    Console.WriteLine($"{alarm.ID}: {alarm.Name}");
                }
                Console.WriteLine();
            }
        }
    }
}
