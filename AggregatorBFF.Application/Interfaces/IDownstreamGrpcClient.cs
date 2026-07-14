using System.Threading.Tasks;

namespace AggregatorBFF.Application.Interfaces;

public interface IDownstreamGrpcClient
{
    Task<string> GetDownstreamDataAsync(string name);
}
