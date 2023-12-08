using System;
using System.Collections.Generic;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class QuestaoTagConhecimento
    {
        public long IdQuestaoTagConhecimento { get; set; }
        public long IdQuestao { get; set; }
        public int IdTagConhecimento { get; set; }

        public virtual Questao IdQuestaoNavigation { get; set; } = null!;
        public virtual TagConhecimento IdTagConhecimentoNavigation { get; set; } = null!;
    }
}
