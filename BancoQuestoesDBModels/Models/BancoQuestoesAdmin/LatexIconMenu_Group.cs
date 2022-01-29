using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoesAdmin
{
    public partial class LatexIconMenu_Group
    {
        public LatexIconMenu_Group()
        {
            LatexIconMenu_SubGroup = new HashSet<LatexIconMenu_SubGroup>();
        }

        public int idLatexIconMenu_Group { get; set; }
        public string vGrupo { get; set; }
        public int iOrdem { get; set; }

        public virtual ICollection<LatexIconMenu_SubGroup> LatexIconMenu_SubGroup { get; set; }
    }
}
