using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class annotations_fts_stemmed_idx
    {
        public byte[] segid { get; set; }
        public byte[] term { get; set; }
        public byte[] pgno { get; set; }
    }
}
