using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TaskFlow.Application.Common.Interfaces;
using TaskFlow.Domain.Entities;

namespace TaskFlow.IntegrationTests.Endpoints;

public sealed class UserEndpointsTests : IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public UserEndpointsTests()
    {
        _factory = new WebApplicationFactory<Program>().WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting(
                "ConnectionStrings:DefaultConnection",
                "Server=localhost;Database=unused");

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<IAppDbContext>();
                services.AddSingleton<IAppDbContext, InMemoryAppDbContext>();
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task CreateUser_ReturnsCreatedUser()
    {
        var response = await _client.PostAsJsonAsync("/api/users", new
        {
            email = "user@example.com",
            displayName = "Example User",
            password = "A-secure-password!"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        using var body = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal("user@example.com", body.RootElement.GetProperty("email").GetString());
        Assert.Equal("Example User", body.RootElement.GetProperty("displayName").GetString());
    }

    public void Dispose()
    {
        _client.Dispose();
        _factory.Dispose();
    }

    private sealed class InMemoryAppDbContext : IAppDbContext
    {
        private readonly List<User> _users = [];

        public IQueryable<User> Users => _users.AsQueryable();

        public void AddUser(User user) => _users.Add(user);

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
            Task.FromResult(1);
    }
}
