namespace CqrsOrderReadModelApi.Application.Orders;

public enum OrderReadProjectionStatus
{
    NotFound = 0,
    Pending = 1,
    Projected = 2,
    Stale = 3
}
