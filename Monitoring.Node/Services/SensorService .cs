using Monitoring.Contracts.Interfaces;
using Monitoring.Contracts.Models;
using Monitoring.Node.Stores;

namespace Monitoring.Node.Services
{
    public class SensorService : BackgroundService
    {
        private readonly IRemoteNodeClient _client;
        private readonly INodeStateStore _store;

        private readonly string _nodeId;

        public SensorService(IConfiguration configuration, IRemoteNodeClient client, INodeStateStore store)
        {
            _client = client;
            _store = store;
            
            _nodeId = configuration["NodeId"]!;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                var newState = ReadSensors();

                var currentState = _store.Get(_nodeId);

                if (HasMeaningfulChange(currentState, newState))
                {
                    _store.Update(newState);

                    await _client.BroadcastState(newState);
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }
        }

        private NodeState ReadSensors()
        {
            return new NodeState
            {
                NodeId = _nodeId,
                Temperature = Random.Shared.NextDouble() * 40, // Simulate temperature between 0 and 40 degrees Celsius
                Humidity = Random.Shared.NextDouble() * 100, // Simulate humidity between 0% and 100%
                HasPower = Random.Shared.Next(0, 10) > 1, // Simulate power status with a 90% chance of being true
                LastUpdateUtc = DateTime.UtcNow
            };
        }

        private bool HasMeaningfulChange(NodeState? current, NodeState next)
        {
            if (current == null)
                return true;

            return
                Math.Abs(current.Temperature - next.Temperature) > 2 ||
                Math.Abs(current.Humidity - next.Humidity) > 5 ||
                current.HasPower != next.HasPower;
        }
    }
}
