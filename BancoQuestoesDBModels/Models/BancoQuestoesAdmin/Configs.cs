using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoesAdmin
{
    public partial class Configs
    {
        public byte idConfigs { get; set; }
        public string PastaPadraoQuestoes { get; set; }
        public int DPIPadraoOCR { get; set; }
        public string SqliteCalibrePadrao { get; set; }
        public string AdminDBName { get; set; }
        public string AdminDBPath { get; set; }
        public string QuestionsDBName { get; set; }
        public string QuestionsDBPath { get; set; }
    }
}
