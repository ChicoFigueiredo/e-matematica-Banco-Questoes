using System;
using System.Collections.Generic;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class TagConhecimento
    {
        public TagConhecimento()
        {
            QuestaoTagConhecimento = new HashSet<QuestaoTagConhecimento>();
        }

        public int IdTagConhecimento { get; set; }
        public string? TagConhecimento1 { get; set; }

        public virtual ICollection<QuestaoTagConhecimento> QuestaoTagConhecimento { get; set; }
    }
}
