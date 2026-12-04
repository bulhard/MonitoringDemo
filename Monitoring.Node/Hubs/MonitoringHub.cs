using Microsoft.AspNetCore.SignalR;
using Monitoring.Contracts.Interfaces;
using Monitoring.Contracts.Models;
using Monitoring.Node.Stores;

namespace Monitoring.Node.Hubs;

/// <summary>
/// Provides a SignalR hub for publishing monitoring state updates to all connected clients.
/// </summary>
public class MonitoringHub : Hub<IMonitoringClient>
{
    private readonly INodeStateStore _store;

    /// <summary>
    /// Initializes a new instance of the <see cref="MonitoringHub"/> class.
    /// </summary>
    /// <param name="store">The store used to persist and update node state.</param>
    public MonitoringHub(INodeStateStore store)
    {
        _store = store;
    }

    /// <summary>
    /// Updates the stored node state and broadcasts it to all connected monitoring clients.
    /// </summary>
    /// <param name="state">The latest state of the monitoring node.</param>
    /// <returns>A task representing the asynchronous publish operation.</returns>
    public async Task PublishState(NodeState state)
    {
        _store.Update(state);

        await Clients.All.ReceiveState(state);
    }
}