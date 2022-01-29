using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class identifiers
    {
        public long id { get; set; }
        public long book { get; set; }
        public string type { get; set; }
        public string val { get; set; }
    }
}
