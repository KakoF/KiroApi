using MyApi.Domain.Primitives;

namespace MyApi.Domain.ValueObjects;

public sealed class Stock : ValueObject
{
    public int Quantity { get; }

    private Stock(int quantity) => Quantity = quantity;

    public static Stock Create(int quantity)
    {
        if (quantity < 0)
            throw new DomainException("O estoque não pode ser negativo.");

        return new Stock(quantity);
    }

    public Stock Add(int units)
    {
        if (units <= 0)
            throw new DomainException("A quantidade a adicionar deve ser positiva.");

        return new Stock(Quantity + units);
    }

    public Stock Remove(int units)
    {
        if (units <= 0)
            throw new DomainException("A quantidade a remover deve ser positiva.");

        if (units > Quantity)
            throw new DomainException("Estoque insuficiente.");

        return new Stock(Quantity - units);
    }

    public bool IsAvailable => Quantity > 0;

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Quantity;
    }
}
