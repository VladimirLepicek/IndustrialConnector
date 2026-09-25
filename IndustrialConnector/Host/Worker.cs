using IndustrialConnector.Core;

namespace IndustrialConnector.Host
{
    public class Worker : BackgroundService
    {
        private readonly IConnector _connector;
        private readonly ILogger<Worker> _logger;

        public Worker(IConnector connector, ILogger<Worker> logger) 
        {
            _connector = connector;
            _logger = logger;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Worker staring...");

            //Connect to connector
            await _connector.ConnectAsync(stoppingToken);
            _logger.LogInformation("Connector connected: {Connected}", _connector.IsConnected);

            //Registration of event 
            _connector.DataReceived += OnDataRecived;

            //Subscription of tags(MQTT topic, OPC UA NodeId, S7 DB area, etc.)
            await _connector.SubscribeAsync("factory/line1/speed", stoppingToken);
            await _connector.SubscribeAsync("factory/line1/state", stoppingToken);

            _logger.LogInformation("Subscriptions registered.");

            //Worker running until token is canceled 

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }

            _logger.LogInformation("Worker stopping...");

            //Disconect for connector 
            await _connector.DisconnectAsync(stoppingToken);
        }

        private void OnDataRecived (object? sender, DataChangedEventArgs e) 
        {
            _logger.LogInformation("Data recived: {Tag} = {Value} ({Timestamp})", e.Tag, e.Value, e.Timestamp);
        }
    }
}
