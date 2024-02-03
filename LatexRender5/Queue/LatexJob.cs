using KnowChico.DB.BancoQuestoes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LatexRender5.Queue
{
    public class LatexJob
    {
        public Questao Questao_a_Renderizar { get; set; } = new() { IdQuestao = (new Random()).Next(500, 505) };
        public DateTime DataHora_Solicitacao_Renderizacao { get; set; } = DateTime.Now;
        public int teste { get; set; } = (new Random()).Next(500,7000);
        public double largura { get; set; } = 100;
        public double margin { get; set; } = 3;
        public double dpi { get; set; } = 1200;
    }
}
