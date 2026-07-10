using CqrsOrderReadModelApi.Application.Orders;
using CqrsOrderReadModelApi.Application.Orders.GetOrderReadModel;
using CqrsOrderReadModelApi.Application.Orders.PlaceOrder;
using CqrsOrderReadModelApi.Infrastructure;
using CqrsOrderReadModelApi.Infrastructure.Persistence;
using CqrsOrderReadModelApi.Web.Contracts;
using CqrsOrderReadModelApi.Web.Observability;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddOrderReadModelApiInfrastructure(builder.Configuration);
builder.Services.AddScoped<OrderFlowObservabilityReader>();

var app = builder.Build();

app.UseExceptionHandler();

using (var scope = app.Services.CreateScope())
{
    var writeDbContext = scope.ServiceProvider.GetRequiredService<OrdersWriteDbContext>();
    var readDbContext = scope.ServiceProvider.GetRequiredService<OrdersReadDbContext>();

    await writeDbContext.Database.EnsureCreatedAsync();
    await readDbContext.Database.EnsureCreatedAsync();
}

app.MapGet("/", () => Results.Ok(new
{
    project = "CQRS Order Read Model API",
    status = "Bootstrap complete"
}));

app.MapPost("/api/orders", async (
    PlaceOrderRequest request,
    IPlaceOrderUseCase useCase,
    CancellationToken cancellationToken) =>
{
    try
    {
        var result = await useCase.ExecuteAsync(
            new PlaceOrderCommand(request.CustomerName, request.TotalAmount, request.Currency),
            cancellationToken);

        return Results.Created(
            $"/api/orders/{result.OrderId}",
            new PlaceOrderResponse(result.OrderId, result.OrderVersion, result.PlacedAtUtc));
    }
    catch (ArgumentException exception)
    {
        return Results.ValidationProblem(new Dictionary<string, string[]>
        {
            [exception.ParamName ?? "request"] = [exception.Message]
        });
    }
});

app.MapGet("/api/orders/{orderId:guid}", async (
    Guid orderId,
    IGetOrderReadModelUseCase useCase,
    CancellationToken cancellationToken) =>
{
    var result = await useCase.ExecuteAsync(new GetOrderReadModelQuery(orderId), cancellationToken);
    var response = new OrderReadModelResponse(
        result.ProjectionStatus.ToString(),
        result.OrderId,
        result.CustomerName,
        result.TotalAmount,
        result.Currency,
        result.PlacedAtUtc,
        result.ReadModelVersion,
        result.WriteModelVersion,
        result.LastProjectedAtUtc,
        result.LastEventOccurredAtUtc,
        result.ProjectionLagMilliseconds);

    return result.ProjectionStatus switch
    {
        OrderReadProjectionStatus.NotFound => Results.NotFound(response),
        OrderReadProjectionStatus.Pending => Results.Accepted($"/api/orders/{orderId}", response),
        _ => Results.Ok(response)
    };
});

app.MapGet("/api/observability/overview", async (
    int? take,
    OrderFlowObservabilityReader reader,
    CancellationToken cancellationToken) =>
{
    var overview = await reader.GetOverviewAsync(take ?? 10, cancellationToken);
    return Results.Ok(overview);
});

app.MapGet("/api/observability/orders/{orderId:guid}", async (
    Guid orderId,
    OrderFlowObservabilityReader reader,
    CancellationToken cancellationToken) =>
{
    var detail = await reader.GetOrderFlowAsync(orderId, cancellationToken);
    return detail is null
        ? Results.NotFound()
        : Results.Ok(detail);
});

app.Run();

public partial class Program
{
}
