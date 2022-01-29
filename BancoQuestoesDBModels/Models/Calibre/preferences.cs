using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class preferences
    {
        public long id { get; set; }
        public string key { get; set; }
        public string val { get; set; }
    }
}
