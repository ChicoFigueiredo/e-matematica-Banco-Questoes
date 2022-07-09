using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public partial class Questoes_Numeracao
    {
        public Questoes_Numeracao()
        {
            Questao = new HashSet<Questao>();
        }

        public byte Numeracao { get; set; }
        public string Nome_Numeracao { get; set; }
        public string Apelido_Numeracao { get; set; }

        public virtual ICollection<Questao> Questao { get; set; }
    }
}
