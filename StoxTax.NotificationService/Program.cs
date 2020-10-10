using Common.Primitives.Initializable;
using Common.Primitives.Log;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
            {
                var initializables = host.Services.GetRequiredService<IEnumerable<IInitializable>>();
                foreach (var initializable in initializables)
                {
                    await initializable.InitAsync(tokenSource.Token);
                }
            }

            var logger = host.Services.GetRequiredService<ILogger>();
            await logger.LogInfoAsync("NotificationService has started", CancellationToken.None);
            await host.RunAsync();
            await logger.LogInfoAsync("NotificationService has stopped", CancellationToken.None);
        }

        // Additional configuration is required to successfully run gRPC on macOS.
        // For instructions on how to configure Kestrel and gRPC clients on macOS, visit https://go.microsoft.com/fwlink/?linkid=2099682
        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
