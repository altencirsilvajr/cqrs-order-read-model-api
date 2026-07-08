using CqrsOrderReadModelApi.Domain.Orders;

namespace CqrsOrderReadModelApi.DomainTests.Orders;

public sealed class OrderTests
{
    [Fact]
    public void Place_should_normalize_currency_and_round_total_amount()
    {
        var placedAtUtc = new DateTime(2026, 7, 8, 12, 30, 0, DateTimeKind.Utc);

        var order = Order.Place("Acme Corp", 42.125m, "usd", placedAtUtc);

        Assert.Equal("USD", order.Currency);
        Assert.Equal(42.13m, order.TotalAmount);
        Assert.Equal(1, order.Version);
        Assert.Equal(placedAtUtc, order.PlacedAtUtc);
    }

    [Fact]
    public void Place_should_reject_non_positive_amount()
    {
        var placedAtUtc = new DateTime(2026, 7, 8, 12, 30, 0, DateTimeKind.Utc);

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            Order.Place("Acme Corp", 0m, "USD", placedAtUtc));

        Assert.Equal("totalAmount", exception.ParamName);
    }
}
