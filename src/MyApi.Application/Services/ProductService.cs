using MyApi.Application.Abstractions;
using MyApi.Application.DTOs;
using MyApi.Application.Interfaces;
using MyApi.Domain.Entities;
using MyApi.Domain.Interfaces;

namespace MyApi.Application.Services;

public class ProductService(IProductRepository repository, IDomainEventDispatcher dispatcher) : IProductService
{
    public async Task<IEnumerable<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default) =>
        (await repository.GetAllAsync(cancellationToken)).Select(ToDto);

    public async Task<IEnumerable<ProductDto>> GetActiveAsync(CancellationToken cancellationToken = default) =>
        (await repository.GetActiveAsync(cancellationToken)).Select(ToDto);

    public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        return product is null ? null : ToDto(product);
    }

    public async Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default)
    {
        var product = Product.Create(dto.Name, dto.Description, dto.Price, dto.Stock);
        await repository.AddAsync(product, cancellationToken);
        await DispatchDomainEvents(product, cancellationToken);
        return ToDto(product);
    }

    public async Task<ProductDto?> UpdateDetailsAsync(int id, UpdateProductDetailsDto dto, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null) return null;

        product.UpdateDetails(dto.Name, dto.Description);
        await repository.UpdateAsync(product, cancellationToken);
        await DispatchDomainEvents(product, cancellationToken);
        return ToDto(product);
    }

    public async Task<ProductDto?> UpdatePriceAsync(int id, UpdateProductPriceDto dto, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null) return null;

        product.UpdatePrice(dto.NewPrice);
        await repository.UpdateAsync(product, cancellationToken);
        await DispatchDomainEvents(product, cancellationToken);
        return ToDto(product);
    }

    public async Task<ProductDto?> AddStockAsync(int id, AdjustStockDto dto, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null) return null;

        product.AddStock(dto.Units);
        await repository.UpdateAsync(product, cancellationToken);
        return ToDto(product);
    }

    public async Task<ProductDto?> RemoveStockAsync(int id, AdjustStockDto dto, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null) return null;

        product.RemoveStock(dto.Units);
        await repository.UpdateAsync(product, cancellationToken);
        await DispatchDomainEvents(product, cancellationToken);
        return ToDto(product);
    }

    public async Task<bool> DeactivateAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        if (product is null) return false;

        product.Deactivate();
        await repository.UpdateAsync(product, cancellationToken);
        return true;
    }

    private async Task DispatchDomainEvents(Product product, CancellationToken cancellationToken)
    {
        var events = product.DomainEvents.ToList();
        product.ClearDomainEvents();

        foreach (var domainEvent in events)
            await dispatcher.DispatchAsync(domainEvent, cancellationToken);
    }

    private static ProductDto ToDto(Product p) =>
        new(p.Id, p.Name.Value, p.Description, p.Price.Amount, p.Price.Currency,
            p.Stock.Quantity, p.IsActive, p.CreatedAt);
}
