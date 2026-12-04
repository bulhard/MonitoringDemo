using Monitoring.Contracts.Models;

namespace Monitoring.Node.Stores;

public interface INodeStateStore
{
    void Update(NodeState state);

    NodeState? Get(string nodeId);

    IReadOnlyCollection<NodeState> GetAll();
}