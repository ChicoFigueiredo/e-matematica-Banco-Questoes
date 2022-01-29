using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.BancoQuestoes
{
    public partial class Format
    {
        public Format()
        {
            PublicationFormats = new HashSet<PublicationFormats>();
        }

        public string Format1 { get; set; }
        public string FormatName { get; set; }

        public virtual ICollection<PublicationFormats> PublicationFormats { get; set; }
    }
}
