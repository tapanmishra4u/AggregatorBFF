using System;

using AggregatorBFF.Application.Interfaces;
using AggregatorBFF.Infrastructure.Clients;

using Microsoft.Extensions.DependencyInjection;

namespace AggregatorBFF.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string downstreamGrpcUrl)
    {
        services.AddGrpcClient<Grpc.Greeter.GreeterClient>(o =>
        {
            o.Address = new Uri(downstreamGrpcUrl);
        });

        services.AddScoped<IDownstreamGrpcClient, DownstreamGrpcClient>();

        // Caching Infrastructure (Author: Tapan Mishra)
        services.AddMemoryCache();
        services.AddSingleton<ICacheService, Services.PocCacheService>();

        return services;
    }
}
