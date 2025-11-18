using TicketManager.Domain.Enums;

namespace TicketManager.Application.DTOs;

/// <summary>
/// DTO for Ticket responses.
/// </summary>
public class TicketResponseDto
{
    public Guid Id { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public DateTime FechaActualizacion { get; set; }
    public TicketStatus Estatus { get; set; }
    public string EstatusDescripcion { get; set; } = string.Empty;
}
