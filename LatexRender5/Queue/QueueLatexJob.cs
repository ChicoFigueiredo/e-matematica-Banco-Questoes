using BancoQuestoesDBModels.Models.BancoQuestoes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatexRender5.Queue
{
    public class QueueLatexJob
    {
        public Questao Questao_a_Renderizar { get; set; }
        public DateTime DataHora_Solicitacao_Renderizacao { get; set; } = DateTime.Now;
    }
}
