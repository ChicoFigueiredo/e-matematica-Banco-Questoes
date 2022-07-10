using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using WorkerServiceLatex;

namespace LatexRender5.Queue
{
    public class MonitorLoop
    {
        private readonly ILogger<MonitorLoop> _logger;
        private readonly CancellationToken _cancellationToken;
        private readonly Channel<LatexJob> _queue;

        public MonitorLoop(
            ILogger<MonitorLoop> logger,
            IHostApplicationLifetime applicationLifetime,
            Channel<LatexJob> queue
            )
        {
            _logger = logger;
            _cancellationToken = applicationLifetime.ApplicationStopping;
            _queue = queue;
        }

        public void StartMonitorLoop()
        {
            _logger.LogInformation($"{nameof(MonitorAsync)} loop is starting.");

            // Run a console user input loop in a background thread
            Task.Run(async () => await MonitorAsync());
        }

        private async ValueTask MonitorAsync()
        {
            while (!_cancellationToken.IsCancellationRequested)
            {
                var keyStroke = Console.ReadKey();
                if (keyStroke.Key == ConsoleKey.W)
                {
                    // Enqueue a background work item
                    for (int i = 0; i < 50; i++)
                    {
                        _logger.LogInformation($"queue.");
                        try
                        {
                            await _queue.Writer.WriteAsync(new LatexJob());
                        }
                        catch (Exception ex)
                        {
                            _logger.LogInformation($"   Erro == {ex.Message}");
                        }
                    }
                }
            }
        }

    }
}
