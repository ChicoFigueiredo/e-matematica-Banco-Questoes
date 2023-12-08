using System;
using System.Collections.Generic;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class PublicationCalibreDB
    {
        public long idPublicationCalibreDB { get; set; }
        public long idPublication { get; set; }
        public int idCalibreDB { get; set; }
        public int? idCalibreDBNavigationidCalibreDB { get; set; }

        public virtual BibliotecasCalibre? idCalibreDBNavigationidCalibreDBNavigation { get; set; }
        public virtual Publication idPublicationNavigation { get; set; } = null!;
    }
}
