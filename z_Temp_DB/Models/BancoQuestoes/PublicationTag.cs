using System;
using System.Collections.Generic;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class PublicationTag
    {
        public long idPublicationTag { get; set; }
        public long idPublication { get; set; }
        public long idTag { get; set; }

        public virtual Publication idPublicationNavigation { get; set; } = null!;
        public virtual Tag idTagNavigation { get; set; } = null!;
    }
}
