using LatexRender5.Queue;
using System.Threading.Channels;
using WorkerServiceLatex;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) => {
        services.AddHostedService<Worker>();
        services.AddSingleton<Channel<LatexJob>>(_ =>
        {
            return Channel.CreateUnbounded<LatexJob>();
        });
        services.AddSingleton<MonitorLoop>();
    }).Build();


MonitorLoop monitorLoop = host.Services.GetRequiredService<MonitorLoop>()!;
monitorLoop.StartMonitorLoop();


await host.RunAsync();

while (true) { }