using System.ComponentModel.DataAnnotations;

namespace TicketManager.Application.DTOs;

/// <summary>
/// DTO for creating a new Ticket.
/// </summary>
public class CreateTicketDto
{
    /// <summary>
    /// The user responsible for or creator of the ticket.
    /// </summary>
    [Required(ErrorMessage = "El campo Usuario es obligatorio.")]
    [StringLength(100, ErrorMessage = "El campo Usuario no puede exceder 100 caracteres.")]
    public string Usuario { get; set; } = string.Empty;
}
