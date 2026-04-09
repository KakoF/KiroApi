using MyApi.Domain.Primitives;

namespace MyApi.Domain.ValueObjects;

public sealed class ProductName : ValueObject
{
    public const int MaxLength = 200;

    public string Value { get; }

    private ProductName(string value) => Value = value;

    public static ProductName Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new DomainException("O nome do produto é obrigatório.");

        if (value.Length > MaxLength)
            throw new DomainException($"O nome do produto não pode ter mais de {MaxLength} caracteres.");

        return new ProductName(value.Trim());
    }

    public override string ToString() => Value;

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value.ToLower();
    }
}
