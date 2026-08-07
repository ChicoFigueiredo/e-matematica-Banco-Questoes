using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

#nullable disable

namespace KnowChico.DB.BancoQuestoes
{
    public partial class Questao_Imagens
    {
        public long IdQuestao_Imagem { get; set; }
        public long IdQuestao { get; set; }
        public DateTime? QuestionImageDate { get; set; }
        public string HashTagLabel { get; set; }

        [Required]
        public double Largura { get; set; }
        [StringLength(20)]
        public string LarguraMetrica { get; set; }

        public double Altura { get; set; }
        [StringLength(20)]
        public string AlturaMetrica { get; set; }


        public bool CentrarHorizontal { get; set; } = true;
        public bool PosicaoFigura { get; set; } = true;

        [StringLength(7)]
        public string LegendaPosicao { get; set; }

        public string LegendaCurta { get; set; }
        public string LegendaLonga { get; set; }

        public string Rótulo { get; set; }

        public string Posicao { get; set; }

        public bool DuasColunas { get; set; } = true;

        public string Path { get; set; }
        public byte[] ImageContent { get; set; }

        public virtual Questao IdQuestaoNavigation { get; set; }
    }
}
