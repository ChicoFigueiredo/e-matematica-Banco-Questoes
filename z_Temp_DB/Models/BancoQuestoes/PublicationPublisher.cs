using System;
using System.Collections.Generic;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class PublicationPublisher
    {
        public long idPublicationPublisher { get; set; }
        public long idPublication { get; set; }
        public int idPublisher { get; set; }

        public virtual Publication idPublicationNavigation { get; set; } = null!;
        public virtual Publisher idPublisherNavigation { get; set; } = null!;
    }
}
