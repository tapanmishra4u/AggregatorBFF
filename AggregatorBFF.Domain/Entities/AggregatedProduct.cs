namespace AggregatorBFF.Domain.Entities;

public class AggregatedProduct
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string DownstreamMessage { get; set; } = string.Empty;
}
