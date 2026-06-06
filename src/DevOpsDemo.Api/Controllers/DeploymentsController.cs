using DevOpsDemo.Api.Models;
using Microsoft.AspNetCore.Mvc;

namespace DevOpsDemo.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeploymentsController : ControllerBase
{
    private readonly DeploymentStore _store;
    private static readonly DateTime _startTime = DateTime.UtcNow;

    public DeploymentsController(DeploymentStore store)
    {
        _store = store;
    }

    [HttpGet]
    public IActionResult GetAll() => Ok(_store.GetAll());

    [HttpPost]
    public IActionResult Create([FromBody] CreateDeploymentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Service))
            return BadRequest(new { error = "Service name is required" });

        var deployment = _store.Add(request);
        return CreatedAtAction(nameof(GetAll), new { id = deployment.Id }, deployment);
    }

    [HttpGet("/metrics")]
    public IActionResult Metrics()
    {
        var deployments = _store.GetAll();
        return Ok(new
        {
            version = "1.0.0",
            buildNumber = Environment.GetEnvironmentVariable("BUILD_NUMBER") ?? "local",
            uptimeSeconds = (int)(DateTime.UtcNow - _startTime).TotalSeconds,
            totalDeployments = deployments.Count,
            successRate = deployments.Any()
                ? $"{deployments.Count(d => d.Status == "success") * 100 / deployments.Count}%"
                : "N/A",
            avgDeployDurationSeconds = deployments.Any()
                ? deployments.Average(d => d.DurationSeconds)
                : 0,
            lastDeploy = deployments.FirstOrDefault()?.DeployedAt
        });
    }
}
