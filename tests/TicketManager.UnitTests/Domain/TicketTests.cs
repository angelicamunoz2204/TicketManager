using FluentAssertions;
using TicketManager.Domain.Entities;
using TicketManager.Domain.Enums;
using TicketManager.Domain.Exceptions;
using TicketManager.UnitTests.Builders;

namespace TicketManager.UnitTests.Domain;

/// <summary>
/// Unit tests for the Ticket entity ensuring domain logic correctness.
/// </summary>
public class TicketTests
{
    [Fact]
    public void Create_WithValidUsuario_ShouldCreateTicket()
    {
        // Arrange
        var usuario = "ValidUser";

        // Act
        var ticket = TicketBuilder.CreateDefault()
            .WithUsuario(usuario)
            .Build();

        // Assert
        ticket.Should().NotBeNull();
        ticket.Usuario.Should().Be(usuario);
        ticket.Estatus.Should().Be(TicketStatus.Abierto);
        ticket.FechaCreacion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
        ticket.FechaActualizacion.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(1));
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public void Create_WithInvalidUsuario_ShouldThrowValidationException(string invalidUsuario)
    {
        // Act
        Action act = () => Ticket.Create(invalidUsuario);

        // Assert
        act.Should().Throw<ValidationTicketDataException>()
            .WithMessage("El campo Usuario no puede estar vacío.");
    }

    [Fact]
    public void Create_WithUsuarioExceeding100Characters_ShouldThrowValidationException()
    {
        // Arrange
        var longUsuario = new string('A', 101);

        // Act
        Action act = () => Ticket.Create(longUsuario);

        // Assert
        act.Should().Throw<ValidationTicketDataException>()
            .WithMessage("El campo Usuario no puede exceder 100 caracteres.");
    }

    [Fact]
    public void UpdateUsuario_WithValidValue_ShouldUpdateUsuarioAndFechaActualizacion()
    {
        // Arrange
        var ticket = TicketBuilder.CreateDefault().Build();
        var oldFechaActualizacion = ticket.FechaActualizacion;
        Thread.Sleep(10); // Ensure time difference
        var newUsuario = "UpdatedUser";

        // Act
        ticket.UpdateUsuario(newUsuario);

        // Assert
        ticket.Usuario.Should().Be(newUsuario);
        ticket.FechaActualizacion.Should().BeAfter(oldFechaActualizacion);
    }

    [Fact]
    public void ChangeStatus_FromAbiertoToCerrado_ShouldUpdateStatus()
    {
        // Arrange
        var ticket = TicketBuilder.CreateDefault().Build();

        // Act
        ticket.ChangeStatus(TicketStatus.Cerrado);

        // Assert
        ticket.Estatus.Should().Be(TicketStatus.Cerrado);
    }

    [Fact]
    public void ChangeStatus_FromCerradoToAbierto_ShouldThrowInvalidStatusChangeException()
    {
        // Arrange
        var ticket = TicketBuilder.CreateDefault().Build();
        ticket.ChangeStatus(TicketStatus.Cerrado);

        // Act
        Action act = () => ticket.ChangeStatus(TicketStatus.Abierto);

        // Assert
        act.Should().Throw<InvalidTicketStatusChangeException>();
    }

    [Fact]
    public void ChangeStatus_ToSameStatus_ShouldThrowInvalidStatusChangeException()
    {
        // Arrange
        var ticket = TicketBuilder.CreateDefault().Build();

        // Act
        Action act = () => ticket.ChangeStatus(TicketStatus.Abierto);

        // Assert
        act.Should().Throw<InvalidTicketStatusChangeException>()
            .WithMessage("El ticket ya tiene el estatus Abierto.");
    }

    [Fact]
    public void Close_ShouldChangeStatusToCerrado()
    {
        // Arrange
        var ticket = TicketBuilder.CreateDefault().Build();

        // Act
        ticket.Close();

        // Assert
        ticket.Estatus.Should().Be(TicketStatus.Cerrado);
    }

    [Fact]
    public void IsValid_WithValidTicket_ShouldReturnTrue()
    {
        // Arrange
        var ticket = TicketBuilder.CreateDefault()
            .WithUsuario("ValidUser")
            .Build();

        // Act
        var isValid = ticket.IsValid();

        // Assert
        isValid.Should().BeTrue();
    }
}
