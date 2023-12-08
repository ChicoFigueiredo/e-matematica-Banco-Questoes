using System;
using System.Collections.Generic;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class Format
    {
        public Format()
        {
            PublicationFormats = new HashSet<PublicationFormats>();
        }

        public string Format1 { get; set; } = null!;
        public string? FormatName { get; set; }

        public virtual ICollection<PublicationFormats> PublicationFormats { get; set; }
    }
}
