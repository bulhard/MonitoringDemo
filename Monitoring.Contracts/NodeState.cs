namespace Monitoring.Contracts.Models;

public class NodeState
{
    public string NodeId { get; set; } = string.Empty;

    public double Temperature { get; set; }

    public double Humidity { get; set; }

    public bool HasPower { get; set; }

    public DateTime LastUpdateUtc { get; set; }
}