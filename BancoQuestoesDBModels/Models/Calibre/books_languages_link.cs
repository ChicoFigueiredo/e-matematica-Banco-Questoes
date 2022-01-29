using System;
using System.Collections.Generic;

#nullable disable

namespace BancoQuestoesDBModels.Models.Calibre
{
    public partial class books_languages_link
    {
        public long id { get; set; }
        public long book { get; set; }
        public long lang_code { get; set; }
        public long item_order { get; set; }
    }
}
