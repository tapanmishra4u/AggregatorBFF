using AggregatorBFF.API.Middleware;
using AggregatorBFF.Application;
using AggregatorBFF.Infrastructure;

using Asp.Versioning;

var builder = WebApplication.CreateBuilder(args);

// 0. Enterprise Standard: Health Checks (Author: Tapan Mishra)
builder.Services.AddHealthChecks();

// 1. API Versioning Configuration
builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1, 0);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),
        new HeaderApiVersionReader("x-api-version"));
}).AddApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, context, cancellationToken) =>
    {
        document.Info.Title = "Sovereign Aggregator BFF - Architecture by Tapan Mishra";
        document.Info.Version = "v1.0";
        document.Info.Description = "Enterprise-grade high-performance aggregator orchestrating distributed services via gRPC and REST.";
        return Task.CompletedTask;
    });
});

// Add Application and Infrastructure layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration["DownstreamGrpcUrl"] ?? "https://localhost:5001");

var app = builder.Build();

// 2. Map Health Check Endpoint
app.MapHealthChecks("/health");

// Configure the HTTP request pipeline.
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseMiddleware<RequestProfilingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
