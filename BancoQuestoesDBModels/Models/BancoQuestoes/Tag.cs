using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public partial class Tag
    {
        public Tag()
        {
            PublicationTag = new HashSet<PublicationTag>();
        }

        public long idTag { get; set; }
        public string TagName { get; set; }

        public virtual ICollection<PublicationTag> PublicationTag { get; set; }
    }
}
