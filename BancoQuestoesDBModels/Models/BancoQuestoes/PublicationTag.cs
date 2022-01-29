using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public partial class PublicationTag
    {
        public long idPublicationTag { get; set; }
        public long idPublication { get; set; }
        public long idTag { get; set; }

        public virtual Publication idPublicationNavigation { get; set; }
        public virtual Tag idTagNavigation { get; set; }
    }
}
