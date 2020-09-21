using Common.Database;
using Common.Primitives.Initializable;
using Common.Primitives.Log;
using Common.Service.Scheduling;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using StoxTax.AlarmsApi;
using StoxTax.NotificationService.AlarmsApi;
using StoxTax.NotificationService.AlarmsApi.Database;
using StoxTax.NotificationService.CapitalGain;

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

            services.RegisterLogger(Configuration);

            services.AddSingleton<IDatabaseSerializer<AlarmDTO>, AlarmDatabaseSerializer>();
            services.AddSingleton<ITableDefinition<AlarmDTO>, AlarmsTableDefinition>();

            services.RegisterDatabaseConfig(Configuration);
            services.RegisterDatabaseComponent<AlarmDTO>();

            services.AddSingleton<IScheduledWork, CapitalGainReminder>();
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

                endpoints.MapGet("/", async context =>
                {
                    await context.Response.WriteAsync("Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");
                });
            });
        }
    }
}
