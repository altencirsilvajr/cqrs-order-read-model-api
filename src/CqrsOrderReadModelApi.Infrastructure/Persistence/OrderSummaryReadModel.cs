using CqrsOrderReadModelApi.Domain.Orders;

namespace CqrsOrderReadModelApi.Infrastructure.Persistence;

public sealed class OrderSummaryReadModel
{
    private OrderSummaryReadModel()
    {
    }

    private OrderSummaryReadModel(
        Guid orderId,
        string customerName,
        decimal totalAmount,
        string currency,
        DateTime placedAtUtc,
        int lastProjectedVersion,
        DateTime lastProjectedAtUtc)
    {
        OrderId = orderId;
        CustomerName = customerName;
        TotalAmount = totalAmount;
        Currency = currency;
        PlacedAtUtc = placedAtUtc;
        LastProjectedVersion = lastProjectedVersion;
        LastProjectedAtUtc = lastProjectedAtUtc;
    }

    public Guid OrderId { get; private set; }

    public string CustomerName { get; private set; } = string.Empty;

    public decimal TotalAmount { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public DateTime PlacedAtUtc { get; private set; }

    public int LastProjectedVersion { get; private set; }

    public DateTime LastProjectedAtUtc { get; private set; }

    public static OrderSummaryReadModel Create(OrderPlaced orderPlaced, DateTime projectedAtUtc)
    {
        return new OrderSummaryReadModel(
            orderPlaced.OrderId,
            orderPlaced.CustomerName,
            orderPlaced.TotalAmount,
            orderPlaced.Currency,
            orderPlaced.PlacedAtUtc,
            orderPlaced.OrderVersion,
            projectedAtUtc);
    }

    public void Apply(OrderPlaced orderPlaced, DateTime projectedAtUtc)
    {
        if (orderPlaced.OrderVersion <= LastProjectedVersion)
        {
            return;
        }

        CustomerName = orderPlaced.CustomerName;
        TotalAmount = orderPlaced.TotalAmount;
        Currency = orderPlaced.Currency;
        PlacedAtUtc = orderPlaced.PlacedAtUtc;
        LastProjectedVersion = orderPlaced.OrderVersion;
        LastProjectedAtUtc = projectedAtUtc;
    }
}
