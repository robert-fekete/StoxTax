using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StoxTax.Apis.Client;
using StoxTax.Apis.Configuration;

namespace StoxTax.Apis
{
    public static class ServiceCollectionExtensions
    {
        public static void RegisterAlarmsApiClient(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<ClientConfiguration>(configuration.GetSection("NotificationService"));
            services.AddSingleton(sp => sp.GetRequiredService<IOptions<ClientConfiguration>>().Value);
            services.AddSingleton(sp => new AlarmsApiClient(sp.GetRequiredService<ClientConfiguration>()));
        }
    }
}
