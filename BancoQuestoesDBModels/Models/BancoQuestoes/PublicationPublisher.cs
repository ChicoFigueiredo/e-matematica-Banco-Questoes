using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public partial class PublicationPublisher
    {
        public long idPublicationPublisher { get; set; }
        public long idPublication { get; set; }
        public int idPublisher { get; set; }

        public virtual Publication idPublicationNavigation { get; set; }
        public virtual Publisher idPublisherNavigation { get; set; }
    }
}
