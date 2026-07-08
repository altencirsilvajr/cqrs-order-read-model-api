namespace CqrsOrderReadModelApi.Application.Orders.PlaceOrder;

public sealed record PlaceOrderCommand(
    string CustomerName,
    decimal TotalAmount,
    string Currency);
