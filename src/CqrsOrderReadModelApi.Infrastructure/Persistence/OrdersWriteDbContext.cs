using CqrsOrderReadModelApi.Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace CqrsOrderReadModelApi.Infrastructure.Persistence;

public sealed class OrdersWriteDbContext : DbContext
{
    public OrdersWriteDbContext(DbContextOptions<OrdersWriteDbContext> options)
        : base(options)
    {
    }

    public DbSet<Order> Orders => Set<Order>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrdersWriteDbContext).Assembly);
    }
}
