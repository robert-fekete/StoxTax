using Common.Core.Log;
using Common.Database;
using Common.UserInterface.Log;
using Common.UserInterface.SplashScreen;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using StoxTax.Apis;
using StoxTax.Configuration;
using StoxTax.Core;
using StoxTax.Core.Accounting;
using StoxTax.Core.Import;
using StoxTax.Core.StockPrice;
using StoxTax.Database;
using StoxTax.View.Alarms;
using StoxTax.View.Alarms.AddAlarm;
using StoxTax.View.CapitalGain;
using StoxTax.View.History;
using StoxTax.View.Import;
using StoxTax.View.Inventory;
using StoxTax.View.Overview;
using StoxTax.View.Sales;
using System;
using System.Globalization;
using System.IO;
using System.Net.Http;
using System.Windows;

namespace StoxTax
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IServiceProvider? serviceProvider;

        private IConfigurationRoot? configuration;

        protected override void OnStartup(StartupEventArgs e)
        {
            var builder = new ConfigurationBuilder()
                             .SetBasePath(Directory.GetCurrentDirectory())
                             .AddJsonFile("appconfig.json", optional: false, reloadOnChange: false)
                             .AddJsonFile("stockSymbolMapping.json", optional: false, reloadOnChange: false)
                             .AddJsonFile("StockSplitConfig.json", optional: false, reloadOnChange: false);

            configuration = builder.Build();

            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection, configuration!);

            serviceProvider = serviceCollection.BuildServiceProvider();

            var window = serviceProvider.GetRequiredService<SplashWindow>();
            window.Show();
        }

        private void ConfigureServices(IServiceCollection services, IConfiguration configuration)
        {
            services.RegisterApiClients(configuration);

            services.RegisterLogger(configuration);
            services.AddSingleton<LoggerViewModel>();

            services.AddSingleton<Window, MainWindow>();
            services.AddSingleton<SplashWindow>();

            services.AddSingleton<MainWindowViewModel>();
            services.AddSingleton<OverviewMenuViewModel>();
            services.AddSingleton<ImportViewModel>();
            services.AddSingleton<ITransactionParser, NordeaTransactionParser>();
            services.AddSingleton(CultureInfo.GetCultureInfo("da-DK"));

            services.AddSingleton<HistoryViewModel>();

            services.AddSingleton<StockSplitProvider>();
            services.AddSingleton<AccountingProvider>();
            services.AddSingleton<ExchangeRateProvider>();
            services.AddSingleton<InventoryMenuViewModel>();

            services.AddSingleton<SalesMenuViewModel>();

            services.AddSingleton<AlarmsMenuViewModel>();
            services.AddSingleton<AddAlarmCommand>();

            services.AddSingleton<CapitalGainMenuViewModel>();

            services.RegisterDatabaseConfig(configuration);
            services.RegisterDatabaseComponent<Transaction>();
            services.AddSingleton<IDatabaseSerializer<Transaction>, TransactionDatabaseSerializer>();
            services.AddSingleton<ITableDefinition<Transaction>, TransactionTableDefinition>();

            services.AddSingleton<HttpClient>();
            services.AddSingleton<StockPriceProvider>();
            services.AddSingleton<IStockSymbolMapping, StockSymbolMapping>();

            services.Configure<StockSymbolMappingConfiguration>(configuration.GetSection("StockSymbolMapping"));
            services.AddSingleton(sp => sp.GetRequiredService<IOptions<StockSymbolMappingConfiguration>>().Value);

            services.Configure<StockSplitConfiguration>(configuration.GetSection("StockSplits"));
            services.AddSingleton(sp => sp.GetRequiredService<IOptions<StockSplitConfiguration>>().Value);
        }
    }
}
