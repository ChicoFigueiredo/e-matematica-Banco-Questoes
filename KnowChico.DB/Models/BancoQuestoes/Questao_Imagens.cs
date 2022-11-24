using System;
using System.Collections.Generic;

#nullable disable

namespace KnowChico.DB.BancoQuestoes
{
    public partial class Questao_Imagens
    {
        public long IdQuestao_Imagem { get; set; }
        public long IdQuestao { get; set; }
        public DateTime? QuestionImageDate { get; set; }
        public string HashTagLabel { get; set; }
        public string Path { get; set; }
        public byte[] ImageContent { get; set; }

        public virtual Questao IdQuestaoNavigation { get; set; }
    }
}
