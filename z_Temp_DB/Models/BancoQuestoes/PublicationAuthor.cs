using System;
using System.Collections.Generic;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class PublicationAuthor
    {
        public long idPublicationAutor { get; set; }
        public long idPublication { get; set; }
        public int idAuthor { get; set; }

        public virtual Author idAuthorNavigation { get; set; } = null!;
        public virtual Publication idPublicationNavigation { get; set; } = null!;
    }
}
