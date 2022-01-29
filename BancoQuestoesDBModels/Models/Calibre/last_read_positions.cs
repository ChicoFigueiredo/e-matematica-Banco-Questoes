using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class last_read_positions
    {
        public long id { get; set; }
        public long book { get; set; }
        public string format { get; set; }
        public string user { get; set; }
        public string device { get; set; }
        public string cfi { get; set; }
        public double epoch { get; set; }
        public double pos_frac { get; set; }
    }
}
