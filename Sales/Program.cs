using Inventory.Messages;
using Microsoft.Extensions.Hosting;

Console.Title = "Sales";

var builder = Host.CreateApplicationBuilder(args);

var endpointConfiguration = new EndpointConfiguration("Sales");
endpointConfiguration.UseSerialization<SystemJsonSerializer>();
endpointConfiguration.EnableInstallers();

var transport = endpointConfiguration.UseTransport<RabbitMQTransport>();
transport.ConnectionString("host=localhost;port=5673");
transport.UseConventionalRoutingTopology(QueueType.Quorum);

var routing = transport.Routing();
routing.RouteToEndpoint(typeof(CheckStockAvailability), "Inventory");

builder.UseNServiceBus(endpointConfiguration);

var app = builder.Build();

await app.RunAsync();