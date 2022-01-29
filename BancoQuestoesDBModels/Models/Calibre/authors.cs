using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class authors
    {
        public long id { get; set; }
        public string name { get; set; }
        public string sort { get; set; }
        public string link { get; set; }
    }
}
