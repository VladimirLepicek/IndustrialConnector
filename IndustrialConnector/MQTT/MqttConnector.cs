using System;
using System.Collections.Generic;
using System.Text;
using IndustrialConnector.Core;
using MQTTnet;

namespace IndustrialConnector.MQTT
{
    public class MqttConnector : IConnector
    {
        private readonly IMqttClient _client;
        private readonly MqttClientOptions _options;

        public bool IsConnected => _client.IsConnected;

        public event EventHandler<DataChangedEventArgs>? DataReceived;

        public MqttConnector(string host, int port)
        {
            var factory = new MqttClientFactory();
            _client = factory.CreateMqttClient();

            _options = new MqttClientOptionsBuilder()
                .WithTcpServer(host, port)
                .WithCleanSession()
                .Build();

            _client.ApplicationMessageReceivedAsync += OnMessageReceived;
        }

        private Task OnMessageReceived(MqttApplicationMessageReceivedEventArgs e)
        {
            var payload = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);

            DataReceived?.Invoke(this, new DataChangedEventArgs(
                tag: e.ApplicationMessage.Topic,
                value: payload,
                timestamp: DateTime.UtcNow
            ));

            return Task.CompletedTask;
        }
        public async Task ConnectAsync(CancellationToken ct = default)
        {
            await _client.ConnectAsync(_options, ct);
        }

        public async Task DisconnectAsync(CancellationToken ct = default)
        {
            await _client.DisconnectAsync(new MqttClientDisconnectOptions(), ct);
        }

        public Task<ConnectorReadResult> ReadAsync(string tag, CancellationToken ct = default)
        {
            throw new NotSupportedException("MQTT does not support direct read. Use subscriptions.");
        }

        public async Task WriteAsync(string tag, object value, CancellationToken ct = default)
        {
            var message = new MqttApplicationMessageBuilder()
                .WithTopic(tag)
                .WithPayload(value.ToString())
                .Build();

            await _client.PublishAsync(message, ct);
        }

        public async Task SubscribeAsync(string tag, CancellationToken ct = default)
        {
            await _client.SubscribeAsync(tag, MQTTnet.Protocol.MqttQualityOfServiceLevel.AtLeastOnce, ct);
        }

        public async Task UnsubscribeAsync(string tag, CancellationToken ct = default)
        {
            await _client.UnsubscribeAsync(tag, ct);
        }
    }
}
