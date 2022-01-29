using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoesAdmin
{
    public partial class LatexIconMenu_SubGroup
    {
        public LatexIconMenu_SubGroup()
        {
            LatexIconMenu = new HashSet<LatexIconMenu>();
        }

        public int idLatexIconMenu_SubGroup { get; set; }
        public int idLatexIconMenu_Group { get; set; }
        public string vSubGrupo { get; set; }
        public int iOrdem { get; set; }

        public virtual LatexIconMenu_Group idLatexIconMenu_GroupNavigation { get; set; }
        public virtual ICollection<LatexIconMenu> LatexIconMenu { get; set; }
    }
}
