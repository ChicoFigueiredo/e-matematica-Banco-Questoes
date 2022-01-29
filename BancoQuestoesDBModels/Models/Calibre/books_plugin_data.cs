using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class books_plugin_data
    {
        public long id { get; set; }
        public long book { get; set; }
        public string name { get; set; }
        public string val { get; set; }
    }
}
