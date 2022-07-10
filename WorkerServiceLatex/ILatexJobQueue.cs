using LatexRender5.Queue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WorkerServiceLatex
{
    public interface ILatexJobQueue
    {
        void QueueJob(LatexJob job);
        LatexJob DequeueJob();
        int Count { get; }
    }
}
