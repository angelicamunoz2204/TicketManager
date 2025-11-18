using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TicketManager.Domain.Entities;
using TicketManager.Domain.Enums;

namespace TicketManager.Infrastructure.Data.Configurations;

/// <summary>
/// Entity Framework Core configuration for the Ticket entity using Fluent API.
/// Follows best practices for explicit entity configuration.
/// </summary>
public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        // Table configuration
        builder.ToTable("Tickets");

        // Primary Key
        builder.HasKey(t => t.Id);
        
        builder.Property(t => t.Id)
            .HasDefaultValueSql("NEWID()");

        // Usuario property configuration
        builder.Property(t => t.Usuario)
            .IsRequired()
            .HasMaxLength(100)
            .HasColumnType("nvarchar(100)");

        // FechaCreacion configuration
        builder.Property(t => t.FechaCreacion)
            .IsRequired()
            .HasColumnType("datetime2");

        // FechaActualizacion configuration
        builder.Property(t => t.FechaActualizacion)
            .IsRequired()
            .HasColumnType("datetime2");

        // Estatus configuration - stored as int in database
        builder.Property(t => t.Estatus)
            .IsRequired()
            .HasConversion<int>()
            .HasColumnType("int");

        // Indexes for performance
        builder.HasIndex(t => t.Estatus)
            .HasDatabaseName("IX_Tickets_Estatus");

        builder.HasIndex(t => t.FechaCreacion)
            .HasDatabaseName("IX_Tickets_FechaCreacion");

        // Seed Data - 50 tickets
        var seedData = GenerateSeedData();
        builder.HasData(seedData);
    }

    private static object[] GenerateSeedData()
    {
        var nombres = new[] { "Juan", "María", "Pedro", "Ana", "Carlos", "Laura", "Luis", "Carmen", "José", "Isabel" };
        var apellidos = new[] { "Pérez", "García", "López", "Martínez", "Rodríguez", "Sánchez", "Gómez", "Fernández", "Díaz", "Torres" };
        var tickets = new object[50];
        var random = new Random(123); // Seed fijo para reproducibilidad
        var baseDate = new DateTime(2025, 11, 1, 0, 0, 0, DateTimeKind.Utc);

        for (int i = 0; i < 50; i++)
        {
            var nombre = nombres[i % nombres.Length];
            var apellido = apellidos[(i / nombres.Length) % apellidos.Length];
            var fechaCreacion = baseDate.AddDays(i % 15).AddHours(random.Next(8, 18));
            var estatus = i % 3 == 0 ? TicketStatus.Cerrado : TicketStatus.Abierto; // 1/3 cerrados
            var fechaActualizacion = estatus == TicketStatus.Cerrado 
                ? fechaCreacion.AddHours(random.Next(1, 8)) 
                : fechaCreacion;

            tickets[i] = new
            {
                Id = Guid.NewGuid(),
                Usuario = $"{nombre} {apellido} {i + 1}",
                FechaCreacion = fechaCreacion,
                FechaActualizacion = fechaActualizacion,
                Estatus = estatus
            };
        }

        return tickets;
    }
}
