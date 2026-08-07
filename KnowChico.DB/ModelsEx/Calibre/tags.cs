using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using KnowChico.DB.BancoQuestoes;
using System.ComponentModel.DataAnnotations.Schema;

#nullable disable

namespace KnowChico.DB.Calibre
{
    public partial class tags
    {

        public tags()
        {
            this.Books = new List<books>();
        }

        [NotMapped]
        public virtual ICollection<books> Books { get; set; }

        public virtual ICollection<books_tags_link> BookTags { get; set; }

        public Tag GenerateTag(dbBancoQuestoes dbQuestion = null, bool SaveDatabase = true)
        {
            Tag tg;
            if (dbQuestion != null)
            {
                tg = dbQuestion.Tag.Where(w => w.TagName == this.name).FirstOrDefault();
                if (tg == null)
                {
                    tg = new Tag() { TagName = this.name };
                    dbQuestion.Entry(tg).State = EntityState.Added;
                }
            }
            else
            {
                tg = new Tag() { TagName = this.name };
            }

            if (SaveDatabase)
                dbQuestion?.SaveChangesAsync().GetAwaiter().GetResult();

            return tg;
        }
    }
}
