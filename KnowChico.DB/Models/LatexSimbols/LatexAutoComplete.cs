using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace KnowChico.DB.LatexSimbols
{
    public partial class LatexAutoComplete
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public long idLatexAutoComplete { get; set; }

        public string Content { get; set; }
        public string Text { get; set; }
        public string AutoComplete { get; set; }
        public double PrimaryPriority { get; set; } = 0;
        public string Description { get; set; }
        public long UseCount { get; set; } = 0;
    }
}
