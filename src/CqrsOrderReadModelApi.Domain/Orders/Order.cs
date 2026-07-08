namespace CqrsOrderReadModelApi.Domain.Orders;

public sealed class Order
{
    private Order()
    {
    }

    private Order(
        Guid id,
        string customerName,
        decimal totalAmount,
        string currency,
        DateTime placedAtUtc)
    {
        Id = id;
        CustomerName = customerName;
        TotalAmount = totalAmount;
        Currency = currency;
        PlacedAtUtc = placedAtUtc;
        Version = 1;
    }

    public Guid Id { get; private set; }

    public string CustomerName { get; private set; } = string.Empty;

    public decimal TotalAmount { get; private set; }

    public string Currency { get; private set; } = string.Empty;

    public DateTime PlacedAtUtc { get; private set; }

    public int Version { get; private set; }

    public static Order Place(
        string customerName,
        decimal totalAmount,
        string currency,
        DateTime placedAtUtc)
    {
        if (string.IsNullOrWhiteSpace(customerName))
        {
            throw new ArgumentException("Customer name is required.", nameof(customerName));
        }

        if (customerName.Length > 120)
        {
            throw new ArgumentException("Customer name must be 120 characters or fewer.", nameof(customerName));
        }

        if (totalAmount <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(totalAmount), "Total amount must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(currency))
        {
            throw new ArgumentException("Currency is required.", nameof(currency));
        }

        var normalizedCurrency = currency.Trim().ToUpperInvariant();
        if (normalizedCurrency.Length != 3)
        {
            throw new ArgumentException("Currency must be a 3-letter ISO code.", nameof(currency));
        }

        return new Order(
            Guid.NewGuid(),
            customerName.Trim(),
            decimal.Round(totalAmount, 2, MidpointRounding.AwayFromZero),
            normalizedCurrency,
            DateTime.SpecifyKind(placedAtUtc, DateTimeKind.Utc));
    }
}
