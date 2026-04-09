# MyApi — Estudo de DDD com .NET

API REST construída com .NET 10 aplicando os conceitos de **Domain-Driven Design (DDD)** e arquitetura em camadas. O objetivo é servir como referência de estudo, mostrando na prática como cada conceito do DDD se traduz em código.

---

## Estrutura do Projeto

```
MyApi/
├── MyApi.sln
└── src/
    ├── MyApi.Domain/           # Núcleo — sem dependências externas
    ├── MyApi.Application/      # Casos de uso e orquestração
    ├── MyApi.Infrastructure/   # EF Core, repositórios, dispatcher
    └── MyApi.API/              # Controllers, middleware, configuração
```

### Dependências entre camadas

```
API  →  Application  →  Domain
          ↑                ↑
     Infrastructure ───────┘
```

> A regra fundamental: **Domain não depende de ninguém**. Todas as outras camadas dependem dele, nunca o contrário.

---

## As Camadas

### Domain
O coração da aplicação. Contém tudo que representa o negócio — sem frameworks, sem bibliotecas externas, sem EF Core, sem nada.

```
MyApi.Domain/
├── Primitives/         # Blocos de construção base do DDD
│   ├── Entity.cs
│   ├── AggregateRoot.cs
│   ├── ValueObject.cs
│   ├── IDomainEvent.cs
│   └── DomainException.cs
├── Entities/
│   └── Product.cs      # Aggregate Root
├── ValueObjects/
│   ├── Money.cs
│   ├── ProductName.cs
│   └── Stock.cs
├── Events/
│   ├── ProductCreatedEvent.cs
│   ├── ProductPriceChangedEvent.cs
│   └── StockDepletedEvent.cs
└── Interfaces/
    └── IProductRepository.cs
```

### Application
Orquestra os casos de uso. Chama o domínio, persiste via repositório e despacha os domain events. Não contém regras de negócio.

```
MyApi.Application/
├── Abstractions/
│   ├── IDomainEventDispatcher.cs
│   └── IDomainEventHandler.cs
├── DTOs/
│   └── ProductDto.cs
├── EventHandlers/
│   ├── ProductCreatedEventHandler.cs
│   ├── ProductPriceChangedEventHandler.cs
│   └── StockDepletedEventHandler.cs
├── Interfaces/
│   └── IProductService.cs
└── Services/
    └── ProductService.cs
```

### Infrastructure
Implementações concretas de tudo que o domínio abstraiu. EF Core, repositórios, dispatcher de eventos.

```
MyApi.Infrastructure/
├── Data/
│   └── AppDbContext.cs
├── Events/
│   └── DomainEventDispatcher.cs
└── Repositories/
    └── ProductRepository.cs
```

### API
Ponto de entrada HTTP. Controllers, middleware e configuração de DI.

```
MyApi.API/
├── Controllers/
│   └── ProductsController.cs
├── Middleware/
│   └── DomainExceptionMiddleware.cs
└── Program.cs
```

---

## Conceitos de DDD Aplicados

### Entity
Objeto identificado por um **ID único**. Dois objetos com o mesmo ID são o mesmo, independente dos seus atributos.

```csharp
public abstract class Entity
{
    public int Id { get; protected set; }
    // ...
}
```

### Aggregate Root
É uma `Entity` especial que **protege a consistência do agregado**. Nenhuma entidade interna pode ser modificada sem passar pelo Aggregate Root. No projeto, `Product` é o único Aggregate Root.

```csharp
// ERRADO — acesso direto ao estado interno
product.Price = 99.90m;

// CORRETO — passa pela regra de negócio do Aggregate
product.UpdatePrice(99.90m); // valida regra de max 100% de aumento
```

### Value Object
Objeto sem identidade, **comparado por valor**. É imutável — qualquer "alteração" gera um novo objeto. Encapsula validação e regras próprias.

```csharp
// Money valida que o valor não é negativo e que moedas são iguais ao somar
var price = Money.Create(99.90m, "BRL");
var tax   = Money.Create(10.00m, "BRL");
var total = price.Add(tax); // retorna novo Money(109.90, "BRL")

// Comparação por valor, não por referência
Money.Create(50m) == Money.Create(50m) // true
```

Os Value Objects do projeto:

| Classe | Regras encapsuladas |
|---|---|
| `Money` | Valor não negativo, moedas iguais para somar |
| `ProductName` | Não vazio, máximo 200 caracteres |
| `Stock` | Não negativo, não permite remover mais do que tem |

### Domain Events
Representam **algo que aconteceu no domínio**. O Aggregate emite o evento, a camada Application reage via handlers — sem acoplamento direto.

