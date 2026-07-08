using CqrsOrderReadModelApi.Application.Orders.PlaceOrder;
using CqrsOrderReadModelApi.Infrastructure;
using CqrsOrderReadModelApi.Infrastructure.Persistence;
using CqrsOrderReadModelApi.Web.Contracts;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddProblemDetails();
builder.Services.AddOrderReadModelApiInfrastructure(builder.Configuration);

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

app.Run();

public partial class Program
{
}
