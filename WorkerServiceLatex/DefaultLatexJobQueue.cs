using LatexRender5.Queue;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace WorkerServiceLatex
{
    //public class DefaultLatexJobQueue : ILatexJobQueue
    //{
    //    private Channel<LatexJob> _queueJob = Channel.CreateUnbounded<LatexJob>();

    //    public int Count => _queueJob.Reader.Count;

    //    public async Task<LatexJob> DequeueJob()
    //    {
    //        return await _queueJob.Reader.ReadAsync();
    //    }

    //    public void QueueJob(LatexJob job)
    //    {
    //        //if (job != null)
    //        //{
    //        //    LatexJob j = _queueJob.FirstOrDefault(w => w.Questao_a_Renderizar.IdQuestao == job.Questao_a_Renderizar.IdQuestao);
    //        //    if (j != null)
    //        //    {
    //        //        j.Questao_a_Renderizar = job.Questao_a_Renderizar;
    //        //        //Console.WriteLine("---> Latex running at: {time} - Queue {Qtd}", DateTimeOffset.Now, job.Questao_a_Renderizar.IdQuestao);
    //        //    }
    //        //    else
    //        //        _queueJob.Enqueue(job);
    //        //}
    //    }
    //}
}
