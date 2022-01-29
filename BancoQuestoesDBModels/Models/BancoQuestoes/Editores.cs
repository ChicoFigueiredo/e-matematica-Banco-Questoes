using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public partial class Editores
    {
        public Editores()
        {
            Questao = new HashSet<Questao>();
        }

        public string Editora { get; set; }
        public string Nome { get; set; }

        public virtual ICollection<Questao> Questao { get; set; }
    }
}
