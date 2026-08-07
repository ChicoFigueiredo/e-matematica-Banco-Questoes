using System;
using System.Collections.Generic;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class Editor
    {
        public Editor()
        {
            Questao = new HashSet<Questao>();
        }

        public string Editora { get; set; } = null!;
        public string? Nome { get; set; }

        public virtual ICollection<Questao> Questao { get; set; }
    }
}
