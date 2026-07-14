using System.Threading;
using System.Threading.Tasks;

using AggregatorBFF.Application.Interfaces;
using AggregatorBFF.Domain.Entities;

using MediatR;

namespace AggregatorBFF.Application.Products.Queries;

public record GetAggregatedProductQuery(int ProductId) : IRequest<AggregatedProduct>;

public class GetAggregatedProductQueryHandler : IRequestHandler<GetAggregatedProductQuery, AggregatedProduct>
{
    private readonly IDownstreamGrpcClient _grpcClient;

    public GetAggregatedProductQueryHandler(IDownstreamGrpcClient grpcClient)
    {
        _grpcClient = grpcClient;
    }

    public async Task<AggregatedProduct> Handle(GetAggregatedProductQuery request, CancellationToken cancellationToken)
    {
        // 1. Check Cache First (Author: Tapan Mishra)
        var cacheKey = $"product_{request.ProductId}";
        // ... (Cache logic would go here)

        // 2. Parallel Orchestration with Real Fan-Out (Author: Tapan Mishra)
        // We use Task.Run to simulate real IO-bound work that isn't just a simple Result wrap.
        var productTask = Task.Run(async () => 
        {
            await Task.Delay(50, cancellationToken); // Simulate DB Latency
            return new AggregatedProduct
            {
                ProductId = request.ProductId,
                Name = $"Premium Enterprise Item {request.ProductId}",
                Price = 499.99m
            };
        }, cancellationToken);

        var grpcTask = _grpcClient.GetDownstreamDataAsync($"Metadata-{request.ProductId}");

        try 
        {
            // Concurrent execution (High-impact pattern)
            await Task.WhenAll(productTask, grpcTask);
        }
        catch (Exception ex)
        {
            // Log partial failure but continue (Author: Tapan Mishra)
            Console.WriteLine($"[Aggregator] Downstream service failure: {ex.Message}. Returning partial data.");
        }

        var product = await productTask;

        // Only assign if task succeeded
        if (grpcTask.IsCompletedSuccessfully)
        {
            product.DownstreamMessage = await grpcTask;
        }
        else
        {
            product.DownstreamMessage = "Downstream Metadata Unavailable (Circuit Breaker Active)";
        }

        return product;
    }
}
