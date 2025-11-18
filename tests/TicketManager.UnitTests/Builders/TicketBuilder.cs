using TicketManager.Domain.Entities;
using TicketManager.Domain.Enums;

namespace TicketManager.UnitTests.Builders;

/// <summary>
/// Test Data Builder for creating Ticket instances in tests.
/// Implements the Builder pattern for test data creation.
/// </summary>
public class TicketBuilder
{
    private string _usuario = "TestUser";
    private TicketStatus _estatus = TicketStatus.Abierto;

    public static TicketBuilder CreateDefault()
    {
        return new TicketBuilder();
    }

    public TicketBuilder WithUsuario(string usuario)
    {
        _usuario = usuario;
        return this;
    }

    public TicketBuilder WithEstatus(TicketStatus estatus)
    {
        _estatus = estatus;
        return this;
    }

    public Ticket Build()
    {
        return Ticket.Create(_usuario);
    }
}
