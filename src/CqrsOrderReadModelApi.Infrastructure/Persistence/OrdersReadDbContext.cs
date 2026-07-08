using Microsoft.EntityFrameworkCore;

namespace CqrsOrderReadModelApi.Infrastructure.Persistence;

public sealed class OrdersReadDbContext : DbContext
{
    public OrdersReadDbContext(DbContextOptions<OrdersReadDbContext> options)
        : base(options)
    {
    }

    public DbSet<OrderSummaryReadModel> OrderSummaries => Set<OrderSummaryReadModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OrdersReadDbContext).Assembly);
    }
}
