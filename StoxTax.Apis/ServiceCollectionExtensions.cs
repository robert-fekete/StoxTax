using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StoxTax.Apis.Alarms;
using StoxTax.Apis.CapitalGain;
using StoxTax.Apis.Configuration;
using StoxTax.Apis.Ping;
using System;

namespace StoxTax.Apis
{
    public static class ServiceCollectionExtensions
    {
        public static void RegisterApiClients(this IServiceCollection services, IConfiguration configuration)
        {
            //https://docs.microsoft.com/en-us/aspnet/core/grpc/troubleshoot?view=aspnetcore-3.0#call-insecure-grpc-services-with-net-core-client
            AppContext.SetSwitch("System.Net.Http.SocketsHttpHandler.Http2UnencryptedSupport", true);
            
            services.Configure<ClientConfiguration>(configuration.GetSection("NotificationService"));
            services.AddSingleton(sp => sp.GetRequiredService<IOptions<ClientConfiguration>>().Value);
            services.AddSingleton(sp => new AlarmsApiClient(sp.GetRequiredService<ClientConfiguration>()));
            services.AddSingleton(sp => new CapitalGainApiClient(sp.GetRequiredService<ClientConfiguration>()));
            services.AddSingleton(sp => new PingApiClient(sp.GetRequiredService<ClientConfiguration>()));
        }
    }
}
