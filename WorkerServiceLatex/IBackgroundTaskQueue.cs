using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace LatexRender5.Queue
{
    public interface IBackgroundTaskQueue
    {
        ValueTask QueueBackgroundWorkItemAsync(int jocasta, Func<CancellationToken, int, ValueTask> workItem);

        ValueTask<Func<CancellationToken, int, ValueTask>> DequeueAsync(CancellationToken cancellationToken);
    }
}
