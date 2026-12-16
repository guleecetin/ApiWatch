using ApiWatch.Infrastructure;
using ApiWatch.Worker;
using ApiWatch.Application;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<MonitorSchedulerWorker>();

var host = builder.Build();
host.Run();