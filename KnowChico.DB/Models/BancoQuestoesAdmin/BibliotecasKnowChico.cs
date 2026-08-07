using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KnowChico.DB.BancoQuestoesAdmin
{
    public class BibliotecasKnowChico
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public byte IdBiblio { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string PathFolder { get; set; }

        [Required]
        public string MetadataFile { get; set; } = "metadata.knowchico";

        [Required]
        public bool IsSelected { get; set; } = false;

        [Required]
        public DateTime UltimoAcesso { get; set; } = DateTime.Now;


    }
}
