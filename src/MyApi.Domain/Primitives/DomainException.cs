namespace MyApi.Domain.Primitives;

// Exceções de domínio representam violações de regras de negócio
public class DomainException(string message) : Exception(message) { }
