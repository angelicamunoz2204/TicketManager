using TicketManager.Application.DTOs;
using TicketManager.Application.Interfaces;
using TicketManager.Domain.Entities;
using TicketManager.Domain.Enums;
using TicketManager.Domain.Exceptions;

namespace TicketManager.Application.Services;

/// <summary>
/// Service implementation for Ticket business operations.
/// Implements business logic and coordinates between controllers and repositories.
/// </summary>
public class TicketService : ITicketService
{
    private readonly IUnitOfWork _unitOfWork;

    public TicketService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
    }

    /// <inheritdoc />
    public async Task<TicketResponseDto> CreateTicketAsync(CreateTicketDto createDto, CancellationToken cancellationToken = default)
    {
        var ticket = Ticket.Create(createDto.Usuario);

        await _unitOfWork.Tickets.AddAsync(ticket, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponseDto(ticket);
    }

    /// <inheritdoc />
    public async Task<TicketResponseDto> GetTicketByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ticket = await _unitOfWork.Tickets.GetByIdAsync(id, cancellationToken);

        if (ticket == null)
        {
            throw new TicketNotFoundException(id);
        }

        return MapToResponseDto(ticket);
    }

    /// <inheritdoc />
    public async Task<PagedResultDto<TicketResponseDto>> GetTicketsPagedAsync(
        int page,
        int pageSize,
        TicketStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        // Validation
        if (page < 1)
        {
            throw new ValidationTicketDataException("El número de página debe ser mayor o igual a 1.");
        }

        if (pageSize < 1 || pageSize > 100)
        {
            throw new ValidationTicketDataException("El tamaño de página debe estar entre 1 y 100.");
        }

        var (tickets, totalCount) = await _unitOfWork.Tickets.GetPagedAsync(
            page,
            pageSize,
            status,
            cancellationToken);

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return new PagedResultDto<TicketResponseDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages,
            Items = tickets.Select(MapToResponseDto)
        };
    }

    /// <inheritdoc />
    public async Task<TicketResponseDto> UpdateTicketAsync(
        Guid id,
        UpdateTicketDto updateDto,
        CancellationToken cancellationToken = default)
    {
        var ticket = await _unitOfWork.Tickets.GetByIdAsync(id, cancellationToken);

        if (ticket == null)
        {
            throw new TicketNotFoundException(id);
        }

        // Apply updates using domain methods
        if (!string.IsNullOrWhiteSpace(updateDto.Usuario))
        {
            ticket.UpdateUsuario(updateDto.Usuario);
        }

        if (updateDto.Estatus.HasValue)
        {
            ticket.ChangeStatus(updateDto.Estatus.Value);
        }

        _unitOfWork.Tickets.Update(ticket);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponseDto(ticket);
    }

    /// <inheritdoc />
    public async Task DeleteTicketAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ticket = await _unitOfWork.Tickets.GetByIdAsync(id, cancellationToken);

        if (ticket == null)
        {
            throw new TicketNotFoundException(id);
        }

        _unitOfWork.Tickets.Delete(ticket);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Maps a Ticket entity to a TicketResponseDto.
    /// </summary>
    private static TicketResponseDto MapToResponseDto(Ticket ticket)
    {
        return new TicketResponseDto
        {
            Id = ticket.Id,
            Usuario = ticket.Usuario,
            FechaCreacion = ticket.FechaCreacion,
            FechaActualizacion = ticket.FechaActualizacion,
            Estatus = ticket.Estatus,
            EstatusDescripcion = ticket.Estatus.ToString()
        };
    }
}
