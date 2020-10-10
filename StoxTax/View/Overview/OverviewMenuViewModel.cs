using Common.Primitives.Log;
using Common.UserInterface.Utils;
using StoxTax.Apis.Ping;
using System;
using System.ComponentModel;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;

namespace StoxTax.View.Overview
{
    class OverviewMenuViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private readonly PingApiClient pingClient;
        private readonly ILogger logger;

        public OverviewMenuViewModel(PingApiClient pingClient, ILogger logger)
        {
            this.pingClient = pingClient;
            this.logger = logger;
            LoadedCommand = new CustomCommand(OnLoadedAsync, logger);
            ServerStatus = ServerStatus.CreateOffline();
        }

        public ICommand LoadedCommand { get; }
        public ServerStatus ServerStatus { get; private set; }
        
        private async Task OnLoadedAsync(object arg)
        {
            using (var tokenSource = new CancellationTokenSource(TimeSpan.FromSeconds(20)))
            {
                ServerStatus = await Task.Run(async () => await pingClient.PingAsync(tokenSource.Token), tokenSource.Token);
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ServerStatus)));
            }
        }
    }
}
