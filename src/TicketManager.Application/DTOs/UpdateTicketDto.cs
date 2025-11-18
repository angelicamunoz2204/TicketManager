using System.ComponentModel.DataAnnotations;
using TicketManager.Domain.Enums;

namespace TicketManager.Application.DTOs;

/// <summary>
/// DTO for updating an existing Ticket.
/// </summary>
public class UpdateTicketDto
{
    /// <summary>
    /// The updated user value.
    /// </summary>
    [StringLength(100, ErrorMessage = "El campo Usuario no puede exceder 100 caracteres.")]
    public string? Usuario { get; set; }

    /// <summary>
    /// The updated status value.
    /// </summary>
    public TicketStatus? Estatus { get; set; }
}
