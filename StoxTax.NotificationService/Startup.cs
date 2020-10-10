using Common.Core.Email;
using Common.Core.Log;
using Common.Database;
using Common.Service.Scheduling;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using StoxTax.Apis.Alarms;
using StoxTax.Apis.CapitalGain;
using StoxTax.Apis.Ping;
using StoxTax.NotificationService.AlarmsApi;
using StoxTax.NotificationService.AlarmsApi.Database;
using StoxTax.NotificationService.CapitalGain;
using StoxTax.NotificationService.CapitalGain.Configuration;
using StoxTax.NotificationService.CapitalGain.Database;
using StoxTax.NotificationService.CapitalGain.Reminder;

namespace StoxTax.NotificationService
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }


        // This method gets called by the runtime. Use this method to add services to the container.
        // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=398940
        public void ConfigureServices(IServiceCollection services)
        { 
            services.AddGrpc();

            services.RegisterDatabaseConfig(Configuration);
            services.RegisterLogger(Configuration);

            services.AddSingleton<IDatabaseSerializer<Alarm>, AlarmDatabaseSerializer>();
            services.AddSingleton<ITableDefinition<Alarm>, AlarmsTableDefinition>();
            services.RegisterDatabaseComponent<Alarm>();


            services.Configure<CapitalGainConfiguration>(Configuration.GetSection("CapitalGain"));
            services.AddSingleton(sp => sp.GetRequiredService<IOptions<CapitalGainConfiguration>>().Value);

            services.AddSingleton<IDatabaseComponent<AccountDTO>, FakeAccountRepo>();
            services.AddSingleton<IDatabaseSerializer<CapitalData>, CapitalDataDatabaseSerializer>();
            services.AddSingleton<ITableDefinition<CapitalData>, CapitalDataTableDefinition>();
            services.RegisterDatabaseComponent<CapitalData>();
            services.AddSingleton<MessageTemplate>();
            services.AddSingleton<IScheduledWork, ScheduledReminder>();
            services.AddSingleton<IScheduledWork, ScheduledEmailSerialization>();

            services.AddSingleton(new StartTimeProvider());

            services.RegisterEmail(Configuration);

            services.AddHostedService<SchedulingService>();
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseRouting();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGrpcService<AlarmsApiService>();
                endpoints.MapGrpcService<CapitalGainApiService>();
                endpoints.MapGrpcService<PingApiService>();

                endpoints.MapGet("/", async context =>
                {
                    await context.Response.WriteAsync("Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");
                });
            });
        }
    }
}
