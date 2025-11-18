using TicketManager.Domain.Enums;
using TicketManager.Domain.Exceptions;

namespace TicketManager.Domain.Entities;

/// <summary>
/// Represents a Ticket entity with rich domain logic.
/// </summary>
public class Ticket
{
    // Private backing field
    private string _usuario = string.Empty;

    /// <summary>
    /// Gets the unique identifier for the Ticket.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the user responsible for or creator of the Ticket.
    /// Private setter ensures modifications only through domain methods with validation.
    /// </summary>
    public string Usuario
    {
        get => _usuario;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ValidationTicketDataException("El campo Usuario no puede estar vacío.");
            
            if (value.Length > 100)
                throw new ValidationTicketDataException("El campo Usuario no puede exceder 100 caracteres.");
            
            _usuario = value;
        }
    }

    /// <summary>
    /// Gets the creation date of the Ticket.
    /// Private setter prevents external modification - immutable after creation.
    /// </summary>
    public DateTime FechaCreacion { get; private set; }

    /// <summary>
    /// Gets the last update date of the Ticket.
    /// Private setter ensures updates only through domain methods.
    /// </summary>
    public DateTime FechaActualizacion { get; private set; }

    /// <summary>
    /// Gets the current status of the Ticket.
    /// Private setter enforces status transitions through ChangeStatus() with business rules.
    /// </summary>
    public TicketStatus Estatus { get; private set; }

    /// <summary>
    /// Private constructor for EF Core materialization.
    /// </summary>
    private Ticket()
    {
    }

    /// <summary>
    /// Creates a new Ticket instance with business validations.
    /// </summary>
    /// <param name="usuario">The user responsible for the ticket</param>
    /// <returns>A new valid Ticket instance</returns>
    public static Ticket Create(string usuario)
    {
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Usuario = usuario,
            FechaCreacion = DateTime.UtcNow,
            FechaActualizacion = DateTime.UtcNow,
            Estatus = TicketStatus.Abierto
        };

        return ticket;
    }

    /// <summary>
    /// Updates the Usuario field with validation.
    /// </summary>
    /// <param name="nuevoUsuario">The new user value</param>
    public void UpdateUsuario(string nuevoUsuario)
    {
        Usuario = nuevoUsuario;
        FechaActualizacion = DateTime.UtcNow;
    }

    /// <summary>
    /// Changes the Ticket status with business rule validation.
    /// Implements domain logic for valid status transitions.
    /// </summary>
    /// <param name="nuevoEstatus">The new status to set</param>
    public void ChangeStatus(TicketStatus nuevoEstatus)
    {
        // Business rule: Cannot change from Closed to Open
        if (Estatus == TicketStatus.Cerrado && nuevoEstatus == TicketStatus.Abierto)
        {
            throw new InvalidTicketStatusChangeException(Estatus, nuevoEstatus);
        }

        // Business rule: Cannot change to the same status
        if (Estatus == nuevoEstatus)
        {
            throw new InvalidTicketStatusChangeException($"El ticket ya tiene el estatus {nuevoEstatus}.");
        }

        Estatus = nuevoEstatus;
        FechaActualizacion = DateTime.UtcNow;
    }

    /// <summary>
    /// Closes the Ticket. Business method for common operation.
    /// </summary>
    public void Close()
    {
        ChangeStatus(TicketStatus.Cerrado);
    }

    /// <summary>
    /// Validates the Ticket entity ensuring all business rules are met.
    /// </summary>
    /// <returns>True if valid, otherwise throws ValidationTicketDataException</returns>
    public bool IsValid()
    {
        if (string.IsNullOrWhiteSpace(Usuario))
            throw new ValidationTicketDataException("El campo Usuario es obligatorio.");

        if (FechaCreacion == default)
            throw new ValidationTicketDataException("La FechaCreacion debe ser válida.");

        return true;
    }
}
