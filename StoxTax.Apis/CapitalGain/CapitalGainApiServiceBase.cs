using Grpc.Core;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.Apis.CapitalGain
{
    public abstract class CapitalGainApiServiceBase : CapitalGainApi.CapitalGainApiBase
    {
        public override async Task<AddCapitalGainResponse> AddCapitalGain(AddCapitalGainRequest request, ServerCallContext context)
        {
            await AddCapitalGainAsync(request.Data, context.CancellationToken);

            return new AddCapitalGainResponse();
        }

        public override async Task ReadCapitalGain(ReadCapitalGainRequest request, IServerStreamWriter<ReadCapitalGainResponse> responseStream, ServerCallContext context)
        {
            var capitalGain = await ReadAllCapitalGainAsync(context.CancellationToken);

            foreach (var data in capitalGain)
            {
                await responseStream.WriteAsync(new ReadCapitalGainResponse{ Data = data });
            }
        }

        public abstract Task AddCapitalGainAsync(CapitalData newGain, CancellationToken cancellationToken);
        public abstract Task<IReadOnlyCollection<CapitalData>> ReadAllCapitalGainAsync(CancellationToken cancellationToken);
    }
}
