using Microsoft.EntityFrameworkCore;
using TicketManager.Application.Interfaces;
using TicketManager.Domain.Entities;
using TicketManager.Domain.Enums;
using TicketManager.Infrastructure.Data;

namespace TicketManager.Infrastructure.Repositories;

/// <summary>
/// Concrete implementation of ITicketRepository using Entity Framework Core.
/// Implements efficient querying with proper use of Skip/Take for pagination.
/// </summary>
public class TicketRepository : ITicketRepository
{
    private readonly TicketManagerDbContext _context;

    public TicketRepository(TicketManagerDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <inheritdoc />
    public async Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Tickets
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<(IEnumerable<Ticket> Tickets, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        TicketStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        // Base query
        IQueryable<Ticket> query = _context.Tickets.AsNoTracking();

        // Apply filter if status is provided
        if (status.HasValue)
        {
            query = query.Where(t => t.Estatus == status.Value);
        }

        // Get total count (executed at database level)
        var totalCount = await query.CountAsync(cancellationToken);

        // Apply pagination (Skip and Take are translated to SQL OFFSET/FETCH)
        var tickets = await query
            .OrderByDescending(t => t.FechaCreacion) // Consistent ordering for pagination
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (tickets, totalCount);
    }

    /// <inheritdoc />
    public async Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        await _context.Tickets.AddAsync(ticket, cancellationToken);
    }

    /// <inheritdoc />
    public void Update(Ticket ticket)
    {
        _context.Tickets.Update(ticket);
    }

    /// <inheritdoc />
    public void Delete(Ticket ticket)
    {
        _context.Tickets.Remove(ticket);
    }

    /// <inheritdoc />
    public async Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Tickets
            .AsNoTracking()
            .AnyAsync(t => t.Id == id, cancellationToken);
    }
}
