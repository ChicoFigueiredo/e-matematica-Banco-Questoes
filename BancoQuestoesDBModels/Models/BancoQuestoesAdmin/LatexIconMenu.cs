using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoesAdmin
{
    public partial class LatexIconMenu
    {
        public int idLatexIcon_Menu { get; set; }
        public int idLatexIconMenu_SubGroup { get; set; }
        public string vNome { get; set; }
        public string vImagemBase64 { get; set; }
        public string vTemplateLatex { get; set; }
        public int iOrdem { get; set; }
        public string vKeyShortcut { get; set; }

        public virtual LatexIconMenu_SubGroup idLatexIconMenu_SubGroupNavigation { get; set; }
    }
}
