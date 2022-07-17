using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace KnowChico.DB.BancoQuestoesAdmin
{
    public partial class Configs
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public byte IdConfig { get; set; }

        public string PastaPadraoQuestoes { get; set; }
        public int DPIPadraoOCR { get; set; }
        public string SqliteCalibrePadrao { get; set; }
        public string AdminDBName { get; set; }
        public string AdminDBPath { get; set; }
        public string QuestionsDBName { get; set; }
        public string QuestionsDBPath { get; set; }
    }
}
