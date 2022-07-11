using LatexRender5.Queue;
using System.Threading.Channels;

namespace WorkerServiceLatex
{
    public class Worker : BackgroundService
    {
        private readonly Channel<LatexJob> _queue;
        private readonly ILogger<Worker> _logger;

        public Worker(ILogger<Worker> logger, Channel<LatexJob> queue)
        {
            _logger = logger;
            _queue = queue;
        }
        
        private CancellationToken _stoppingToken;

        public async Task Consumer()
        {
            while (true)
            {
                _logger.LogInformation("Worker running at: {time} - Queue {Qtd}", DateTimeOffset.Now, _queue.Reader.Count);
                if (_queue.Reader.Count > 0)
                {
                    LatexJob j = await _queue.Reader.ReadAsync();
                    _logger.LogInformation("DeQueued work item {Item} is running. {DelayLoop} - Queue {Qtd}", j.Questao_a_Renderizar.IdQuestao, j.teste, _queue.Reader.Count);
                    await Task.Delay(j.teste, _stoppingToken);
                }
                await Task.Delay(1000, _stoppingToken);
            }
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _stoppingToken = stoppingToken;

            const int parallel = 30;
            var tasks = new Task[parallel];
            
            for (int i = 0; i < parallel; i++)
            {
                tasks[i] = Consumer();
            }

            await Task.WhenAll(tasks);
        }
    }
}