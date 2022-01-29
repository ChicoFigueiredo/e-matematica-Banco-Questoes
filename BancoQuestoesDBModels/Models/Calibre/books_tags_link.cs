using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class books_tags_link
    {
        public long id { get; set; }
        public long book { get; set; }
        public long tag { get; set; }
    }
}
