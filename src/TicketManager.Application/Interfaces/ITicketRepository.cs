using TicketManager.Domain.Entities;
using TicketManager.Domain.Enums;

namespace TicketManager.Application.Interfaces;

/// <summary>
/// Repository interface for Ticket entity operations.
/// Follows Repository Pattern and Dependency Inversion Principle.
/// </summary>
public interface ITicketRepository
{
    /// <summary>
    /// Gets a ticket by its unique identifier.
    /// </summary>
    /// <param name="id">The ticket ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The ticket if found, null otherwise</returns>
    Task<Ticket?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a paginated list of tickets with optional status filter.
    /// </summary>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="pageSize">Number of items per page</param>
    /// <param name="status">Optional status filter</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of tickets and total count</returns>
    Task<(IEnumerable<Ticket> Tickets, int TotalCount)> GetPagedAsync(
        int page, 
        int pageSize, 
        TicketStatus? status = null, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Adds a new ticket to the repository.
    /// </summary>
    /// <param name="ticket">The ticket to add</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task AddAsync(Ticket ticket, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing ticket.
    /// </summary>
    /// <param name="ticket">The ticket to update</param>
    void Update(Ticket ticket);

    /// <summary>
    /// Deletes a ticket from the repository.
    /// </summary>
    /// <param name="ticket">The ticket to delete</param>
    void Delete(Ticket ticket);

    /// <summary>
    /// Checks if a ticket exists by ID.
    /// </summary>
    /// <param name="id">The ticket ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if exists, false otherwise</returns>
    Task<bool> ExistsAsync(Guid id, CancellationToken cancellationToken = default);
}
