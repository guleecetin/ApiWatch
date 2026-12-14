using ApiWatch.Infrastructure;
using ApiWatch.Worker;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<MonitorSchedulerWorker>();

var host = builder.Build();
host.Run();