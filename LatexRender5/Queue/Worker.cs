using Chico.Latex;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace LatexRender5.Queue
{
    public class Worker : BackgroundService
    {
        const bool debug = true;
        const int parallel = 5;
        const int folga = 50;
        const int elapsedTime = 5 * 1000;

        private readonly Channel<LatexJob> _queue;
        private readonly ILogger<Worker> _logger;
        private CancellationToken _stoppingToken;

        public Worker(ILogger<Worker> logger, Channel<LatexJob> queue)
        {
            _logger = logger;
            _queue = queue;
        }
        
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _stoppingToken = stoppingToken;

            var tasks = new Task[parallel];
            
            for (int i = 0; i < parallel; i++)
            {
                tasks[i] = Consumer();
            }

            await Task.WhenAll(tasks);
        }

        public async Task Consumer()
        {
            long timeLapse = 0;
            while (true)
            {
                //_logger.LogInformation("Worker running at: {time} - Queue {Qtd}", DateTimeOffset.Now, _queue.Reader.Count);
                if (_queue.Reader.Count > 0)
                {
                    LatexJob j = await _queue.Reader.ReadAsync();
                    _logger.LogInformation("DeQueued work item {Item} is running. {DelayLoop} - Queue {Qtd}", j.Questao_a_Renderizar.IdQuestao, j.teste, _queue.Reader.Count);
                    LatexRender render = new(j);
                    await render.GenerateLatexPreview(true);
                }
                await Task.Delay(folga, _stoppingToken);
                if (debug)
                {
                    timeLapse += folga;
                    if (timeLapse >= elapsedTime)
                    {
                        _logger.LogInformation("Worker running at: {time} - Queue {Qtd}", DateTimeOffset.Now, _queue.Reader.Count);
                        timeLapse = 0;
                    }
                }
            }
        }


    }
}