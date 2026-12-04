using Monitoring.Contracts.Models;

namespace Monitoring.Contracts.Interfaces
{
    public interface IRemoteNodeClient
    {
        Task BroadcastState(NodeState state);
    }
}
