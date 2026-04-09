using MyApi.Domain.Events;
using MyApi.Domain.Primitives;
using MyApi.Domain.ValueObjects;

namespace MyApi.Domain.Entities;

// Product é o Aggregate Root — toda mutação passa por ele
public sealed class Product : AggregateRoot
{
    public ProductName Name { get; private set; } = null!;
    public string Description { get; private set; } = string.Empty;
    public Money Price { get; private set; } = null!;
    public Stock Stock { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }
    public bool IsActive { get; private set; }

    // EF Core precisa de construtor sem parâmetros
    private Product() { }

    private Product(ProductName name, string description, Money price, Stock stock)
    {
        Name = name;
        Description = description;
        Price = price;
        Stock = stock;
        CreatedAt = DateTime.UtcNow;
        IsActive = true;

        AddDomainEvent(new ProductCreatedEvent(Id, name.Value, price.Amount));
    }

    // Factory Method — único ponto de criação válido
    public static Product Create(string name, string description, decimal price, int stock)
    {
        var productName = ProductName.Create(name);
        var money = Money.Create(price);
        var productStock = Stock.Create(stock);

        return new Product(productName, description, money, productStock);
    }

    // Regra: aumento de preço não pode ultrapassar 100% de uma vez
    public void UpdatePrice(decimal newPrice)
    {
        var money = Money.Create(newPrice);

        if (money.Amount > Price.Amount * 2 && Price.Amount > 0)
            throw new DomainException("O aumento de preço não pode ser superior a 100% do valor atual.");

        var oldPrice = Price.Amount;
        Price = money;

        if (oldPrice != newPrice)
            AddDomainEvent(new ProductPriceChangedEvent(Id, oldPrice, newPrice));
    }

    public void UpdateDetails(string name, string description)
    {
        Name = ProductName.Create(name);
        Description = description;
    }

    public void AddStock(int units)
    {
        Stock = Stock.Add(units);
    }

    // Regra: ao retirar estoque, verifica se ficou zerado e emite evento
    public void RemoveStock(int units)
    {
        Stock = Stock.Remove(units);

        if (!Stock.IsAvailable)
            AddDomainEvent(new StockDepletedEvent(Id, Name.Value));
    }

    public void Deactivate()
    {
        if (!IsActive)
            throw new DomainException("O produto já está inativo.");

        IsActive = false;
    }
}
