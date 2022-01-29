using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public partial class Questao_Itens
    {
        public long IdQuestao_Itens { get; set; }
        public long IdQuestao { get; set; }
        public short Ordem { get; set; }
        public string Marcacao { get; set; }
        public bool Correta { get; set; }
        public string latexOrigin { get; set; }
        public string latexItem { get; set; }
        public string latexResposta { get; set; }

        public virtual Questao IdQuestaoNavigation { get; set; }
    }
}
