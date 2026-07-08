namespace CqrsOrderReadModelApi.Domain.Orders;

public sealed record OrderPlaced(
    Guid OrderId,
    string CustomerName,
    decimal TotalAmount,
    string Currency,
    DateTime PlacedAtUtc,
    int OrderVersion)
{
    public static OrderPlaced From(Order order)
    {
        return new OrderPlaced(
            order.Id,
            order.CustomerName,
            order.TotalAmount,
            order.Currency,
            order.PlacedAtUtc,
            order.Version);
    }
}
