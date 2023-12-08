using System;
using System.Collections.Generic;

namespace z_Temp_DB.Models.BancoQuestoes
{
    public partial class Tag
    {
        public Tag()
        {
            PublicationTag = new HashSet<PublicationTag>();
        }

        public long idTag { get; set; }
        public string TagName { get; set; } = null!;

        public virtual ICollection<PublicationTag> PublicationTag { get; set; }
    }
}
