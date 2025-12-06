using Microsoft.Extensions.Hosting;

Console.Title = "Inventory";

var builder = Host.CreateApplicationBuilder(args);

var endpointConfiguration = new EndpointConfiguration("Inventory");
endpointConfiguration.UseSerialization<SystemJsonSerializer>();
endpointConfiguration.EnableInstallers();

var transport = endpointConfiguration.UseTransport<RabbitMQTransport>();
transport.ConnectionString("host=localhost;port=5673");
transport.ManagementApiConfiguration("http://localhost:15673");
transport.UseConventionalRoutingTopology(QueueType.Quorum);

builder.UseNServiceBus(endpointConfiguration);

var app = builder.Build();

await app.RunAsync();