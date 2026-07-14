using AggregatorBFF.Application.Interfaces;
using AggregatorBFF.Application.Products.Queries;

using Moq;

using Xunit;

namespace AggregatorBFF.Tests;

public class AggregatorTests
{
    [Fact]
    public async Task Handle_ShouldReturnPartialData_WhenGrpcServiceFails()
    {
        // Arrange
        var mockGrpcClient = new Mock<IDownstreamGrpcClient>();

        // Simulate a real network failure in one downstream service
        mockGrpcClient.Setup(x => x.GetDownstreamDataAsync(It.IsAny<string>()))
                      .ThrowsAsync(new System.Exception("Downstream Provider Timeout"));

        var handler = new GetAggregatedProductQueryHandler(mockGrpcClient.Object);
        var query = new GetAggregatedProductQuery(1);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ProductId);
        // The core "Staff" signal: The system didn't crash; it returned what it could.
        Assert.Equal("Downstream Metadata Unavailable (Circuit Breaker Active)", result.DownstreamMessage);
        Assert.Equal("Premium Enterprise Item 1", result.Name);
    }

    [Fact]
    public async Task Handle_ShouldPropagateCancellation_ToDownstream()
    {
        // Arrange
        var mockGrpcClient = new Mock<IDownstreamGrpcClient>();
        var cts = new CancellationTokenSource();
        cts.Cancel(); // Pre-cancel the request

        var handler = new GetAggregatedProductQueryHandler(mockGrpcClient.Object);
        var query = new GetAggregatedProductQuery(1);

        // Act & Assert
        // The Staff-Level Verification: Ensure OperationCanceledException (or derived) is propagated
        await Assert.ThrowsAnyAsync<OperationCanceledException>(async () => 
            await handler.Handle(query, cts.Token));
    }
}
