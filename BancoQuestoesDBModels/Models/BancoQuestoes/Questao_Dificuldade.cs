using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public partial class Questao_Dificuldade
    {
        public Questao_Dificuldade()
        {
            Questao = new HashSet<Questao>();
        }

        public byte Dificuldade { get; set; }
        public string Nome_Dificuldade { get; set; }
        public string Apelido_Dificuldade { get; set; }

        public virtual ICollection<Questao> Questao { get; set; }
    }
}
