using MyApi.Application.DTOs;

namespace MyApi.Application.Interfaces;

public interface IProductService
{
    Task<IEnumerable<ProductDto>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<ProductDto>> GetActiveAsync(CancellationToken cancellationToken = default);
    Task<ProductDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductDto> CreateAsync(CreateProductDto dto, CancellationToken cancellationToken = default);
    Task<ProductDto?> UpdateDetailsAsync(int id, UpdateProductDetailsDto dto, CancellationToken cancellationToken = default);
    Task<ProductDto?> UpdatePriceAsync(int id, UpdateProductPriceDto dto, CancellationToken cancellationToken = default);
    Task<ProductDto?> AddStockAsync(int id, AdjustStockDto dto, CancellationToken cancellationToken = default);
    Task<ProductDto?> RemoveStockAsync(int id, AdjustStockDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeactivateAsync(int id, CancellationToken cancellationToken = default);
}
