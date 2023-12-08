using System;
using System.Collections.Generic;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class Questao_Imagens
    {
        public long IdQuestao_Imagem { get; set; }
        public long IdQuestao { get; set; }
        public DateTime? QuestionImageDate { get; set; }
        public string? HashTagLabel { get; set; }
        public double Largura { get; set; }
        public string? LarguraMetrica { get; set; }
        public double Altura { get; set; }
        public string? AlturaMetrica { get; set; }
        public bool CentrarHorizontal { get; set; }
        public bool PosicaoFigura { get; set; }
        public string? LegendaPosicao { get; set; }
        public string? LegendaCurta { get; set; }
        public string? LegendaLonga { get; set; }
        public string? Rótulo { get; set; }
        public string? Posicao { get; set; }
        public bool DuasColunas { get; set; }
        public string? Path { get; set; }
        public byte[]? ImageContent { get; set; }

        public virtual Questao IdQuestaoNavigation { get; set; } = null!;
    }
}
