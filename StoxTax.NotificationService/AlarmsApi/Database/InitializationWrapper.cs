using Common.Database;
using Common.UserInterface.SplashScreen;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService.AlarmsApi.Database
{
    // TODO: Create Common.Primitive and remove Common.UserInterface reference
    class InitializationWrapper<TItem> : IInitializable
    {
        private readonly IDatabaseComponent<TItem> databaseComponent;

        public InitializationWrapper(IDatabaseComponent<TItem> databaseComponent)
        {
            this.databaseComponent = databaseComponent;
        }

        public async Task InitAsync(CancellationToken cancellationToken)
        {
            await databaseComponent.InitAsync(cancellationToken);
        }
    }
}
