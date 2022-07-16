using System;
using System.Collections.Generic;

#nullable disable

namespace KnowChico.DB.Models.Calibre
{
    public partial class comments
    {
        public long id { get; set; }
        public long book { get; set; }
        public string text { get; set; }
    }
}
