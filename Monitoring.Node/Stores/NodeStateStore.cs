using System.Collections.Concurrent;
using Monitoring.Contracts.Models;

namespace Monitoring.Node.Stores;

public sealed class NodeStateStore : INodeStateStore
{
    private readonly ConcurrentDictionary<string, NodeState> _states = new(StringComparer.OrdinalIgnoreCase);

    public void Update(NodeState state)
    {
        _states.AddOrUpdate(state.NodeId, state, (_, _) => state);
    }

    public NodeState? Get(string nodeId)
    {
        return _states.TryGetValue(nodeId, out var state)
            ? state
            : null;
    }

    public IReadOnlyCollection<NodeState> GetAll()
    {
        return _states.Values.ToArray();
    }
}