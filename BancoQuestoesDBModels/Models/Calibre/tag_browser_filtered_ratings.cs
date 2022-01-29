using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class tag_browser_filtered_ratings
    {
        public long? id { get; set; }
        public long? rating { get; set; }
        public byte[] count { get; set; }
        public byte[] avg_rating { get; set; }
        public long? sort { get; set; }
    }
}
