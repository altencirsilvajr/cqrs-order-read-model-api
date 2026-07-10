namespace CqrsOrderReadModelApi.Dashboard.Contracts;

public sealed record PlaceOrderRequest(
    string CustomerName,
    decimal TotalAmount,
    string Currency);
