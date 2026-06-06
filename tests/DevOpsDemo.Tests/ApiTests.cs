using System.Net;
using System.Net.Http.Json;
using DevOpsDemo.Api.Models;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace DevOpsDemo.Tests;

public class ApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task HealthCheck_Returns200()
    {
        var response = await _client.GetAsync("/health");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task GetMetrics_ReturnsValidResponse()
    {
        var response = await _client.GetAsync("/metrics");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var metrics = await response.Content.ReadFromJsonAsync<dynamic>();
        metrics.Should().NotBeNull();
    }

    [Fact]
    public async Task GetDeployments_ReturnsListWithSeededData()
    {
        var response = await _client.GetAsync("/api/deployments");
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var deployments = await response.Content.ReadFromJsonAsync<List<Deployment>>();
        deployments.Should().NotBeNull();
        deployments!.Count.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task CreateDeployment_ReturnsCreated()
    {
        var request = new CreateDeploymentRequest
        {
            Service = "test-service",
            Version = "2.0.0",
            Environment = "staging",
            DeployedBy = "unit-test",
            DurationSeconds = 30
        };

        var response = await _client.PostAsJsonAsync("/api/deployments", request);
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var deployment = await response.Content.ReadFromJsonAsync<Deployment>();
        deployment.Should().NotBeNull();
        deployment!.Service.Should().Be("test-service");
        deployment.Version.Should().Be("2.0.0");
    }

    [Fact]
    public async Task CreateDeployment_WithEmptyService_ReturnsBadRequest()
    {
        var request = new CreateDeploymentRequest { Service = "" };
        var response = await _client.PostAsJsonAsync("/api/deployments", request);
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }
}
