using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class books
    {
        public long id { get; set; }
        public string title { get; set; }
        public string sort { get; set; }
        public byte[] timestamp { get; set; }
        public byte[] pubdate { get; set; }
        public double series_index { get; set; }
        public string author_sort { get; set; }
        public string isbn { get; set; }
        public string lccn { get; set; }
        public string path { get; set; }
        public long flags { get; set; }
        public string uuid { get; set; }
        public byte[] has_cover { get; set; }
        public byte[] last_modified { get; set; }
    }
}
