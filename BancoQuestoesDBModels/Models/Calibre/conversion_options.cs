using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class conversion_options
    {
        public long id { get; set; }
        public string format { get; set; }
        public long? book { get; set; }
        public byte[] data { get; set; }
    }
}
