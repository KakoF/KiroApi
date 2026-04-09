namespace MyApi.Application.DTOs;

public record ProductDto(
    int Id,
    string Name,
    string Description,
    decimal Price,
    string Currency,
    int Stock,
    bool IsActive,
    DateTime CreatedAt);

public record CreateProductDto(string Name, string Description, decimal Price, int Stock);

public record UpdateProductDetailsDto(string Name, string Description);

public record UpdateProductPriceDto(decimal NewPrice);

public record AdjustStockDto(int Units);
