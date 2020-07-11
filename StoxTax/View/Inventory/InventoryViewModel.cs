using Common.UserInterface.Log;
using Common.UserInterface.Utils;
using System.Threading.Tasks;
using System.Windows.Input;

namespace StoxTax.View.Inventory
{
    class InventoryViewModel
    {
        private readonly ILogger logger;

        public InventoryViewModel(ILogger logger)
        {
            LoadedCommand = new CustomCommand(OnLoadedAsync, logger);
            this.logger = logger;
        }

        public ICommand LoadedCommand { get; }

        private async Task OnLoadedAsync(object arg)
        {
            await logger.LogInfoAsync("Inventory loaded");
        }
    }
}
