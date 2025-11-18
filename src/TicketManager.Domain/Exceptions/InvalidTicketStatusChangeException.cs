using TicketManager.Domain.Enums;

namespace TicketManager.Domain.Exceptions;

/// <summary>
/// Exception thrown when an invalid status transition is attempted on a Ticket.
/// Maps to HTTP 400 Bad Request.
/// </summary>
public class InvalidTicketStatusChangeException : Exception
{
    public InvalidTicketStatusChangeException(TicketStatus currentStatus, TicketStatus newStatus) 
        : base($"Cannot change ticket status from {currentStatus} to {newStatus}. Invalid status transition.")
    {
    }

    public InvalidTicketStatusChangeException(string message) 
        : base(message)
    {
    }
}
