using System;
using System.Collections.Generic;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class Questao_Tipo
    {
        public Questao_Tipo()
        {
            Questao = new HashSet<Questao>();
        }

        public short TipoQuestao { get; set; }
        public string? Nome_TipoQuestao { get; set; }
        public string? Apelido_TipoQuestao { get; set; }

        public virtual ICollection<Questao> Questao { get; set; }
    }
}
