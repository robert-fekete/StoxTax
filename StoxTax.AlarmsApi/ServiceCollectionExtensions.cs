using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StoxTax.AlarmsApi.Client;
using StoxTax.AlarmsApi.Configuration;

namespace StoxTax.AlarmsApi
{
    public static class ServiceCollectionExtensions
    {
        public static void RegisterNotificationServiceClient(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<ClientConfiguration>(configuration.GetSection("NotificationService"));
            services.AddSingleton(sp => sp.GetRequiredService<IOptions<ClientConfiguration>>().Value);
            services.AddSingleton(sp => new AlarmsApiClient(sp.GetRequiredService<ClientConfiguration>()));
        }
    }
}
