using Microsoft.AspNetCore.Mvc;
using TicketManager.Application.DTOs;
using TicketManager.Application.Interfaces;
using TicketManager.Domain.Enums;

namespace TicketManager.API.Controllers;

/// <summary>
/// RESTful API Controller for Ticket management operations.
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;
    private readonly ILogger<TicketsController> _logger;

    public TicketsController(ITicketService ticketService, ILogger<TicketsController> logger)
    {
        _ticketService = ticketService ?? throw new ArgumentNullException(nameof(ticketService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    /// <summary>
    /// Creates a new ticket.
    /// </summary>
    /// <param name="createDto">Data for creating the ticket</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created ticket</returns>
    /// <response code="201">Returns the newly created ticket</response>
    /// <response code="400">If the ticket data is invalid</response>
    [HttpPost]
    [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TicketResponseDto>> CreateTicket(
        [FromBody] CreateTicketDto createDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Creating new ticket for user: {Usuario}", createDto.Usuario);

        var result = await _ticketService.CreateTicketAsync(createDto, cancellationToken);

        return CreatedAtAction(
            nameof(GetTicketById),
            new { id = result.Id },
            result);
    }

    /// <summary>
    /// Gets a ticket by its ID.
    /// </summary>
    /// <param name="id">The ticket ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The ticket details</returns>
    /// <response code="200">Returns the ticket</response>
    /// <response code="404">If the ticket is not found</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketResponseDto>> GetTicketById(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Getting ticket with ID: {TicketId}", id);

        var result = await _ticketService.GetTicketByIdAsync(id, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Gets a paginated list of tickets with optional status filter.
    /// </summary>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Number of items per page (default: 10, max: 100)</param>
    /// <param name="status">Optional status filter (Abierto/Cerrado)</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>Paginated list of tickets</returns>
    /// <response code="200">Returns the paginated list of tickets</response>
    /// <response code="400">If pagination parameters are invalid</response>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<TicketResponseDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResultDto<TicketResponseDto>>> GetTickets(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] TicketStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Getting tickets - Page: {Page}, PageSize: {PageSize}, Status: {Status}",
            page,
            pageSize,
            status);

        var result = await _ticketService.GetTicketsPagedAsync(
            page,
            pageSize,
            status,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Updates an existing ticket.
    /// </summary>
    /// <param name="id">The ticket ID</param>
    /// <param name="updateDto">Data for updating the ticket</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated ticket</returns>
    /// <response code="200">Returns the updated ticket</response>
    /// <response code="400">If the update data is invalid</response>
    /// <response code="404">If the ticket is not found</response>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TicketResponseDto>> UpdateTicket(
        Guid id,
        [FromBody] UpdateTicketDto updateDto,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Updating ticket with ID: {TicketId}", id);

        var result = await _ticketService.UpdateTicketAsync(id, updateDto, cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Deletes a ticket by its ID.
    /// </summary>
    /// <param name="id">The ticket ID</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>No content</returns>
    /// <response code="204">If the ticket was successfully deleted</response>
    /// <response code="404">If the ticket is not found</response>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteTicket(
        Guid id,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Deleting ticket with ID: {TicketId}", id);

        await _ticketService.DeleteTicketAsync(id, cancellationToken);
        return NoContent();
    }
}
