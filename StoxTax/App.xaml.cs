using Common.UserInterface.Log;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace StoxTax
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IServiceProvider? serviceProvider;

        //private IConfigurationRoot? configuration;

        protected override void OnStartup(StartupEventArgs e)
        {
            //var builder = new ConfigurationBuilder()
            //                 .SetBasePath(Directory.GetCurrentDirectory())
            //                 .AddJsonFile("config.json", optional: false, reloadOnChange: true);

            //configuration = builder.Build();

            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);

            serviceProvider = serviceCollection.BuildServiceProvider();

            var window = serviceProvider.GetRequiredService<Window>();
            window.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton(sp => new Logger(@".\Application.log"));
            services.AddSingleton<ILogger>(sp => sp.GetRequiredService<Logger>());

            services.AddSingleton<Window, MainWindow>();
            services.AddSingleton<MainWindowViewModel>();
        }
    }
}
