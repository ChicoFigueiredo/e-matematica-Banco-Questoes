using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace KnowChico.DB.LatexSimbols
{
    public partial class LatexIconMenu_Group
    {
        public LatexIconMenu_Group()
        {
            LatexIconMenu_SubGroup = new HashSet<LatexIconMenu_SubGroup>();
        }
        
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idLatexIconMenu_Group { get; set; }
        public string vGrupo { get; set; }
        public int iOrdem { get; set; }

        public virtual ICollection<LatexIconMenu_SubGroup> LatexIconMenu_SubGroup { get; set; }
    }
}
