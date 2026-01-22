using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace HelloApi.IntegrationTests;

public class HelloApiTests 
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public HelloApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task HelloEndpoint_ReturnsHelloMessage()
    {
        // Act
        var response = await _client.GetAsync("/hello");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var content = await response.Content.ReadAsStringAsync();
        Assert.Equal("Hello from API", content);
    }
}
