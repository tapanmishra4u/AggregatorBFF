using System.Threading.Tasks;

using AggregatorBFF.Application.Interfaces;
using AggregatorBFF.Infrastructure.Grpc;

namespace AggregatorBFF.Infrastructure.Clients;

public class DownstreamGrpcClient : IDownstreamGrpcClient
{
    private readonly Greeter.GreeterClient _client;

    public DownstreamGrpcClient(Greeter.GreeterClient client)
    {
        _client = client;
    }

    public async Task<string> GetDownstreamDataAsync(string name)
    {
        var request = new HelloRequest { Name = name };
        var response = await _client.SayHelloAsync(request);
        return response.Message;
    }
}
