using Microsoft.AspNetCore.Mvc;
using MyApi.Application.DTOs;
using MyApi.Application.Interfaces;

namespace MyApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService service) : ControllerBase
{
    // ASP.NET resolve o CancellationToken automaticamente via HttpContext.RequestAborted
    // Se o cliente cancelar a requisição, todas as operações abaixo são interrompidas

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
        Ok(await service.GetAllAsync(cancellationToken));

    [HttpGet("active")]
    public async Task<IActionResult> GetActive(CancellationToken cancellationToken) =>
        Ok(await service.GetActiveAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var product = await service.GetByIdAsync(id, cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductDto dto, CancellationToken cancellationToken)
    {
        var created = await service.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:int}/details")]
    public async Task<IActionResult> UpdateDetails(int id, [FromBody] UpdateProductDetailsDto dto, CancellationToken cancellationToken)
    {
        var result = await service.UpdateDetailsAsync(id, dto, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{id:int}/price")]
    public async Task<IActionResult> UpdatePrice(int id, [FromBody] UpdateProductPriceDto dto, CancellationToken cancellationToken)
    {
        var result = await service.UpdatePriceAsync(id, dto, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{id:int}/stock/add")]
    public async Task<IActionResult> AddStock(int id, [FromBody] AdjustStockDto dto, CancellationToken cancellationToken)
    {
        var result = await service.AddStockAsync(id, dto, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPatch("{id:int}/stock/remove")]
    public async Task<IActionResult> RemoveStock(int id, [FromBody] AdjustStockDto dto, CancellationToken cancellationToken)
    {
        var result = await service.RemoveStockAsync(id, dto, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Deactivate(int id, CancellationToken cancellationToken)
    {
        var result = await service.DeactivateAsync(id, cancellationToken);
        return result ? NoContent() : NotFound();
    }
}
