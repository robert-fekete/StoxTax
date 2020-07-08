using Common.Database;
using Common.UserInterface.SplashScreen;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.Database
{
    class InitializationWrapper<T> : IInitializable
    {
        private readonly IDatabaseComponent<T> databaseComponent;

        public InitializationWrapper(IDatabaseComponent<T> databaseComponent)
        {
            this.databaseComponent = databaseComponent;
        }

        public async Task InitAsync(CancellationToken cancellationToken)
        {
            await databaseComponent.InitAsync(cancellationToken);
        }
    }
}
