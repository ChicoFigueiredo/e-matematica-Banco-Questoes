using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class data
    {
        public long id { get; set; }
        public long book { get; set; }
        public string format { get; set; }
        public long uncompressed_size { get; set; }
        public string name { get; set; }
    }
}
