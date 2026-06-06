namespace DevOpsDemo.Api.Models;

public class Deployment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Service { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Environment { get; set; } = "production";
    public string Status { get; set; } = "success";
    public string DeployedBy { get; set; } = string.Empty;
    public DateTime DeployedAt { get; set; } = DateTime.UtcNow;
    public int DurationSeconds { get; set; }
}

public class CreateDeploymentRequest
{
    public string Service { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Environment { get; set; } = "production";
    public string DeployedBy { get; set; } = string.Empty;
    public int DurationSeconds { get; set; }
}

// In-memory store (swap for DB in production)
public class DeploymentStore
{
    private readonly List<Deployment> _deployments = new()
    {
        new Deployment { Service = "api", Version = "1.0.0", DeployedBy = "github-actions", DurationSeconds = 45 },
        new Deployment { Service = "frontend", Version = "1.0.1", DeployedBy = "github-actions", DurationSeconds = 32 },
        new Deployment { Service = "api", Version = "1.0.2", DeployedBy = "github-actions", DurationSeconds = 41 },
    };

    public List<Deployment> GetAll() => _deployments.OrderByDescending(d => d.DeployedAt).ToList();

    public Deployment Add(CreateDeploymentRequest req)
    {
        var deployment = new Deployment
        {
            Service = req.Service,
            Version = req.Version,
            Environment = req.Environment,
            DeployedBy = req.DeployedBy,
            DurationSeconds = req.DurationSeconds
        };
        _deployments.Add(deployment);
        return deployment;
    }
}
