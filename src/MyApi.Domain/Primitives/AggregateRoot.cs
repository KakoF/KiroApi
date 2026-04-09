namespace MyApi.Domain.Primitives;

// Aggregate Root é o ponto de entrada do agregado.
// Nenhuma entidade interna pode ser modificada sem passar por ele.
public abstract class AggregateRoot : Entity { }
