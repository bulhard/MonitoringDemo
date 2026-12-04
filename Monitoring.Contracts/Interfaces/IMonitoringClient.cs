using Monitoring.Contracts.Models;

namespace Monitoring.Contracts.Interfaces;

public interface IMonitoringClient
{
    Task ReceiveState(NodeState state);
}