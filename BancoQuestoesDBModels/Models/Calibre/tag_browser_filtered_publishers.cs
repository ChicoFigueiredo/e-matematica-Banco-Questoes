using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class tag_browser_filtered_publishers
    {
        public long? id { get; set; }
        public string name { get; set; }
        public byte[] count { get; set; }
        public byte[] avg_rating { get; set; }
        public string sort { get; set; }
    }
}