```csharp
// Dentro do Aggregate — emite o evento
public void RemoveStock(int units)
{
    Stock = Stock.Remove(units); // Value Object valida estoque suficiente

    if (!Stock.IsAvailable)
        AddDomainEvent(new StockDepletedEvent(Id, Name.Value)); // notifica
}

// Handler na Application — reage ao evento
public class StockDepletedEventHandler : IDomainEventHandler<StockDepletedEvent>
{
    public Task HandleAsync(StockDepletedEvent e, CancellationToken ct)
    {
        // Aqui poderia: enviar email, publicar em fila, notificar sistema externo
        logger.LogWarning("Estoque zerado: {ProductName}", e.ProductName);
        return Task.CompletedTask;
    }
}
```

Eventos do projeto:

| Evento | Quando é emitido |
|---|---|
| `ProductCreatedEvent` | Ao criar um produto |
| `ProductPriceChangedEvent` | Ao alterar o preço |
| `StockDepletedEvent` | Ao zerar o estoque |

### Domain Exception
Violações de regras de negócio lançam `DomainException`. O middleware `DomainExceptionMiddleware` captura e retorna HTTP 400 automaticamente.

```csharp
// No domínio
if (amount < 0)
    throw new DomainException("O preço não pode ser negativo.");

// Na resposta HTTP — automático via middleware
// HTTP 400 Bad Request
// { "error": "O preço não pode ser negativo." }
```

### Repository
A **interface** do repositório fica no Domain — o domínio define o contrato. A **implementação** fica na Infrastructure. Isso garante que o domínio nunca depende de EF Core ou qualquer banco.

```csharp
// Domain — só o contrato
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    // ...
}

// Infrastructure — implementação concreta com EF Core
public class ProductRepository(AppDbContext context) : IProductRepository
{
    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct) =>
        await context.Products.FindAsync([id], ct);
}
```

---

## Dispatcher de Domain Events (sem MediatR)

O projeto implementa o despacho de eventos sem dependência de bibliotecas externas. O `IDomainEvent` é uma interface vazia pura no Domain — sem herdar de nada.

```csharp
// Domain — interface limpa, sem dependência
public interface IDomainEvent { }

// Infrastructure — resolve handlers via DI e invoca
public class DomainEventDispatcher(IServiceProvider serviceProvider) : IDomainEventDispatcher
{
    public async Task DispatchAsync(IDomainEvent domainEvent, CancellationToken ct)
    {
        var handlerType = typeof(IDomainEventHandler<>).MakeGenericType(domainEvent.GetType());
        var handlers = serviceProvider.GetServices(handlerType);

        foreach (var handler in handlers)
        {
            var method = handlerType.GetMethod("HandleAsync")!;
            await (Task)method.Invoke(handler, [domainEvent, ct])!;
        }
    }
}
```

> MediatR não é necessário para DDD. Ele é uma conveniência — útil quando você quer CQRS, pipeline behaviors ou registro automático de handlers. Para o conceito de Domain Events, uma interface simples resolve.

---

## CancellationToken

O `CancellationToken` flui por toda a cadeia para permitir cancelamento quando o cliente abandona a requisição.

```
Controller  →  Service  →  Repository  →  EF Core
    ↑
ASP.NET injeta automaticamente via HttpContext.RequestAborted
```

Sem ele, se o cliente fechar o browser no meio de uma query pesada, o servidor continua executando — desperdiçando CPU, conexão de banco e memória. Com ele, o EF Core cancela a query imediatamente.

```csharp
// ASP.NET injeta o token automaticamente — sem nenhuma configuração extra
[HttpGet]
public async Task<IActionResult> GetAll(CancellationToken cancellationToken) =>
    Ok(await service.GetAllAsync(cancellationToken));
```

---

## Como Executar

**Pré-requisitos:** .NET 10 SDK

```bash
dotnet run --project src/MyApi.API
```

Swagger disponível em `https://localhost:{porta}/swagger`

O banco é **InMemory** por padrão — os dados são perdidos ao reiniciar. Para usar SQLite:

```bash
dotnet add src/MyApi.Infrastructure package Microsoft.EntityFrameworkCore.Sqlite
```

```csharp
// Program.cs
options.UseSqlite("Data Source=myapi.db")
```

```bash
dotnet ef migrations add InitialCreate --project src/MyApi.Infrastructure --startup-project src/MyApi.API
dotnet ef database update --project src/MyApi.Infrastructure --startup-project src/MyApi.API
```

---

## Endpoints

| Método | Rota | Descrição |
|---|---|---|
| GET | `/api/products` | Lista todos os produtos |
| GET | `/api/products/active` | Lista produtos ativos |
| GET | `/api/products/{id}` | Busca por ID |
| POST | `/api/products` | Cria produto |
| PATCH | `/api/products/{id}/details` | Atualiza nome e descrição |
| PATCH | `/api/products/{id}/price` | Atualiza preço (máx. +100%) |
| PATCH | `/api/products/{id}/stock/add` | Adiciona estoque |
| PATCH | `/api/products/{id}/stock/remove` | Remove estoque |
| DELETE | `/api/products/{id}` | Desativa produto |
