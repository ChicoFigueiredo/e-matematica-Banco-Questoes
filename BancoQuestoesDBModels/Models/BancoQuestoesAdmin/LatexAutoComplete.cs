using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoesAdmin
{
    public partial class LatexAutoComplete
    {
        public long idLatexAutoComplete { get; set; }
        public string Content { get; set; }
        public string Text { get; set; }
        public string AutoComplete { get; set; }
        public double? PrimaryPriority { get; set; }
        public string Description { get; set; }
    }
}
