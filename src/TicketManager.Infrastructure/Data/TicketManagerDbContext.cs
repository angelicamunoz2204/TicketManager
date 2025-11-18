using Microsoft.EntityFrameworkCore;
using TicketManager.Domain.Entities;
using TicketManager.Infrastructure.Data.Configurations;

namespace TicketManager.Infrastructure.Data;

/// <summary>
/// Entity Framework Core DbContext for the TicketManager application.
/// Implements Code First approach with explicit configurations.
/// </summary>
public class TicketManagerDbContext : DbContext
{
    public TicketManagerDbContext(DbContextOptions<TicketManagerDbContext> options)
        : base(options)
    {
    }

    /// <summary>
    /// DbSet for Ticket entities.
    /// </summary>
    public DbSet<Ticket> Tickets { get; set; } = null!;

    /// <summary>
    /// Configures the model using Fluent API configurations.
    /// </summary>
    /// <param name="modelBuilder">The model builder instance</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(TicketConfiguration).Assembly);
    }
}
