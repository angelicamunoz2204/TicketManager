namespace TicketManager.Domain.Exceptions;

/// <summary>
/// Exception thrown when a Ticket is not found in the system.
/// Maps to HTTP 404 Not Found.
/// </summary>
public class TicketNotFoundException : Exception
{
    public TicketNotFoundException(Guid ticketId) 
        : base($"Ticket with ID {ticketId} was not found.")
    {
    }

    public TicketNotFoundException(Guid ticketId, Exception innerException) 
        : base($"Ticket with ID {ticketId} was not found.", innerException)
    {
    }
}
