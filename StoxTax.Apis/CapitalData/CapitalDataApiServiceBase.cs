using Grpc.Core;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.Apis.CapitalData
{
    public abstract class CapitalDataApiServiceBase : CapitalDataApi.CapitalDataApiBase
    {
        public override async Task<AddCapitalDataResponse> AddCapitalData(AddCapitalDataRequest request, ServerCallContext context)
        {
            await AddCapitalDataAsync(request.Data, context.CancellationToken);

            return new AddCapitalDataResponse();
        }

        public override async Task ReadCapitalData(ReadCapitalDataRequest request, IServerStreamWriter<ReadCapitalDataResponse> responseStream, ServerCallContext context)
        {
            var capitalData = await ReadAllCapitalDataAsync(context.CancellationToken);

            foreach (var data in capitalData)
            {
                await responseStream.WriteAsync(new ReadCapitalDataResponse{ Data = data });
            }
        }

        public abstract Task AddCapitalDataAsync(CapitalData newData, CancellationToken cancellationToken);
        public abstract Task<IReadOnlyCollection<CapitalData>> ReadAllCapitalDataAsync(CancellationToken cancellationToken);
    }
}
