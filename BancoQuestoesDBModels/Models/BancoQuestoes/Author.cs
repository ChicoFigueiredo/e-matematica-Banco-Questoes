using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public partial class Author
    {
        public Author()
        {
            PublicationAuthor = new HashSet<PublicationAuthor>();
        }

        public int idAuthor { get; set; }
        public string AuthorName { get; set; }
        public string SortAuthorName { get; set; }

        public virtual ICollection<PublicationAuthor> PublicationAuthor { get; set; }
    }
}
