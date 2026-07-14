using System.Threading.Tasks;

using AggregatorBFF.Application.Products.Queries;

using Asp.Versioning;

using MediatR;

using Microsoft.AspNetCore.Mvc;

namespace AggregatorBFF.API.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Orchestrates the high-performance aggregation of product data from multiple downstream microservices.
    /// Workflow: 
    /// 1. Receives the Product ID.
    /// 2. Dispatches a query via MediatR to the Application Layer.
    /// 3. Application layer fetches data via gRPC and REST in parallel.
    /// 4. Returns a unified DTO or 404 if not found.
    /// </summary>
    /// <param name="id">The unique identifier of the product.</param>
    /// <returns>An aggregated view of the product details and inventory.</returns>
    [HttpGet("{id}")]
    public async Task<IActionResult> GetAggregatedProduct(int id)
    {
        var query = new GetAggregatedProductQuery(id);
        var result = await _mediator.Send(query);

        if (result == null)
            return NotFound();

        return Ok(result);
    }
}
