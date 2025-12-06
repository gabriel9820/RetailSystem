using Microsoft.Extensions.Hosting;

Console.Title = "Shipping";

var builder = Host.CreateApplicationBuilder(args);

var endpointConfiguration = new EndpointConfiguration("Shipping");
endpointConfiguration.UseSerialization<SystemJsonSerializer>();
endpointConfiguration.EnableInstallers();

var transport = endpointConfiguration.UseTransport<RabbitMQTransport>();
transport.ConnectionString("host=localhost;port=5673");
transport.UseConventionalRoutingTopology(QueueType.Quorum);

builder.UseNServiceBus(endpointConfiguration);

var app = builder.Build();

await app.RunAsync();