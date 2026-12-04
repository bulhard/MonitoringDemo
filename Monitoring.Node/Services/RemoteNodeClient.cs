
using Microsoft.AspNetCore.SignalR.Client;
using Monitoring.Contracts.Interfaces;
using Monitoring.Contracts.Models;
using Monitoring.Node.Stores;

namespace Monitoring.Node.Services
{
    public class RemoteNodeClient : IRemoteNodeClient
    {
        private readonly List<HubConnection> _connections;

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

        public async Task StartAsync(CancellationToken cancellationToken = default)
        {
            var connectTasks = _connections.Select(connection => ConnectWithRetryAsync(connection, cancellationToken));

            await Task.WhenAll(connectTasks);
        }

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
