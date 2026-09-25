using IndustrialConnector.Core;
using IndustrialConnector.Host;
using IndustrialConnector.MQTT;

var builder = Host.CreateApplicationBuilder(args);

// Načtení konfigurace
var config = builder.Configuration.GetSection("Mqtt");
var host = config.GetValue<string>("Host") ?? "localhost";
var port = config.GetValue<int>("Port");

// Registrace konektoru
builder.Services.AddSingleton<IConnector>(sp =>
    new MqttConnector(host, port)
);

// Registrace Worker služby
builder.Services.AddHostedService<Worker>();

var app = builder.Build();
app.Run();