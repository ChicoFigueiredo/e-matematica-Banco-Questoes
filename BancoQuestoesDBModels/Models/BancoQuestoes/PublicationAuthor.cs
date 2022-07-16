using System;
using System.Collections.Generic;

#nullable disable

namespace KnowChico.DB.Models.BancoQuestoes
{
    public partial class PublicationAuthor
    {
        public long idPublicationAutor { get; set; }
        public long idPublication { get; set; }
        public int idAuthor { get; set; }

        public virtual Author idAuthorNavigation { get; set; }
        public virtual Publication idPublicationNavigation { get; set; }
    }
}
