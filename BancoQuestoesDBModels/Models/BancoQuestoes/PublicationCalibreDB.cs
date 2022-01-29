using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public partial class PublicationCalibreDB
    {
        public long idPublicationCalibreDB { get; set; }
        public long idPublication { get; set; }
        public int idCalibreDB { get; set; }

        public virtual CalibreDB idCalibreDBNavigation { get; set; }
        public virtual Publication idPublicationNavigation { get; set; }
    }
}
