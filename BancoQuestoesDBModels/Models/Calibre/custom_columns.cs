using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class custom_columns
    {
        public long id { get; set; }
        public string label { get; set; }
        public string name { get; set; }
        public string datatype { get; set; }
        public byte[] mark_for_delete { get; set; }
        public byte[] editable { get; set; }
        public string display { get; set; }
        public byte[] is_multiple { get; set; }
        public byte[] normalized { get; set; }
    }
}
