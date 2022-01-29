using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class annotations
    {
        public long id { get; set; }
        public long book { get; set; }
        public string format { get; set; }
        public string user_type { get; set; }
        public string user { get; set; }
        public double timestamp { get; set; }
        public string annot_id { get; set; }
        public string annot_type { get; set; }
        public string annot_data { get; set; }
        public string searchable_text { get; set; }
    }
}
