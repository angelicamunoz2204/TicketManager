using TicketManager.Application.DTOs;
using TicketManager.Domain.Enums;

namespace TicketManager.Application.Interfaces;

/// <summary>
/// Service interface for Ticket business operations.
/// Implements Single Responsibility Principle.
/// </summary>
public interface ITicketService
{
    /// <summary>
    /// Creates a new ticket.
    /// </summary>
    /// <param name="createDto">Data for creating the ticket</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created ticket response</returns>
    Task<TicketResponseDto> CreateTicketAsync(CreateTicketDto createDto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a ticket by its ID.
    /// </summary>
    /// <param name="id">The ticket ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The ticket response if found</returns>
    Task<TicketResponseDto> GetTicketByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets a paginated list of tickets with optional status filter.
    /// </summary>
    /// <param name="page">Page number (1-based)</param>
    /// <param name="pageSize">Number of items per page</param>
    /// <param name="status">Optional status filter</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated result of tickets</returns>
    Task<PagedResultDto<TicketResponseDto>> GetTicketsPagedAsync(
        int page,
        int pageSize,
        TicketStatus? status = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing ticket.
    /// </summary>
    /// <param name="id">The ticket ID</param>
    /// <param name="updateDto">Data for updating the ticket</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated ticket response</returns>
    Task<TicketResponseDto> UpdateTicketAsync(Guid id, UpdateTicketDto updateDto, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a ticket by its ID.
    /// </summary>
    /// <param name="id">The ticket ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task DeleteTicketAsync(Guid id, CancellationToken cancellationToken = default);
}
