using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoQuestoesDBModels.Model.LatexSimbols
{
    public class LatexSimbolGroup
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int IdSimbolGroup { get; set; }

        [Required]
        public string SimbolGroup { get; set; }

        [Required]
        public int Order { get; set; } = 0;

        public virtual ICollection<LatexSimbol> Simbols { get; set; }
    }
}
