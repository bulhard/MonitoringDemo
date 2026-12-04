using Microsoft.AspNetCore.SignalR;
using Monitoring.Contracts.Interfaces;
using Monitoring.Contracts.Models;
using Monitoring.Node.Stores;

namespace Monitoring.Node.Hubs;

public class MonitoringHub : Hub<IMonitoringClient>
{
    private readonly INodeStateStore _store;

    public MonitoringHub(INodeStateStore store)
    {
        _store = store;
    }

    public async Task PublishState(NodeState state)
    {
        _store.Update(state);

        await Clients.All.ReceiveState(state);
    }
}