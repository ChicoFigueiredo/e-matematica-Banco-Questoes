using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class meta
    {
        public long? id { get; set; }
        public string title { get; set; }
        public byte[] authors { get; set; }
        public string publisher { get; set; }
        public long? rating { get; set; }
        public byte[] timestamp { get; set; }
        public byte[] size { get; set; }
        public string tags { get; set; }
        public string comments { get; set; }
        public string series { get; set; }
        public double? series_index { get; set; }
        public string sort { get; set; }
        public string author_sort { get; set; }
        public string formats { get; set; }
        public string isbn { get; set; }
        public string path { get; set; }
        public string lccn { get; set; }
        public byte[] pubdate { get; set; }
        public long? flags { get; set; }
        public string uuid { get; set; }
    }
}
