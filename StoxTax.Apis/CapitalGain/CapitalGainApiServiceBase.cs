using Common.Primitives.Log;
using Grpc.Core;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace StoxTax.Apis.CapitalGain
{
    public abstract class CapitalGainApiServiceBase : CapitalGainApi.CapitalGainApiBase
    {
        protected readonly ILogger logger;

        public CapitalGainApiServiceBase(ILogger logger)
        {
            this.logger = logger;
        }

        public override async Task<AddCapitalGainResponse> AddCapitalGain(AddCapitalGainRequest request, ServerCallContext context)
        {
            try
            {
                await AddCapitalGainAsync(request.Data, context.CancellationToken);
            }
            catch(Exception ex)
            {
                await logger.LogErrorAsync($"Unexpected error: {nameof(AddCapitalGain)}", ex, context.CancellationToken);
            }
            
            return new AddCapitalGainResponse();
        }

        public override async Task ReadCapitalGain(ReadCapitalGainRequest request, IServerStreamWriter<ReadCapitalGainResponse> responseStream, ServerCallContext context)
        {
            try
            {
                var capitalGain = await ReadAllCapitalGainAsync(context.CancellationToken);

                foreach (var data in capitalGain)
                {
                    await responseStream.WriteAsync(new ReadCapitalGainResponse { Data = data });
                }
            }
            catch (Exception ex)
            {
                await logger.LogErrorAsync($"Unexpected error: {nameof(ReadCapitalGain)}", ex, context.CancellationToken);
            }
        }

        public override async Task<DeleteCapitalGainResponse> DeleteCapitalGain(DeleteCapitalGainRequest request, ServerCallContext context)
        {
            try
            {
                await DeleteCapitalGainAsync(request.Id, context.CancellationToken);
            }
            catch (Exception ex)
            {
                await logger.LogErrorAsync($"Unexpected error: {nameof(DeleteCapitalGain)}", ex, context.CancellationToken);
            }

            return new DeleteCapitalGainResponse();
        }

        public abstract Task AddCapitalGainAsync(CapitalData newGain, CancellationToken cancellationToken);
        public abstract Task<IReadOnlyCollection<CapitalData>> ReadAllCapitalGainAsync(CancellationToken cancellationToken);
        public abstract Task DeleteCapitalGainAsync(long id, CancellationToken cancellationToken);
    }
}
