using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using TicketManager.Application.DTOs;
using TicketManager.Domain.Enums;
using TicketManager.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace TicketManager.IntegrationTests;

/// <summary>
/// Integration tests for TicketsController ensuring end-to-end functionality.
/// </summary>
public class TicketsControllerIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<Program> _factory;
    private readonly string _dbName;

    public TicketsControllerIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _dbName = "TestDb_" + Guid.NewGuid();
        
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove existing DbContext configuration
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<TicketManagerDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                // Add in-memory database for testing with root provider
                services.AddDbContext<TicketManagerDbContext>(options =>
                {
                    options.UseInMemoryDatabase(_dbName);
                }, ServiceLifetime.Scoped, ServiceLifetime.Singleton);

                // Ensure database is created
                var sp = services.BuildServiceProvider();
                using var scope = sp.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<TicketManagerDbContext>();
                db.Database.EnsureCreated();
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task CreateTicket_WithValidData_ShouldReturnCreatedTicket()
    {
        // Arrange
        var createDto = new CreateTicketDto { Usuario = "IntegrationTestUser" };

        // Act
        var response = await _client.PostAsJsonAsync("/api/tickets", createDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdTicket = await response.Content.ReadFromJsonAsync<TicketResponseDto>();
        createdTicket.Should().NotBeNull();
        createdTicket!.Usuario.Should().Be(createDto.Usuario);
        createdTicket.Estatus.Should().Be(TicketStatus.Abierto);
    }

    [Fact]
    public async Task GetTicketById_WithExistingId_ShouldReturnTicket()
    {
        // Arrange - Create a ticket first
        var createDto = new CreateTicketDto { Usuario = "TestUser" };
        var createResponse = await _client.PostAsJsonAsync("/api/tickets", createDto);
        var createdTicket = await createResponse.Content.ReadFromJsonAsync<TicketResponseDto>();

        // Act
        var response = await _client.GetAsync($"/api/tickets/{createdTicket!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var ticket = await response.Content.ReadFromJsonAsync<TicketResponseDto>();
        ticket.Should().NotBeNull();
        ticket!.Id.Should().Be(createdTicket.Id);
        ticket.Usuario.Should().Be(createDto.Usuario);
    }

    [Fact]
    public async Task GetTicketById_WithNonExistingId_ShouldReturn404()
    {
        // Arrange
        var nonExistingId = Guid.NewGuid();

        // Act
        var response = await _client.GetAsync($"/api/tickets/{nonExistingId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTickets_WithPagination_ShouldReturnPagedResult()
    {
        // Arrange - Create multiple tickets
        for (int i = 1; i <= 5; i++)
        {
            var createDto = new CreateTicketDto { Usuario = $"User{i}" };
            await _client.PostAsJsonAsync("/api/tickets", createDto);
        }

        // Act
        var response = await _client.GetAsync("/api/tickets?page=1&pageSize=3");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var pagedResult = await response.Content.ReadFromJsonAsync<PagedResultDto<TicketResponseDto>>();
        pagedResult.Should().NotBeNull();
        pagedResult!.Items.Should().HaveCountLessThanOrEqualTo(3);
        pagedResult.TotalCount.Should().BeGreaterThanOrEqualTo(5);
    }

    [Fact]
    public async Task UpdateTicket_WithValidData_ShouldUpdateAndReturnTicket()
    {
        // Arrange - Create a ticket first
        var createDto = new CreateTicketDto { Usuario = "OriginalUser" };
        var createResponse = await _client.PostAsJsonAsync("/api/tickets", createDto);
        var createdTicket = await createResponse.Content.ReadFromJsonAsync<TicketResponseDto>();

        var updateDto = new UpdateTicketDto
        {
            Usuario = "UpdatedUser",
            Estatus = TicketStatus.Cerrado
        };

        // Act
        var response = await _client.PutAsJsonAsync($"/api/tickets/{createdTicket!.Id}", updateDto);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var updatedTicket = await response.Content.ReadFromJsonAsync<TicketResponseDto>();
        updatedTicket.Should().NotBeNull();
        updatedTicket!.Usuario.Should().Be(updateDto.Usuario);
        updatedTicket.Estatus.Should().Be(updateDto.Estatus);
    }

    [Fact]
    public async Task DeleteTicket_WithExistingId_ShouldReturnNoContent()
    {
        // Arrange - Create a ticket first
        var createDto = new CreateTicketDto { Usuario = "ToBeDeleted" };
        var createResponse = await _client.PostAsJsonAsync("/api/tickets", createDto);
        var createdTicket = await createResponse.Content.ReadFromJsonAsync<TicketResponseDto>();

        // Act
        var response = await _client.DeleteAsync($"/api/tickets/{createdTicket!.Id}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Verify it's deleted
        var getResponse = await _client.GetAsync($"/api/tickets/{createdTicket.Id}");
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    public void Dispose()
    {
        _client?.Dispose();
        _factory?.Dispose();
    }
}
