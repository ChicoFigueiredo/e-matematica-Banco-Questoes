using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace KnowChico.DB.LatexSimbols
{
    public partial class LatexIconMenu
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int idLatexIcon_Menu { get; set; }
        public int idLatexIconMenu_SubGroup { get; set; }
        public string vNome { get; set; }
        public string vImagemBase64 { get; set; }
        public string vTemplateLatex { get; set; }
        public int iOrdem { get; set; }
        public string vKeyShortcut { get; set; }

        public int iTipoIcone { get; set; } = 1;
        public string vGrupo { get; set; } = "Padrão";

        public virtual LatexIconMenu_SubGroup idLatexIconMenu_SubGroupNavigation { get; set; }
    }
}
