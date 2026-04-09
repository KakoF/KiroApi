using Microsoft.EntityFrameworkCore;
using MyApi.API.Middleware;
using MyApi.Application.Abstractions;
using MyApi.Application.EventHandlers;
using MyApi.Application.Interfaces;
using MyApi.Application.Services;
using MyApi.Domain.Events;
using MyApi.Domain.Interfaces;
using MyApi.Infrastructure.Data;
using MyApi.Infrastructure.Events;
using MyApi.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// EF Core InMemory
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseInMemoryDatabase("MyApiDb"));

// Repositórios e Services
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// Dispatcher de Domain Events — sem MediatR
builder.Services.AddScoped<IDomainEventDispatcher, DomainEventDispatcher>();

// Handlers de Domain Events — registrados por interface genérica
builder.Services.AddScoped<IDomainEventHandler<ProductCreatedEvent>, ProductCreatedEventHandler>();
builder.Services.AddScoped<IDomainEventHandler<ProductPriceChangedEvent>, ProductPriceChangedEventHandler>();
builder.Services.AddScoped<IDomainEventHandler<StockDepletedEvent>, StockDepletedEventHandler>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<DomainExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
