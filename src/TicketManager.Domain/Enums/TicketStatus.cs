namespace TicketManager.Domain.Enums;

/// <summary>
/// Enumeration representing the possible status values for a Ticket.
/// </summary>
public enum TicketStatus
{
    /// <summary>
    /// The ticket is open and awaiting action.
    /// </summary>
    Abierto = 0,
    
    /// <summary>
    /// The ticket has been closed.
    /// </summary>
    Cerrado = 1
}
