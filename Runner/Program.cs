using Common.Core.Email;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StoxTax.NotificationService;
using StoxTax.NotificationService.CapitalGain;
using System;
using System.IO;
using System.Linq;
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

            var startup = new Startup(configuration);
            startup.ConfigureServices(serviceCollection);

            //var serviceProvider = serviceCollection.BuildServiceProvider();
            //var emailAgent = serviceProvider.GetRequiredService<IEmailAgent>();
            //var subject = "[CapitalGain]";
            //var accountNames = new[] 
            //{
            //    "Min-konto",
            //    "Plus-konto",
            //    "Aktiesprog-konto"
            //};

            //var messageTemplate = new MessageTemplate();
            //var message = messageTemplate.CreateMessage(accountNames);
            //await emailAgent.SendHtmlMessageAsync("rofekete@gmail.com", $"{subject} Test", message);
            //while (true)
            //{
            //    var messages = await emailAgent.GetMessagesAsync(new CancellationToken());
            //    if (messages.Any())
            //    {
            //        foreach(var m in messages)
            //        {
            //            var accounts = messageTemplate.ParseMessage(m.HtmlBody);
            //            Console.WriteLine(string.Join("\n", accounts.Select(a => $"{a.Name}: {a.Amount}")));
            //            Console.WriteLine();
            //        }

            //        await emailAgent.DeleteMessageAsync(messages.Select(m => m.Id), new CancellationToken());
            //        break;
            //    }
            //    else
            //    {
            //        await Task.Delay(2000);
            //    }
            //}

            ////var reminder = serviceProvider.GetRequiredService<CapitalGainReminder>();

            ////await reminder.ExecuteAsync(new CancellationToken());
        }
    }
}
