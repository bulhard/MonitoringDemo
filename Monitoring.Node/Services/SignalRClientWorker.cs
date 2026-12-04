namespace Monitoring.Node.Services
{
    public class SignalRClientWorker : BackgroundService
    {
        private readonly RemoteNodeClient _client;

        public SignalRClientWorker(RemoteNodeClient client)
        {
            _client = client;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            // ExecuteAsync автоматично работи във фонов режим и НЕ блокира стартирането на сървъра
            await _client.StartAsync(stoppingToken);
        }
    }
}
