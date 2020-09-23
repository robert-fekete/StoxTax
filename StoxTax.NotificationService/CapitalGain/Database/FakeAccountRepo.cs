using Common.Database;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.NotificationService.CapitalGain.Database
{
    class FakeAccountRepo : IDatabaseComponent<AccountDTO>
    {
        public Task CreateItemAsync(AccountDTO item, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task DeleteItemAsync(string id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task<IReadOnlyCollection<AccountDTO>> GetAllItemsAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyCollection<AccountDTO>>(new[]
            {
                new AccountDTO(){Name = "Min-konto"},
                new AccountDTO(){Name = "Plus-konto"},
                new AccountDTO(){Name = "Stox-konto"},
                new AccountDTO(){Name = "Aktiesparekonto"},
                new AccountDTO(){Name = "Aktiespare depot"},
                new AccountDTO(){Name = "Normal depot"},
            });
        }

        public Task<IReadOnlyCollection<string>> GetIdsAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task InitAsync(CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task UpdateItemAsync(AccountDTO item, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
