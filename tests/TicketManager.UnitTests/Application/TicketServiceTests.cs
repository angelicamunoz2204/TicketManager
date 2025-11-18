using FluentAssertions;
using Moq;
using TicketManager.Application.DTOs;
using TicketManager.Application.Interfaces;
using TicketManager.Application.Services;
using TicketManager.Domain.Entities;
using TicketManager.Domain.Enums;
using TicketManager.Domain.Exceptions;
using TicketManager.UnitTests.Builders;

namespace TicketManager.UnitTests.Application;

/// <summary>
/// Unit tests for TicketService ensuring business logic is correct.
/// Uses Moq for mocking dependencies.
/// </summary>
public class TicketServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly Mock<ITicketRepository> _ticketRepositoryMock;
    private readonly TicketService _sut; // System Under Test

    public TicketServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _ticketRepositoryMock = new Mock<ITicketRepository>();

        _unitOfWorkMock.Setup(uow => uow.Tickets).Returns(_ticketRepositoryMock.Object);

        _sut = new TicketService(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task CreateTicketAsync_WithValidDto_ShouldCreateAndReturnTicket()
    {
        // Arrange
        var createDto = new CreateTicketDto { Usuario = "TestUser" };

        // Act
        var result = await _sut.CreateTicketAsync(createDto);

        // Assert
        result.Should().NotBeNull();
        result.Usuario.Should().Be(createDto.Usuario);
        result.Estatus.Should().Be(TicketStatus.Abierto);

        _ticketRepositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Ticket>(), It.IsAny<CancellationToken>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetTicketByIdAsync_WithExistingId_ShouldReturnTicket()
    {
        // Arrange
        var ticketId = Guid.NewGuid();
        var ticket = TicketBuilder.CreateDefault().Build();

        _ticketRepositoryMock
            .Setup(r => r.GetByIdAsync(ticketId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticket);

        // Act
        var result = await _sut.GetTicketByIdAsync(ticketId);

        // Assert
        result.Should().NotBeNull();
        result.Usuario.Should().Be(ticket.Usuario);
    }

    [Fact]
    public async Task GetTicketByIdAsync_WithNonExistingId_ShouldThrowNotFoundException()
    {
        // Arrange
        var ticketId = Guid.NewGuid();

        _ticketRepositoryMock
            .Setup(r => r.GetByIdAsync(ticketId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Ticket?)null);

        // Act
        Func<Task> act = async () => await _sut.GetTicketByIdAsync(ticketId);

        // Assert
        await act.Should().ThrowAsync<TicketNotFoundException>();
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(-1, 10)]
    public async Task GetTicketsPagedAsync_WithInvalidPage_ShouldThrowValidationException(int page, int pageSize)
    {
        // Act
        Func<Task> act = async () => await _sut.GetTicketsPagedAsync(page, pageSize);

        // Assert
        await act.Should().ThrowAsync<ValidationTicketDataException>()
            .WithMessage("El número de página debe ser mayor o igual a 1.");
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(1, 101)]
    public async Task GetTicketsPagedAsync_WithInvalidPageSize_ShouldThrowValidationException(int page, int pageSize)
    {
        // Act
        Func<Task> act = async () => await _sut.GetTicketsPagedAsync(page, pageSize);

        // Assert
        await act.Should().ThrowAsync<ValidationTicketDataException>()
            .WithMessage("El tamaño de página debe estar entre 1 y 100.");
    }

    [Fact]
    public async Task GetTicketsPagedAsync_WithValidParameters_ShouldReturnPagedResult()
    {
        // Arrange
        var tickets = new List<Ticket>
        {
            TicketBuilder.CreateDefault().Build(),
            TicketBuilder.CreateDefault().Build()
        };
        var totalCount = 2;

        _ticketRepositoryMock
            .Setup(r => r.GetPagedAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<TicketStatus?>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((tickets, totalCount));

        // Act
        var result = await _sut.GetTicketsPagedAsync(1, 10);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(totalCount);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
    }

    [Fact]
    public async Task UpdateTicketAsync_WithExistingTicket_ShouldUpdateAndReturn()
    {
        // Arrange
        var ticketId = Guid.NewGuid();
        var ticket = TicketBuilder.CreateDefault().Build();
        var updateDto = new UpdateTicketDto
        {
            Usuario = "UpdatedUser",
            Estatus = TicketStatus.Cerrado
        };

        _ticketRepositoryMock
            .Setup(r => r.GetByIdAsync(ticketId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticket);

        // Act
        var result = await _sut.UpdateTicketAsync(ticketId, updateDto);

        // Assert
        result.Should().NotBeNull();
        result.Usuario.Should().Be(updateDto.Usuario);
        result.Estatus.Should().Be(updateDto.Estatus.Value);

        _ticketRepositoryMock.Verify(
            r => r.Update(It.IsAny<Ticket>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteTicketAsync_WithExistingTicket_ShouldDelete()
    {
        // Arrange
        var ticketId = Guid.NewGuid();
        var ticket = TicketBuilder.CreateDefault().Build();

        _ticketRepositoryMock
            .Setup(r => r.GetByIdAsync(ticketId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(ticket);

        // Act
        await _sut.DeleteTicketAsync(ticketId);

        // Assert
        _ticketRepositoryMock.Verify(
            r => r.Delete(It.IsAny<Ticket>()),
            Times.Once);

        _unitOfWorkMock.Verify(
            uow => uow.SaveChangesAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task DeleteTicketAsync_WithNonExistingTicket_ShouldThrowNotFoundException()
    {
        // Arrange
        var ticketId = Guid.NewGuid();

        _ticketRepositoryMock
            .Setup(r => r.GetByIdAsync(ticketId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Ticket?)null);

        // Act
        Func<Task> act = async () => await _sut.DeleteTicketAsync(ticketId);

        // Assert
        await act.Should().ThrowAsync<TicketNotFoundException>();
    }
}
