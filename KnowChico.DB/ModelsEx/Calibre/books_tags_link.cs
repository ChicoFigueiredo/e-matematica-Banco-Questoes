using System;
using System.Collections.Generic;

#nullable disable

namespace KnowChico.DB.Calibre
{
    public partial class books_tags_link
    {
        public virtual books Book { get; set; }
        public virtual tags Tag { get; set; }
    }
}
