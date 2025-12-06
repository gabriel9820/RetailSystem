using Microsoft.Extensions.Hosting;

Console.Title = "Billing";

var builder = Host.CreateApplicationBuilder(args);

var endpointConfiguration = new EndpointConfiguration("Billing");
endpointConfiguration.UseSerialization<SystemJsonSerializer>();
endpointConfiguration.EnableInstallers();

var transport = endpointConfiguration.UseTransport<RabbitMQTransport>();
transport.ConnectionString("host=localhost;port=5673");
transport.UseConventionalRoutingTopology(QueueType.Quorum);

builder.UseNServiceBus(endpointConfiguration);

var app = builder.Build();

await app.RunAsync();