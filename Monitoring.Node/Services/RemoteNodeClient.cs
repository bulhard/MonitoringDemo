using Microsoft.AspNetCore.SignalR.Client;
using Monitoring.Contracts.Interfaces;
using Monitoring.Contracts.Models;
using Monitoring.Node.Stores;

namespace Monitoring.Node.Services
{
    /// <summary>
    /// Manages SignalR connections to configured remote monitoring nodes.
    /// </summary>
    public class RemoteNodeClient : IRemoteNodeClient
    {
        private readonly List<HubConnection> _connections;

        /// <summary>
        /// Initializes a client for each URL in the <c>RemoteNodes</c> configuration section.
        /// Each connection subscribes to state updates and forwards them to the supplied node state store.
        /// </summary>
        /// <param name="configuration">Configuration containing the remote node URLs.</param>
        /// <param name="store">Store that receives states published by remote nodes.</param>
        public RemoteNodeClient(IConfiguration configuration, INodeStateStore store)
        {
            var urls = configuration.GetSection("RemoteNodes").Get<string[]>() ?? [];

            _connections = new();

            foreach (var url in urls)
            {
                var connection = new HubConnectionBuilder()
                    .WithUrl($"{url}/monitoring")
                    .WithAutomaticReconnect()
                    .Build();

                connection.On<NodeState>("ReceiveState", state => { store.Update(state); });

                _connections.Add(connection);
            }
        }

        /// <summary>
        /// Starts all configured remote node connections.
        /// </summary>
        /// <param name="cancellationToken">Token used to cancel connection attempts.</param>
        /// <returns>A task that completes when all connection attempts finish or are canceled.</returns>
        public async Task StartAsync(CancellationToken cancellationToken = default)
        {
            var connectTasks = _connections.Select(connection => ConnectWithRetryAsync(connection, cancellationToken));

            await Task.WhenAll(connectTasks);
        }

        /// <summary>
        /// Attempts to start a SignalR connection repeatedly with increasing delays.
        /// </summary>
        /// <param name="connection">The connection to start.</param>
        /// <param name="cancellationToken">Token used to cancel the retry loop.</param>
        /// <returns>A task that completes when the connection starts or startup is canceled.</returns>
        private async Task ConnectWithRetryAsync(HubConnection connection, CancellationToken cancellationToken)
        {
            // Забавяне между опитите (напр. 1с, 2с, 5с, 10с)
            var retryDelays = new[] { 1000, 2000, 5000, 10000 };
            int attempt = 0;

            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    await connection.StartAsync(cancellationToken);
                    // Успешно свързване - излизаме от цикъла
                    return;
                }
                catch (Exception) when (!cancellationToken.IsCancellationRequested)
                {
                    // Взимаме текущото време за изчакване (или максималното, ако опитите са повече)
                    int delay = retryDelays[Math.Min(attempt, retryDelays.Length - 1)];
                    attempt++;

                    // Тук можете да логнете предупреждение: "Връзката неуспешна, нов опит след {delay}ms..."

                    try
                    {
                        await Task.Delay(delay, cancellationToken);
                    }
                    catch (TaskCanceledException)
                    {
                        // Приложението се спира по време на изчакването
                        return;
                    }
                }
            }
        }

        /// <summary>
        /// Broadcasts the specified node state to each currently connected remote node.
        /// </summary>
        /// <param name="state">The node state to publish.</param>
        /// <returns>A task that completes after all connected nodes receive the state.</returns>
        public async Task BroadcastState(NodeState state)
        {
            foreach (var connection in _connections)
            {
                if (connection.State == HubConnectionState.Connected)
                {
                    await connection.InvokeAsync("PublishState", state);
                }
            }
        }
    }
}
