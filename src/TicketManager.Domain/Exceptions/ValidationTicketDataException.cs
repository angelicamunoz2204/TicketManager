namespace TicketManager.Domain.Exceptions;

/// <summary>
/// Exception thrown when Ticket data validation fails.
/// Maps to HTTP 400 Bad Request.
/// </summary>
public class ValidationTicketDataException : Exception
{
    public ValidationTicketDataException(string message) 
        : base(message)
    {
    }

    public ValidationTicketDataException(string message, Exception innerException) 
        : base(message, innerException)
    {
    }
}
